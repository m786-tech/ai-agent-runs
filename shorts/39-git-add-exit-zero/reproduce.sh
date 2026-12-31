#!/bin/sh
# Needs Linux, git and a user that is NOT root (root can open every folder).
d=$(mktemp -d) && cd "$d" && git init -q && git config user.name dev && git config user.email dev@example.com
echo hi > app.txt
mkdir closed && echo data > closed/data.txt && chmod 000 closed
git add -A; echo "git add exit=$?"
git commit -qm test; echo "git commit exit=$?"
git ls-files
git status --short; echo "git status exit=$?"
git add closed; echo "git add closed exit=$?"
chmod 700 closed; rm -rf "$d"
