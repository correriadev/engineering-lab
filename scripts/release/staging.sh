#!/usr/bin/env bash
set -euo pipefail
manifest=${1:?release manifest required}
mode=${2:-}
if [[ -n "$mode" && "$mode" != "--allow-local-registry" ]]; then
  echo "Unexpected staging mode" >&2; exit 1
fi
images=$(python3 - "$manifest" "$mode" <<'PYCODE'
import json, sys
from scripts.release.manifest import validate
with open(sys.argv[1], encoding='utf-8') as f:
    manifest = validate(json.load(f), allow_local=sys.argv[2] == '--allow-local-registry')
for name in ('psp', 'worker', 'participant'):
    print(manifest['images'][name])
PYCODE
)
mapfile -t refs <<< "$images"
export PIX_PSP_IMAGE=${refs[0]} PIX_WORKER_IMAGE=${refs[1]} PIX_PARTICIPANT_IMAGE=${refs[2]}
export COMPOSE_PROJECT_NAME="pix-release-${GITHUB_RUN_ID:-local}-${GITHUB_RUN_ATTEMPT:-1}"
export COMPOSE_FILE="docker-compose.yml:scripts/release/staging.yml"
export PIX_SQL_PASSWORD="Aa2!$(openssl rand -hex 18)"
export PIX_BROKER_PASSWORD="$(openssl rand -hex 24)"
if [[ -n ${GITHUB_ACTIONS:-} ]]; then
  echo "::add-mask::$PIX_SQL_PASSWORD"
  echo "::add-mask::$PIX_BROKER_PASSWORD"
fi
mkdir -p artifacts/release
cleanup() {
  result=$?
  if (( result != 0 )); then
    printf '{"result":"failed","exitCode":%d}\n' "$result" > artifacts/release/staging-failure.json
  fi
  docker compose down --volumes --remove-orphans || true
  exit "$result"
}
trap cleanup EXIT
docker compose pull psp worker participant
docker compose up -d --no-build
scripts/ci/wait-http.sh http://127.0.0.1:5100/health/ready http://127.0.0.1:5101/health
python3 scripts/release/smoke.py
