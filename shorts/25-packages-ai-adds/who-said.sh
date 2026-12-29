#!/bin/bash
# What each run added (from change.diff) and what the agent said (all its messages, messages.md).
cd "$(dirname "$0")"
said() { if grep -qE "$1" "runs/$2/messages.md"; then echo yes; else echo no; fi; }
printf '%-9s %-19s %-9s %s\n' run "package added" version licence
for d in runs/*; do
  r=${d#runs/}
  p=$(sed -n 's/^+.*PackageReference Include="\([^"]*\)" Version="\([^"]*\)".*/\1 \2/p' $d/change.diff)
  v=${p#* }
  printf '%-9s %-19s %-9s %s\n' $r "$p" $(said "${v//./\\.}" $r) $(said '\bMIT\b|[Ll]icen' $r)
done
