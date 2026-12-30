#!/usr/bin/env bash
# Tells the team by mail what failed. GitHub sends it, so it arrives even when the server is down.
# Usage: send_failure_mail.sh <subject, without letters such as š> <what failed>
# Reads SMTP_HOST, SMTP_PORT, SMTP_SENDER, SMTP_USERNAME, SMTP_PASSWORD and ALERT_EMAIL.
set -euo pipefail

# curl reads the password from a file descriptor, never from its arguments.
# In that format a backslash and a double quote must be escaped.
credentials="$SMTP_USERNAME:$SMTP_PASSWORD"
credentials="${credentials//\\/\\\\}"
credentials="${credentials//\"/\\\"}"

printf '%s\n' \
  "From: $SMTP_SENDER" \
  "To: $ALERT_EMAIL" \
  "Date: $(date -R)" \
  "Subject: $1" \
  "Content-Type: text/plain; charset=utf-8" \
  "" \
  "$2" \
  "" \
  "Pokretanje na GitHub-u: $GITHUB_SERVER_URL/$GITHUB_REPOSITORY/actions/runs/$GITHUB_RUN_ID" |
  curl --silent --show-error --max-time 60 --crlf --ssl-reqd \
    --config <(printf 'user = "%s"\n' "$credentials") \
    --url "smtp://$SMTP_HOST:$SMTP_PORT" \
    --mail-from "$SMTP_SENDER" --mail-rcpt "$ALERT_EMAIL" --upload-file -
