#!/bin/bash
# Kullanım: ./render.sh env.js floor,wall [çıktı klasörü]
# Edge/Chrome'u ekransız çalıştırır, çizim kodunun ürettiği PNG'leri klasöre yazar.
set -e
cd "$(dirname "$0")"; HERE="$(pwd -W 2>/dev/null || pwd)"; JS="$1"; SHEETS="$2"; DEST="${3:-out}"; mkdir -p "$DEST"
EDGE="${EDGE:-/c/Program Files (x86)/Microsoft/Edge/Application/msedge.exe}"
TMPD="$(mktemp -d)"; TMPW="$(cygpath -m "$TMPD" 2>/dev/null || echo "$TMPD")"
PAGE="_page_$$.html"; trap 'rm -rf "$TMPD" "$PAGE"' EXIT
s() { printf '<script src=%s></script>' "$1"; }
{ echo '<!doctype html><meta charset=utf-8><body><pre id=o></pre>'; s lib.js; s draw.js
  case "$JS" in ui.js|keyart.js) echo "<script>FONTCSS='@font-face{font-family:Oswald;src:url(data:font/ttf;base64,$(base64 -w0 ../Assets/_Project/Fonts/Oswald-Bold.ttf))}'</script>";; esac
  [ "$JS" = keyart.js ] && { s chars.js; s props.js; }; s "$JS"; } > "$PAGE"
"$EDGE" --headless=new --disable-gpu --no-first-run --user-data-dir="$TMPW/p" --allow-file-access-from-files --virtual-time-budget=600000 --timeout=120000 --dump-dom "file:///${HERE// /%20}/$PAGE?s=$SHEETS" 2>/dev/null > "$TMPD/dom.txt"
grep '@@ERR' -A6 "$TMPD/dom.txt" | sed 's/.*@@ERR/ERR/' | head -8 && true
grep -q '@@END' "$TMPD/dom.txt" || { echo "Çizim tamamlanmadı"; head -c 600 "$TMPD/dom.txt"; exit 1; }
grep '^@@[A-Za-z0-9_/]*|' "$TMPD/dom.txt" | while IFS='|' read -r n b; do n="${n#@@}"; mkdir -p "$(dirname "$DEST/$n")"; X=png; case "$n" in *_names) X=txt;; esac; echo "$b" | base64 -d > "$DEST/$n.$X"; echo "$n.$X $(stat -c %s "$DEST/$n.$X")"; done
