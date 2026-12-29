#!/bin/sh
# usage: sh changed.sh with-rule|without-rule ; which file each run changed
for f in runs/"$1"/*/change.diff; do
  run=$(basename "$(dirname "$f")")
  echo "$run  $(grep '^+++ b/' "$f" | sed 's#+++ b/##')"
done
