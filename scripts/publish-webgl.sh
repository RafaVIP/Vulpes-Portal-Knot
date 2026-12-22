#!/usr/bin/env bash
set -euo pipefail
root="$(cd "$(dirname "$0")/.." && pwd)"
cd "$root"
src="$root/builds/webgl-local"
site="$(mktemp -d)"
trap 'rm -rf -- "$site"' EXIT
mkdir -p "$site/Build" "$site/StreamingAssets"
touch "$site/.nojekyll"
cp -R "$src/TemplateData" "$site/"
cp "$src/StreamingAssets/net-config.json" "$site/StreamingAssets/"
cp "$src/Build/webgl-local.loader.js" "$site/Build/"
# Pages cannot set Content-Encoding for Unity's precompressed files.
for suffix in data framework.js wasm; do
  file="webgl-local.$suffix"
  gzip -dc "$src/Build/$file.gz" > "$site/Build/$file"
  test -s "$site/Build/$file"
done
rev="$(cd "$site" && sha256sum Build/* | sha256sum | cut -c1-16)"
sed -e 's/\.gz"/"/g' -e "s|webgl-local\.\([a-z.]*\)\"|webgl-local.\1?v=$rev\"|g" "$src/index.html" > "$site/index.html"
for path in "$site"/Build/*; do
  grep -Fq "/$(basename "$path")?v=$rev\"" "$site/index.html" || exit 1
done
echo "WebGL verificado: $rev"
if [[ "${1:-}" == --check ]]; then exit 0; fi
[[ $# -eq 0 ]] || exit 2
remote="$(git remote get-url --push origin)"
[[ "$remote" == git@github.com:RafaVIP/Vulpes-Portal-Knot.git || "$remote" == https://github.com/RafaVIP/Vulpes-Portal-Knot.git ]] || exit 2
branch=gh-pages
existing="$(git ls-remote origin "refs/heads/$branch")"
parents=()
if [[ -n "$existing" ]]; then
  git fetch -q origin "refs/heads/$branch:refs/remotes/origin/$branch"
  parent="$(git rev-parse "origin/$branch")"
  # Only replace a site previously created by this publisher.
  git cat-file -e "$parent:.vulpes-webgl"
  parents=(-p "$parent")
fi
echo "$rev" > "$site/.vulpes-webgl"
# Use a separate index so staged source changes never enter the website.
gitdir="$(git rev-parse --absolute-git-dir)"
export GIT_INDEX_FILE="$site/.publish-index"
git -C "$site" --git-dir="$gitdir" --work-tree="$site" -c core.autocrlf=false add -f -- .vulpes-webgl .nojekyll Build TemplateData StreamingAssets index.html
tree="$(git write-tree)"
if [[ -n "$existing" && "$tree" == "$(git rev-parse "$parent^{tree}")" ]]; then exit 0; fi
commit="$(git commit-tree "$tree" "${parents[@]}" -m "[WebGL] Vulpes Portal Knot $rev")"
git push origin "$commit:refs/heads/$branch"
