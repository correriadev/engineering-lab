#!/usr/bin/env bash
set -euo pipefail
report_dir="$PWD/artifacts/raw"
export PIX_BROWSER_EVIDENCE="${PIX_BROWSER_EVIDENCE:-$PWD/artifacts/browser-evidence}"
mkdir -p "$report_dir" "$PIX_BROWSER_EVIDENCE"
mapfile -t projects < <(find tests -name '*.csproj' | sort)
(( ${#projects[@]} > 0 )) || { echo 'No test projects discovered' >&2; exit 1; }
failed=0
for project in "${projects[@]}"; do
  name="$(basename "$project" .csproj)"
  if ! dotnet test "$project" --no-build --configuration Release --logger "trx;LogFileName=$name.trx" --results-directory "$report_dir"; then
    failed=1
  fi
  if [[ ! -s "$report_dir/$name.trx" ]]; then
    echo "Missing TRX for $name" >&2
    failed=1
  fi
done
exit "$failed"
