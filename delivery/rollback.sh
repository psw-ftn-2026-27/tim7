#!/usr/bin/env bash
# Starts the previous version again, from the images and the configuration kept on the server.
# It changes no data: restoring a backup is a separate action (docs/protocols/bekap-i-vracanje.md).
# GitHub runs it through github-command.sh; see docs/protocols/automatska-isporuka.md.

# Stop at the first command that fails, also inside a pipeline.
set -euo pipefail

cd "$(dirname "$0")/.."
source delivery/common.sh
exec < /dev/null

outcome="Rollback nije izvršen, a dosadašnja verzija nije menjana."
begin "Rollback"

step="Provera prethodne verzije"
if [[ ! -f "$previous/version" ]]; then
  reason="Prethodna verzija ne postoji: ovo je prva isporuka ili je rollback već urađen."
  exit 1
fi
version=$(cat "$previous/version")
docker image inspect "$images-backend:$version" "$images-frontend:$version" > /dev/null
check_configuration "$previous" "$version"

step="Vraćanje verzije $version"
say "$step"
outcome="Vraćanje je počelo, pa aplikacija možda ne radi. Potrebna je ispravka kao nova verzija."
install_configuration "$previous"
write_version "$version"
# From here on there is no previous version, so a second rollback cannot bring back the broken one.
rm -rf "$previous"
start_version
say "Pokrenuta verzija: $version"

remove_old_images "$version" "" || true
finished=true
