# What the three backup commands share; each of them loads this file, it is not run on its own.
# Expects the repository root as the current folder.

# Outside the repository copy, so that a new version of the application cannot overwrite the backups.
backups_folder="$HOME/explorer-backups"

# The names Docker gives to the volumes "images" and "audio" of the project explorer-server.
images_volume="explorer-server_images"
audio_volume="explorer-server_audio"

compose() {
  docker compose -f compose.server.yaml "$@"
}

# Lets one backup or restore run at a time. Waits at most the given number of seconds for the
# other one to finish. The lock is released by itself when the script ends, even if it is killed.
lock_backups() {
  exec 9> "$backups_folder/lock"
  flock -w "$1" 9
}
