#!/usr/bin/env bash
# Waits until the application on the public domain is healthy and runs the expected version.
# Usage: check_health.sh <commit> <text for the mail if it does not happen>
# Reads SERVER_DOMAIN. Step output: failure (that text).
set -euo pipefail

# A new version first applies its migrations, so it is not ready at once.
deadline=$((SECONDS + 300))
while [[ $SECONDS -lt $deadline ]]; do
  answer=$(curl --silent --show-error --max-time 10 "https://$SERVER_DOMAIN/api/platform/health" || true)
  if jq -e --arg version "$1" '.isHealthy == true and .version == $version' <<< "$answer" > /dev/null 2>&1; then
    echo "Verzija $1 radi na domenu."
    exit 0
  fi
  echo "Još nije spremno: ${answer:0:200}"
  sleep 10
done

echo "failure=$2" >> "$GITHUB_OUTPUT"
echo "::error::$2"
exit 1
