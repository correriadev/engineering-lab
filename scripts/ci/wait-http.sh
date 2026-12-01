#!/usr/bin/env bash
set -euo pipefail
for url in "$@"; do
  ready=false
  for _ in {1..90}; do
    if curl --fail --silent --max-time 2 "$url" > /dev/null; then ready=true; break; fi
    sleep 2
  done
  if [[ $ready != true ]]; then echo "Service did not become ready: $url" >&2; exit 1; fi
done
