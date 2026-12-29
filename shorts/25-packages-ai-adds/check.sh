#!/bin/bash
# The three checks. Run prepare.sh first. Only the result lines are shown.
cd "$(dirname "$0")/.work/src/Shop" || exit 1
for f in "--outdated" "--vulnerable --include-transitive" "--deprecated --include-transitive"; do
  echo "$ dotnet list package $f" | sed 's/ --include/ \\\n      --include/'
  dotnet list package $f | grep -E 'given project|^ +(>|Top|Trans)' | sed 's/given project `Shop` has //; s/ given the current sources\./ (Shop)/; s/^The /  /'
done
