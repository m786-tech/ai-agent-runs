#!/bin/sh
# the test result on one short line
dotnet test 2>&1 | grep -oE '(Pass|Fail)ed!.{0,32}'
