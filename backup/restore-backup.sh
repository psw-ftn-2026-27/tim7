#!/usr/bin/env bash
# Restores one backup into an empty environment and then starts the application.
# Usage: bash backup/restore-backup.sh <backup-name>
# The steps before and after it are described in docs/protocols/bekap-i-vracanje.md.

# Stop at the first command that fails, also inside a pipeline.
set -euo pipefail
umask 077

name="${1:-}"
if [[ ! "$name" =~ ^(daily|on-demand|pre-release)-[0-9_-]+$ ]]; then
  echo "Upotreba: bash backup/restore-backup.sh <ime-bekapa>" >&2
  echo "Imena ispisuje: bash backup/list-backups.sh" >&2
  exit 2
fi

cd "$(dirname "$0")/.."
source backup/common.sh
backup="$backups_folder/$name"

refuse() {
  echo "Vraćanje je odbijeno: $1" >&2
  exit 1
}

if [[ ! -f "$backup/database.dump" || ! -f "$backup/files.tar" ]]; then
  refuse "u $backup nema celog bekapa."
fi
lock_backups 0 || refuse "u toku je pravljenje bekapa ili drugo vraćanje."

# Read the archive now, so that a damaged one is noticed before anything is changed.
tar -tf "$backup/files.tar" > /dev/null || refuse "arhiva sa datotekama je oštećena."

# A volume that does not exist yet is also empty.
for volume in "$images_volume" "$audio_volume"; do
  if docker volume inspect "$volume" > /dev/null 2>&1; then
    found=$(docker run --rm -v "$volume:/files:ro" postgres:17 find /files -type f -print -quit)
    [[ -z "$found" ]] || refuse "volumen $volume već ima datoteke."
  fi
done

echo "Pokretanje baze..."
compose up -d db
# A new database first starts for its own setup, closed to network connections, and then restarts.
# Asking over the network address waits for the real start.
attempts=0
until compose exec -T db pg_isready -q -h 127.0.0.1 -U explorer -d explorer; do
  attempts=$((attempts + 1))
  [[ $attempts -lt 60 ]] || refuse "baza se nije pokrenula."
  sleep 2
done

tables=$(compose exec -T db psql -U explorer -d explorer -tAc \
  "SELECT count(*) FROM pg_tables WHERE schemaname NOT IN ('pg_catalog', 'information_schema')")
[[ "$tables" == 0 ]] || refuse "baza već ima tabele."

# The published images of the VERSION from .env, unless they are already here. Downloaded now, so that a missing
# one stops everything early.
echo "Preuzimanje aplikacije..."
compose pull --policy missing backend frontend || refuse "slike za VERSION iz .env nisu preuzete."

# One transaction: the database is either restored completely or stays empty.
echo "Vraćanje baze..."
if ! compose exec -T db pg_restore -U explorer -d explorer --single-transaction --exit-on-error \
  < "$backup/database.dump"; then
  echo "Baza nije vraćena i ostala je prazna. Back-end nije pokrenut." >&2
  exit 1
fi

# Creating the containers without starting them also creates the volumes for the files.
# tar runs as root and keeps the owner and permissions, so the backend can use the files as before.
echo "Vraćanje slika i snimaka naracije..."
if ! { compose create &&
  docker run --rm -i -v "$images_volume:/images" -v "$audio_volume:/audio" \
    postgres:17 tar -C / -xpf - < "$backup/files.tar"; }; then
  echo "Baza je vraćena, ali datoteke nisu. Back-end nije pokrenut." >&2
  echo "Pre novog pokušaja ispraznite okruženje, kao što je opisano u protokolu." >&2
  exit 1
fi

# The backend goes last: started on an empty database, it would fill it with demo content.
echo "Pokretanje aplikacije..."
if ! compose up -d; then
  echo "Podaci su vraćeni, ali aplikacija se nije pokrenula. Pogledajte logove." >&2
  exit 1
fi

echo "Vraćanje je završeno: $name"
echo "Otvorite aplikaciju u pregledaču i proverite podatke."
