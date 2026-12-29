#!/bin/sh
# usage: sh test.sh <project folder> ; only the failing tests and the count
dotnet test "$1" 2>&1 | grep -oE "Cancel_\w+ \[F.*|Failed: +[0-9]+, Passed: +[0-9]+"
