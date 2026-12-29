#!/usr/bin/env bash
# Prints the logs of all containers of the application, also of those that have been replaced since.
# Usage: bash delivery/show-logs.sh [--follow] [--since <time>], for example --since "2 hours ago"

set -euo pipefail

options=()
while [[ $# -gt 0 ]]; do
  if [[ "$1" == --follow ]]; then
    options+=(--follow)
    shift
  elif [[ "$1" == --since && $# -ge 2 ]]; then
    options+=(--since "$2")
    shift 2
  else
    echo "Upotreba: bash delivery/show-logs.sh [--follow] [--since \"2 hours ago\"]" >&2
    exit 2
  fi
done

# Docker writes the project of the container into every record (see "labels" in compose.server.yaml).
# --all prints a record in full even when it holds characters that cannot be shown, such as colors.
journalctl --all --output short-iso "${options[@]}" COM_DOCKER_COMPOSE_PROJECT=explorer-server
