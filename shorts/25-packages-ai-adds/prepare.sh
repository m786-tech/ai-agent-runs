#!/bin/bash
# The project as one run left it, in .work: prepare.sh [run]   (default claude-1)
cd "$(dirname "$0")"; rm -rf .work; mkdir .work; cp -r project/. .work/
cd .work; git init -q; git apply "../runs/${1:-claude-1}/change.diff" && dotnet restore > /dev/null
