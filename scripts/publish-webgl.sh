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
# GitHub refuses individual objects above 100 MiB. Keep the original Unity
# bytes and use the same revision for the HTML and every part.
data="$site/Build/webgl-local.data"
if (( $(wc -c < "$data") > 90*1024*1024 )); then
  split -b 40M -d -a 3 "$data" "$data.part"
  parts=("$data".part*)
  cat "${parts[@]}" | cmp - "$data"
  rm "$data"
  # Keep a stable cache key per unchanged chunk, independently of the code build.
  hashes=$(sha256sum "${parts[@]}" | cut -c1-16 | paste -sd, -)
  sed -i "/<head>/a\    <link rel=\"preload\" href=\"Build/webgl-local.wasm?v=$rev\" as=\"fetch\" crossorigin>" "$site/index.html"
  grep -Fq 'script.onload = () => {' "$site/index.html"
  grep -Fq 'createUnityInstance(canvas, config,' "$site/index.html"
  cat > "$site/parts.js" <<'JS'
        loadingContainer.style.display = "block";
        const bar = value => progressBarFull.style.width = value + "%";
        let done = 0;
        try {
          const versions = "PART_HASHES".split(",");
          const chunks = await Promise.all(versions.map(async (hash, i) => {
            const url = new URL(config.dataUrl, document.baseURI);
            url.pathname += ".part" + String(i).padStart(3, "0");
            url.searchParams.set("v", hash);
            const response = await fetch(url, {cache:"force-cache"});
            if (!response.ok) throw new Error("HTTP " + response.status);
            const chunk = await response.blob();
            bar(65 * ++done / versions.length);
            return chunk;
          }));
          config.dataUrl = URL.createObjectURL(new Blob(chunks, {type:"application/octet-stream"}));
        } catch (error) {
          unityShowBanner("No se pudo cargar el juego. Recarga la página. " + error, "error");
          return;
        }
JS
  sed -i "s/PART_HASHES/$hashes/g" "$site/parts.js"
  sed -i -e 's/script.onload = () => {/script.onload = async () => {/' \
    -e "/const progressBarFull =/r $site/parts.js" \
    -e 's/100 \* progress/(65 + 35 * progress)/' \
    -e '/then((unityInstance) => {/a\                URL.revokeObjectURL(config.dataUrl);' "$site/index.html"
  grep -Fq 'URL.createObjectURL' "$site/index.html"
fi
# Pair only clients running the same compiled WebGL files.
sed -i "/<head>/a\    <meta name=\"knot-build\" content=\"$rev\">" "$site/index.html"
grep -Fq "name=\"knot-build\" content=\"$rev\"" "$site/index.html"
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
