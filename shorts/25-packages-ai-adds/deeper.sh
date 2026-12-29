#!/bin/bash
# The same check, including the packages that came along. Run prepare.sh first.
cd "$(dirname "$0")/.work/src/Shop" || exit 1
echo "$ dotnet list package --outdated --include-transitive"
dotnet list package --outdated --include-transitive | grep -E '(Transitive|Top-level) Package|^ +>' | sed 's/   */  /g' |
  awk '/Package/ { printf "  %-33s %-7s %s\n", "Came along with ClosedXML", "Have", "Latest"; next } { printf "  %-33s %-7s %s\n", $2, $3, $4 }'
