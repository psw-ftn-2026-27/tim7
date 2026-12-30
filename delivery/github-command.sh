#!/usr/bin/env bash
# The only thing GitHub's SSH key may run on the server: ~/.ssh/authorized_keys names this script as the
# forced command of that key, and sshd passes what GitHub asked for in SSH_ORIGINAL_COMMAND.
# Setup and use are described in docs/protocols/automatska-isporuka.md.

set -euo pipefail

folder=$(dirname "$0")
command="${SSH_ORIGINAL_COMMAND:-}"

if [[ "$command" =~ ^deliver\ ([0-9a-f]{40})$ ]]; then
  exec bash "$folder/deliver.sh" "${BASH_REMATCH[1]}"
elif [[ "$command" == rollback ]]; then
  exec bash "$folder/rollback.sh"
fi

echo "Odbijeno: ovaj ključ sme samo da pokrene isporuku i rollback."
exit 2
