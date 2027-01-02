#!/usr/bin/env bash
set -euo pipefail

# Non-destructive media sync helper for Portfolio V2
# Usage: ./sync-media.sh /path/to/staged/uploads /path/to/live/wwwroot/uploads

SRC="${1:-}"
DEST="${2:-}"

if [[ -z "$SRC" || -z "$DEST" ]]; then
  echo "Usage: $0 <source_uploads_dir> <live_uploads_dir>"
  exit 1
fi

if [[ ! -d "$SRC" ]]; then
  echo "Source directory not found: $SRC"
  exit 1
fi

mkdir -p "$DEST"

if command -v rsync >/dev/null 2>&1; then
  # --ignore-existing ensures NO live media file is ever overwritten or deleted
  rsync -av --ignore-existing "$SRC/" "$DEST/"
else
  # cp -rn copies recursively without overwriting existing files
  cp -rn "$SRC/." "$DEST/"
fi

echo "Media sync complete (existing live files preserved untouched)."
