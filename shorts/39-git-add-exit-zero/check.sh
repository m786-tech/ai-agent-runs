#!/bin/sh
out=$(LC_ALL=C git status 2>&1) || exit 1
if echo "$out" | grep 'could not open directory'
then exit 1
fi
