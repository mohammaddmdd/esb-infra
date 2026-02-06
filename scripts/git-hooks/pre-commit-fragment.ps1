#!/bin/sh

powershell -NoProfile -ExecutionPolicy Bypass -File ./scripts/remove-slnx-ids.ps1
result=$?
if [ $result -ne 0 ]; then
  exit 1
fi
git ls-files --modified -z | grep -z '\.slnx$' | xargs -0 git add
