#!/usr/bin/env bash
# Prints the complete backups kept on the server, the newest first.
# Usage: bash backup/list-backups.sh

set -euo pipefail

cd "$(dirname "$0")/.."
source backup/common.sh

# A kind without backups gives an empty list instead of the pattern itself.
shopt -s nullglob

print_backups() {
  local title="$1" kind="$2"
  local folders=("$backups_folder/$kind-"*)
  local index name moment date time size

  echo "$title"
  if [[ ${#folders[@]} -eq 0 ]]; then
    echo "  nema"
  fi
  # The names are sorted from the oldest, so the list is read from its end.
  for ((index = ${#folders[@]} - 1; index >= 0; index--)); do
    name=$(basename "${folders[index]}")
    # daily-2026-12-29_03-00-00: the date is before the underscore, the time after it.
    moment="${name#"$kind-"}"
    date="${moment%_*}"
    time="${moment#*_}"
    size=$(du -sh "${folders[index]}" | cut -f 1)
    echo "  $date  ${time//-/:}  $size  $name"
  done
  echo
}

print_backups "Dnevni bekapi:" daily
print_backups "Bekapi na zahtev:" on-demand
print_backups "Bekap pre nove verzije:" pre-release
