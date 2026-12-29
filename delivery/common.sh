# What deliver.sh and rollback.sh share; each of them loads this file, it is not run on its own.
# Expects the application folder (~/explorer) as the current folder.

# Outside the application folder, so that a new version cannot overwrite it.
state="$HOME/explorer-delivery"
log="$state/delivery.log"
# The configuration of the previous version and, in the file "version", its commit.
previous="$state/previous"

images="ghcr.io/psw-ftn-2026-27/tim7"
# Everything that belongs to a version and is replaced with it. The file .env is not here on purpose.
configuration=(compose.server.yaml Caddyfile backup delivery)

# Filled in by the scripts, for the message about a failure.
step="Priprema"
reason=""
outcome=""
finished=false

compose() {
  docker compose -f compose.server.yaml "$@"
}

# The repository is public, and so is everything printed on GitHub. Only these short messages go there;
# the output of the commands stays in the log on the server.
say() {
  echo "$1"
  # A lost connection with GitHub must not stop a replacement halfway.
  (trap '' PIPE; echo "$1" >&3) || true
}

# Redirects the output to the log and refuses to run beside another delivery or rollback.
# The lock is released by itself when the script ends, even if it is killed.
begin() {
  install -d -m 700 "$state"
  exec 3>&1 >> "$log" 2>&1
  trap report_failure EXIT
  echo "=== $(date '+%Y-%m-%d %H:%M:%S %Z')"
  say "$1"

  exec 8> "$state/lock"
  if ! flock -n 8; then
    reason="Druga isporuka ili rollback je u toku."
    exit 1
  fi
}

# Runs at every end of the script. Its one line is also the text of the mail that GitHub sends.
report_failure() {
  if [[ "$finished" == true ]]; then
    return
  fi
  say "Neuspeo korak: $step. ${reason:-Razlog je na serveru, u ~/explorer-delivery/delivery.log.} $outcome"
  exit 1
}

# Prints the commit of the active version, or nothing when it was built by hand and has none.
active_version() {
  sed -n 's/^VERSION=\([0-9a-f]\{40\}\)$/\1/p' .env | tail -n 1
}

# Changes only the VERSION line. The new file is complete before it takes the place of the old one,
# and mktemp makes it readable only to this account, like the old one.
write_version() {
  local new_env
  new_env=$(mktemp .env.XXXXXX)
  if grep -q '^VERSION=' .env; then
    sed "s/^VERSION=.*/VERSION=$1/" .env > "$new_env"
  else
    # The first delivery adds the line, after a line break if the file does not end with one.
    { cat .env; [[ -z "$(tail -c 1 .env)" ]] || echo; echo "VERSION=$1"; } > "$new_env"
  fi
  mv "$new_env" .env
}

# Finds a mistake in the configuration, or a value missing from .env, while the old version still runs.
check_configuration() {
  local folder="$1" version="$2"
  VERSION="$version" docker compose --project-directory "$folder" --env-file .env \
    -f "$folder/compose.server.yaml" config --quiet
}

# Moves the configuration from the given folder into the application. The old files are removed, not
# overwritten: bash is still reading this very script, and a removed file stays readable until it ends.
install_configuration() {
  local item
  for item in "${configuration[@]}"; do
    rm -rf "${item:?}"
    mv "$1/$item" "$item"
  done
}

start_version() {
  # Every image is already on the server.
  compose up -d --pull never --remove-orphans
  # A running container keeps the old Caddyfile after the file is replaced, so Caddy always gets a new one.
  compose up -d --pull never --no-deps --force-recreate caddy
}

# Frees the disk: of the images of this application only the two given versions stay.
remove_old_images() {
  local current="$1" kept="$2" name tag id
  for name in backend frontend; do
    docker image ls --format '{{.Tag}} {{.ID}}' "$images-$name" | while read -r tag id; do
      case "$tag" in
        "$current" | "$kept") ;;
        "<none>") docker image rm "$id" ;;
        *) docker image rm "$images-$name:$tag" ;;
      esac
    done
  done
}
