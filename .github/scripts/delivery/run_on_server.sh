#!/usr/bin/env bash
# Asks the server for a delivery or a rollback and passes what it answered to the next steps.
# Usage: run_on_server.sh "deliver <commit>" | run_on_server.sh rollback
# Reads SERVER_DOMAIN, SERVER_SSH_USER, SERVER_SSH_KEY and SERVER_SSH_KNOWN_HOSTS, and for a delivery REGISTRY_TOKEN.
# Step outputs: version (the one the server started) or failure (what to write in the mail).
set -euo pipefail

folder=$(mktemp -d)
trap 'rm -rf "$folder"' EXIT
umask 077
printf '%s\n' "$SERVER_SSH_KEY" > "$folder/key"
printf '%s\n' "$SERVER_SSH_KNOWN_HOSTS" > "$folder/known_hosts"

# Only the pinned host key is accepted, so nobody can pose as the server and receive the token.
status=0
printf '%s\n' "${REGISTRY_TOKEN:-}" |
  ssh -i "$folder/key" -o IdentitiesOnly=yes -o BatchMode=yes \
    -o StrictHostKeyChecking=yes -o UserKnownHostsFile="$folder/known_hosts" \
    -o ConnectTimeout=30 -o ServerAliveInterval=30 \
    "$SERVER_SSH_USER@$SERVER_DOMAIN" "$1" |
  tee "$folder/answer" || status=$?

if [[ $status -eq 0 ]]; then
  echo "version=$(sed -n 's/^Pokrenuta verzija: //p' "$folder/answer")" >> "$GITHUB_OUTPUT"
  exit 0
fi

# ssh ends with 255 when the connection itself fails; any other failure is explained by the server's last line.
if [[ $status -ne 255 && -s "$folder/answer" ]]; then
  failure=$(tail -n 1 "$folder/answer")
elif [[ ! -s "$folder/answer" ]]; then
  failure="Povezivanje sa serverom nije uspelo. Verzija nije postavljena, a dosadašnja nije menjana."
else
  failure="Veza sa serverom je prekinuta, pa se ne zna da li je zamena završena. Pogledajte koju verziju javlja health check."
fi
echo "failure=$failure" >> "$GITHUB_OUTPUT"
echo "::error::$failure"
exit 1
