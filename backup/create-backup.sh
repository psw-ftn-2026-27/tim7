#!/usr/bin/env bash
# Makes one backup of the database, the uploaded images and the narration recordings.
# Usage: bash backup/create-backup.sh <daily|on-demand|pre-release>
# Setup and use are described in docs/protocols/bekap-i-vracanje.md.

# Stop at the first command that fails, also inside a pipeline.
set -euo pipefail
# Backups hold personal data: only the account that runs this script may read them.
umask 077

kind="${1:-}"
case "$kind" in
  daily | on-demand | pre-release) ;;
  *)
    echo "Upotreba: bash backup/create-backup.sh <daily|on-demand|pre-release>" >&2
    exit 2
    ;;
esac

cd "$(dirname "$0")/.."
source backup/common.sh

# Reads one value from .env as plain text. The file is not run as a script, because a password may
# contain $ or #. Removes the spaces at the end of the line and the quotes around the value.
read_setting() {
  local value
  value=$(sed -n "s/[[:space:]]*$//; s/^$1=//p" .env | tail -n 1)
  if [[ "$value" == \'*\' || "$value" == \"*\" ]]; then
    value="${value:1:-1}"
  fi
  printf '%s' "$value"
}

# Sends the mail straight to the SMTP service, so it arrives even when the application is down.
send_failure_mail() {
  local recipient sender credentials
  recipient=$(read_setting BACKUP_ALERT_EMAIL)
  sender=$(read_setting SMTP_SENDER)
  if [[ -z "$recipient" ]]; then
    echo "BACKUP_ALERT_EMAIL nije popunjen u .env." >&2
    return 1
  fi

  # curl reads the password from a file descriptor, because its arguments are visible in ps.
  # In that format a backslash and a double quote must be escaped.
  credentials="$(read_setting SMTP_USERNAME):$(read_setting SMTP_PASSWORD)"
  credentials="${credentials//\\/\\\\}"
  credentials="${credentials//\"/\\\"}"

  printf '%s\n' \
    "From: $sender" \
    "To: $recipient" \
    "Date: $(date -R)" \
    "Subject: Explorer: bekap nije uspeo ($kind)" \
    "Content-Type: text/plain; charset=utf-8" \
    "" \
    "$1" |
    curl --silent --show-error --max-time 60 --crlf --ssl-reqd \
      --config <(printf 'user = "%s"\n' "$credentials") \
      --url "smtp://$(read_setting SMTP_HOST):$(read_setting SMTP_PORT)" \
      --mail-from "$sender" --mail-rcpt "$recipient" --upload-file -
}

# From the names on the input prints those to delete: all of the given kind except the newest ones.
# The names contain the date and time, so alphabetical order is also the order in time.
names_to_delete() {
  local kind_to_clean="$1" keep="$2"
  grep -E "^$kind_to_clean-[0-9_-]+$" | sort | head -n "-$keep"
}

# The step in progress and the error output of its command, for the failure report.
step="Priprema"
errors=""
outcome="Nov bekap nije napravljen. Nijedan postojeći nije obrisan."
unfinished=""
finished=false

# Runs at every end of the script, so no failure can pass unreported.
report_failure() {
  if [[ "$finished" == true ]]; then
    return
  fi
  if [[ -n "$unfinished" ]]; then
    rm -rf "$unfinished"
  fi

  local report
  report="Vreme: $(date '+%Y-%m-%d %H:%M:%S %Z')
Vrsta bekapa: $kind
Neuspeo korak: $step
Razlog: ${errors:-nepoznat, pogledajte ispis komande ili backup.log}

$outcome"
  echo "$report" >&2
  if ! send_failure_mail "$report"; then
    echo "Mejl o neuspehu NIJE poslat." >&2
  fi
  exit 1
}
trap report_failure EXIT

errors=$(install -d -m 700 "$backups_folder" 2>&1)

step="Čekanje da se završi drugi bekap ili vraćanje"
if ! lock_backups 3600; then
  errors="Drugi bekap ili vraćanje traje duže od sat vremena."
  exit 1
fi

# The backup is built in this folder and gets its real name only when it is complete.
# A leftover from an interrupted run is removed first.
name="$kind-$(date +%Y-%m-%d_%H-%M-%S)"
unfinished="$backups_folder/unfinished"
rm -rf "$unfinished"
mkdir "$unfinished"

# In the steps below, errors=$(... 2>&1 >file) keeps only the error output in the variable.
# When the command fails, the assignment fails too and the script stops.

# The database goes before the files: a file without a record is harmless, the opposite is not.
step="Snimanje baze"
errors=$(compose exec -T db pg_dump -U explorer -d explorer --format=custom \
  2>&1 > "$unfinished/database.dump")

# Without this check Docker would silently create a missing volume and the backup would be empty.
step="Snimanje slika i snimaka naracije"
errors=$(docker volume inspect "$images_volume" "$audio_volume" 2>&1 > /dev/null)

# The volumes are read through a temporary container, so the backend does not have to run.
# tar ends with 1 when a file changed while it was read, which is expected while the application
# works; real errors end with 2. Without --log-driver none Docker would also log the whole archive.
errors=$(docker run --rm --log-driver none \
  -v "$images_volume:/images:ro" -v "$audio_volume:/audio:ro" \
  postgres:17 sh -c 'tar -C / -cf - images audio || [ $? -eq 1 ]' \
  2>&1 > "$unfinished/files.tar")

step="Označavanje bekapa kao celog"
errors=$(mv -T "$unfinished" "$backups_folder/$name" 2>&1)
outcome="Bekap $name je napravljen i nalazi se na serveru."

if [[ "$kind" == daily ]]; then
  outcome="Bekap $name postoji samo na serveru, bez kopije van njega. Nijedan postojeći nije obrisan."

  step="Kopija van servera"
  storage_host=$(read_setting STORAGE_BOX_HOST)
  storage_user=$(read_setting STORAGE_BOX_USER)
  if [[ -z "$storage_host" || -z "$storage_user" ]]; then
    errors="STORAGE_BOX_HOST ili STORAGE_BOX_USER nije popunjen u .env."
    exit 1
  fi
  storage="$storage_user@$storage_host"
  # BatchMode: fail instead of asking for a password, because nobody is there to type it.
  ssh_command="ssh -p 23 -o BatchMode=yes -o ConnectTimeout=30 -o ServerAliveInterval=30"

  # Here too the copy gets its real name only when it is complete.
  errors=$(rsync -a --delete -e "$ssh_command" "$backups_folder/$name/" \
    "$storage:explorer-backups/unfinished/" 2>&1 > /dev/null)
  errors=$($ssh_command "$storage" mv explorer-backups/unfinished "explorer-backups/$name" 2>&1)
  outcome="Bekap $name postoji i na serveru i van njega."

  step="Brisanje starih dnevnih bekapa na serveru"
  old_names=$(ls "$backups_folder" | names_to_delete daily 7)
  for old_name in $old_names; do
    errors=$(rm -r "${backups_folder:?}/$old_name" 2>&1)
  done

  # A Storage Box has no pipes, so it only lists the names and the choice is made here.
  step="Brisanje starih dnevnih bekapa van servera"
  errors=$($ssh_command "$storage" ls explorer-backups 2>&1)
  storage_names="$errors"
  old_names=$(names_to_delete daily 7 <<< "$storage_names")
  for old_name in $old_names; do
    errors=$($ssh_command "$storage" rm -r "explorer-backups/$old_name" 2>&1)
  done
fi

if [[ "$kind" == pre-release ]]; then
  step="Brisanje prethodnog bekapa pre nove verzije"
  old_names=$(ls "$backups_folder" | names_to_delete pre-release 1)
  for old_name in $old_names; do
    errors=$(rm -r "${backups_folder:?}/$old_name" 2>&1)
  done
fi

finished=true
echo "Bekap je napravljen: $name"
