# the changed lines of the page's service that add up totals or run the query
sed -n '/^diff --git a.src/,/^diff --git a.tests/p' runs/$1/change.diff |
  grep -E '^[+ ].*(Sum\(|ToList(Async)?\(\);)' | sed 's/   */ /g' | fold -s -w 54
