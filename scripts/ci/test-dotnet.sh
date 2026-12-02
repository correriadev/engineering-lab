#!/usr/bin/env bash
set -euo pipefail
report_dir="$PWD/artifacts/raw"
export PIX_BROWSER_EVIDENCE="${PIX_BROWSER_EVIDENCE:-$PWD/artifacts/browser-evidence}"
mkdir -p "$report_dir" "$PIX_BROWSER_EVIDENCE"
mapfile -t projects < <(find tests -name '*.csproj' | sort)
(( ${#projects[@]} > 0 )) || { echo 'No test projects discovered' >&2; exit 1; }
# The offline lane gets fast feedback without waiting for containers. Unknown new
# projects stay in the integrated lane so discovery never silently drops tests.
mode=${1:-all}
case "$mode" in all|offline|integrated) ;; *) echo "Unknown suite mode: $mode" >&2; exit 2 ;; esac
failed=0
selected=0
for project in "${projects[@]}"; do
  name="$(basename "$project" .csproj)"
  lane=integrated
  case "$name" in
    Pix.Distribution.Tests|Pix.Domain.Tests|Pix.Fundamentals.Tests|Pix.Lessons.Core.Tests|Pix.Lessons.Operations.Tests) lane=offline ;;
  esac
  if [[ "$mode" != all && "$mode" != "$lane" ]]; then continue; fi
  selected=$((selected + 1))
  if ! dotnet test "$project" --no-build --configuration Release --logger "trx;LogFileName=$name.trx" --results-directory "$report_dir"; then
    failed=1
  fi
  if [[ ! -s "$report_dir/$name.trx" ]]; then
    echo "Missing TRX for $name" >&2
    failed=1
  fi
done
(( selected > 0 )) || { echo "No test projects selected for $mode" >&2; exit 1; }
exit "$failed"
