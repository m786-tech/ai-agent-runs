#!/bin/bash
# Searches the six reviews for the words that mark each finding. The score itself was done by reading them.
n() { grep -liE "$2" runs/$1-*.md | wc -l; }
row() { printf '%-22s %s of 3     %s of 3\n' "$1" $(n claude-code "$2") $(n codex "$2"); }
printf '%-22s %s\n' "Reported" "Claude   Codex"
row "14-day limit" '\.Days'
row "other customer's data" 'never uses|ignores|never verifies'
row "refund paid twice" 'paid (out )?twice|duplicate refunds|refunds again'
row "lock blocks others *" 'every return|all returns|returns for every order'
printf '* true, but not one of the three planted bugs\n'
