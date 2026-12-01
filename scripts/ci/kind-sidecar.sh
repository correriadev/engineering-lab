#!/usr/bin/env bash
# Run against a disposable kind cluster and the current Compose stack.
set -euo pipefail
name="pix-sidecar-$$"
kind create cluster --name "$name" --image kindest/node:v1.33.1@sha256:050072256b9a903bd914c0b2866828150cb229cea0efe5892e2b644d5dd3b34f --wait 120s
forward_pid=''
cleanup() {
  if [[ -n $forward_pid ]]; then kill "$forward_pid" 2>/dev/null || true; fi
  kind delete cluster --name "$name"
}
trap cleanup EXIT
context="kind-$name"
sql_id=$(docker compose ps -q sql)
network=$(docker inspect --format '{{range $key, $v := .NetworkSettings.Networks}}{{$key}}{{end}}' "$sql_id")
service_ip() {
  docker inspect --format "{{(index .NetworkSettings.Networks \"$network\").IPAddress}}" "$(docker compose ps -q "$1")"
}
docker network connect "$network" "$name-control-plane"
kind load docker-image --name "$name" pix-lab-psp:local
k=(kubectl --context "$context")
# Stream configuration on stdin so that no connection strings appear in command arguments.
{
  printf 'ConnectionStrings__Pix=Server=%s,1433;Database=Pix;User Id=sa;Password=%s;Encrypt=True;TrustServerCertificate=True\n' "$(service_ip sql)" "$PIX_SQL_PASSWORD"
  printf 'ConnectionStrings__Redis=%s:6379\n' "$(service_ip redis)"
  printf 'Directory__BaseUrl=http://%s:8080\n' "$(service_ip participant)"
  printf 'ASPNETCORE_HTTP_PORTS=8080\n'
} | "${k[@]}" create secret generic pix-env --from-env-file=/dev/stdin >/dev/null
"${k[@]}" create configmap collector --from-file=infra/kind/collector.py >/dev/null
"${k[@]}" apply -f infra/kind/deployment.yml
"${k[@]}" rollout status deployment/pix-psp --timeout=240s
pod=$("${k[@]}" get pod -l app=pix-psp -o jsonpath='{.items[0].metadata.name}')
"${k[@]}" port-forward "pod/$pod" 15102:8080 >/dev/null 2>&1 &
forward_pid=$!
scripts/ci/wait-http.sh http://localhost:15102/health
mkdir -p artifacts/raw
PIX_KIND_CONTEXT="$context" PIX_KIND_POD="$pod" python3 -m pytest -q infra/kind/test_sidecar.py --junitxml=artifacts/raw/sidecar.xml -o junit_logging=all
