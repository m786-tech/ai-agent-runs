#!/bin/bash
# What the two versions say about their licence, read from the packages in the NuGet cache.
G=$(dotnet nuget locals global-packages --list | sed 's/^[^:]*: //' | tr '\\' '/')sixlabors.fonts
[ -d "$G/3.2.1" ] || { echo "Run ./prepare.sh and ./update.sh first."; exit 1; }
echo "SixLabors.Fonts 1.0.0 (came along)"
grep -oE '<license type="expression">[^<]+' $G/1.0.0/*.nuspec | sed 's/.*>/  licence: /'
echo "SixLabors.Fonts 3.2.1 (latest), file LICENSE:"
sed -n '/^Copyright/,$d; 1p' $G/3.2.1/LICENSE | tr -d '\r' | sed 's/^/  /'
# the conditions, word for word; only the line breaks are ours
sed -n '/are licensed to You under the Apache License, Version 2.0 if\./,$p' $G/3.2.1/LICENSE | tr -d '\r' |
  awk '{ sub(/^ +/, "") } !NF { next } /^-|^For all/ { if (p) print p; p = $0; next } { p = p ? p " " $0 : $0 } END { print p }' |
  fold -s -w 55 | sed 's/^/  /'
