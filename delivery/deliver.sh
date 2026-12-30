#!/usr/bin/env bash
# Replaces the running version with the one built from the given commit.
# Usage: deliver.sh <commit>, with a token for ghcr.io on the standard input.
# GitHub runs it through github-command.sh; see docs/protocols/automatska-isporuka.md.

# Stop at the first command that fails, also inside a pipeline.
set -euo pipefail

version="${1:-}"
if [[ ! "$version" =~ ^[0-9a-f]{40}$ ]]; then
  echo "Upotreba: deliver.sh <puna oznaka commit-a>"
  exit 2
fi

cd "$(dirname "$0")/.."
source delivery/common.sh

# The token comes over the standard input, because arguments are visible in ps.
read -r token || true
exec < /dev/null

outcome="Verzija $version nije postavljena, a dosadašnja nastavlja da radi."
begin "Isporuka verzije $version"

step="Preuzimanje postavke"
new="$state/new"
rm -rf "$new"
mkdir "$new"
curl --fail --silent --show-error --location --max-time 120 \
  "https://github.com/psw-ftn-2026-27/tim7/archive/$version.tar.gz" |
  tar -xz -C "$new" --strip-components=1 "${configuration[@]/#/tim7-$version/}"

step="Provera postavke"
check_configuration "$new" "$version"

# In a subshell with its own Docker configuration, so the token is deleted right after the download.
pull_images() (
  DOCKER_CONFIG=$(mktemp -d)
  export DOCKER_CONFIG
  trap 'rm -rf "$DOCKER_CONFIG"' EXIT
  printf '%s' "$token" | docker login ghcr.io --username github --password-stdin
  # "missing" leaves the database images alone, so a delivery never upgrades a database by the way.
  VERSION="$version" docker compose --project-directory "$new" --env-file .env \
    -f "$new/compose.server.yaml" pull --policy missing
)
step="Preuzimanje slika"
say "$step"
pull_images

# The backup scripts of the version that is still running, because they fit its containers.
step="Bekap pre nove verzije"
say "$step"
bash backup/create-backup.sh pre-release

step="Čuvanje postavke dosadašnje verzije"
replaced_version=$(active_version)
replaced="$state/replaced"
rm -rf "$replaced"
mkdir "$replaced"
cp -r "${configuration[@]}" "$replaced/"
echo "$replaced_version" > "$replaced/version"

step="Zamena verzije"
say "$step"
outcome="Zamena je počela, pa aplikacija možda ne radi. Pokrenite rollback, a ispravku isporučite kao novu verziju."
if [[ -z "$replaced_version" ]]; then
  rm -rf "$previous"
  outcome="Zamena je počela, pa aplikacija možda ne radi. Rollback nije moguć, jer je ovo prva isporuka."
  say "Ovo je prva isporuka: dosadašnja verzija nema oznaku, pa rollback na nju nije moguć."
elif [[ "$replaced_version" != "$version" ]]; then
  rm -rf "$previous"
  mv "$replaced" "$previous"
fi
# Otherwise the same version is delivered again, and the previous one stays as it was.

install_configuration "$new"
write_version "$version"
start_version
say "Pokrenuta verzija: $version"

# The new version already runs, so an image that cannot be removed is not a failed delivery.
kept_version=$(cat "$previous/version" 2> /dev/null || true)
remove_old_images "$version" "$kept_version" || true
rm -rf "$new" "$replaced"
finished=true
