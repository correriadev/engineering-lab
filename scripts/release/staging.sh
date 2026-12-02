#!/usr/bin/env bash
set -euo pipefail
manifest=${1:?release manifest required}
shift
local_registry=false
full=false
for option in "$@"; do
  case "$option" in
    --allow-local-registry) local_registry=true ;;
    --full) full=true ;;
    *) echo "Unexpected staging option: $option" >&2; exit 1 ;;
  esac
done
images=$(python3 - "$manifest" "$local_registry" <<'PYCODE'
import json, sys
from scripts.release.manifest import validate
with open(sys.argv[1], encoding='utf-8') as f:
    manifest = validate(json.load(f), allow_local=sys.argv[2] == 'true')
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
export PIX_AUTH_SECRET="$(openssl rand -hex 32)"
export PIX_SQL_CONNECTION="Server=localhost,1433;Database=Pix;User Id=sa;Password=$PIX_SQL_PASSWORD;Encrypt=True;TrustServerCertificate=True"
export PIX_PSP_URL="http://127.0.0.1:5100" PIX_PARTICIPANT_URL="http://127.0.0.1:5101" PIX_REDIS="127.0.0.1:6379"
if [[ -n ${GITHUB_ACTIONS:-} ]]; then
  echo "::add-mask::$PIX_SQL_PASSWORD"
  echo "::add-mask::$PIX_BROKER_PASSWORD"
  echo "::add-mask::$PIX_AUTH_SECRET"
fi
mkdir -p artifacts/release
cleanup() {
  result=$?
  if [[ -d artifacts/raw ]]; then
    python3 scripts/ci/sanitize_evidence.py artifacts/raw artifacts/release/test-results || result=1
  fi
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
if [[ "$full" == true ]]; then
  # Run the existing acceptance suites against these exact pulled image digests.
  scripts/ci/test-dotnet.sh all
  token=$(python3 scripts/ci/lab_token.py account-b)
  if [[ -n ${GITHUB_ACTIONS:-} ]]; then echo "::add-mask::$token"; fi
  bruno_report="$PWD/artifacts/raw/bruno.xml"
  (cd contracts/bruno && bru run --env Local --env-var "labPayerToken=$token" --reporter-junit "$bruno_report")
  python3 -m pytest -q scripts/ci/test_redelivery.py --junitxml=artifacts/raw/redelivery.xml -o junit_logging=all
  python3 -m pytest -q scripts/ci/test_process_recovery.py --junitxml=artifacts/raw/process-recovery.xml -o junit_logging=all
  python3 - <<'PYCODE'
import json
from pathlib import Path
path = Path('artifacts/release/staging.json')
evidence = json.loads(path.read_text(encoding='utf-8'))
evidence['candidateSuites'] = ['dotnet-all', 'bruno', 'broker-redelivery', 'process-recovery']
path.write_text(json.dumps(evidence, indent=2) + '\n', encoding='utf-8')
PYCODE
fi
