#!/bin/bash
# "Just update it": add the newest SixLabors.Fonts directly, in .work. Run prepare.sh first.
cd "$(dirname "$0")/.work" || exit 1
short() { sed -E 's/^.*(error|warning) /\1 /; s/ \[.*\]$//' | sort -u | fold -s -w 54; }
echo "$ dotnet add src/Shop package SixLabors.Fonts"
dotnet add src/Shop package SixLabors.Fonts | grep -oE "version '[^']+' added"
echo "$ dotnet build -c Release"
dotnet build -c Release | grep -E ' error ' | short | head -4
printf '%s\n' '$ dotnet build -c Release \' '      -p:TreatWarningsAsErrors=false'
dotnet build -c Release -p:TreatWarningsAsErrors=false | grep -E ' error ' | grep -i license | short
