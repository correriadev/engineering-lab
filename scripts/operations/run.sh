#!/usr/bin/env bash
# A disposable, isolated Compose project. No existing project or volume is touched.
set -euo pipefail
cd "$(dirname "$0")/../.."
export COMPOSE_PROJECT_NAME="pix-ops-$(openssl rand -hex 6)"
export PIX_SQL_PASSWORD="Aa2!$(openssl rand -hex 18)"
export PIX_BROKER_PASSWORD="$(openssl rand -hex 24)"
if [[ -n "${GITHUB_ACTIONS:-}" ]]; then
  echo "::add-mask::$PIX_SQL_PASSWORD"
  echo "::add-mask::$PIX_BROKER_PASSWORD"
fi
cleanup() {
  local failed=0
  docker compose down --volumes --remove-orphans --rmi local >/dev/null 2>&1 || failed=1
  docker image rm "pix-ops-psp:${COMPOSE_PROJECT_NAME}" >/dev/null 2>&1 || true
  return "$failed"
}
finish() {
  local status=$?
  trap - EXIT
  if ! cleanup; then
    echo "Failed to tear down the disposable Compose project." >&2
    status=1
  fi
  if [[ -n "${override:-}" ]]; then rm -f "$override"; fi
  exit "$status"
}
trap finish EXIT
trap 'exit 130' INT
trap 'exit 143' TERM
mkdir -p artifacts/operations
rm -f artifacts/operations/evidence.json
# Avoid fixed host ports and volumes. Override ports using a temporary Compose file.
override=$(mktemp)
cat > "$override" <<'YAML'
services:
  sql:
    ports: !reset []
  rabbitmq:
    ports: !reset []
  redis:
    ports: !reset []
  psp:
    image: pix-ops-psp:${COMPOSE_PROJECT_NAME}
    ports: !override
      - "127.0.0.1::8080"
  participant:
    ports: !override
      - "127.0.0.1::8080"
YAML
export COMPOSE_FILE="docker-compose.yml:$override"
docker compose up -d --build >/dev/null
export PIX_PSP_URL="http://$(docker compose port psp 8080)"
export PIX_PARTICIPANT_URL="http://$(docker compose port participant 8080)"
scripts/ci/wait-http.sh "$PIX_PSP_URL/health/ready" "$PIX_PARTICIPANT_URL/health"
python3 scripts/operations/exercise.py
