#!/usr/bin/env bash

set -Eeuo pipefail

repo_root="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
api_project="$repo_root/src/TenantBilling.Api/TenantBilling.Api.csproj"
infra_project="$repo_root/src/TenantBilling.Infrastructure/TenantBilling.Infrastructure.csproj"
pid_file="$repo_root/.tenant-billing-api.pid"
log_file="$repo_root/.tenant-billing-api.log"
api_url="http://localhost:5066"

command -v docker >/dev/null || { echo "Docker não encontrado." >&2; exit 1; }
command -v dotnet >/dev/null || { echo ".NET SDK não encontrado." >&2; exit 1; }

if [[ -f "$pid_file" ]]; then
    existing_pid="$(<"$pid_file")"
    if kill -0 "$existing_pid" 2>/dev/null; then
        echo "A API já está executando (PID $existing_pid)."
        echo "Lab visual: $api_url/lab"
        exit 0
    fi
    rm -f "$pid_file"
fi

cd "$repo_root"

echo "[1/4] Subindo PostgreSQL..."
docker compose up -d

echo "[2/4] Restaurando ferramenta EF Core..."
dotnet tool restore

echo "[3/4] Aplicando migrations..."
dotnet tool run dotnet-ef database update \
    --project "$infra_project" \
    --startup-project "$api_project"

echo "[4/4] Iniciando API..."
nohup env ASPNETCORE_ENVIRONMENT=Development \
    dotnet run --project "$api_project" --urls "$api_url" \
    >"$log_file" 2>&1 < /dev/null &
api_pid=$!
echo "$api_pid" > "$pid_file"

ready=false
for attempt in {1..30}; do
    if health_payload="$(curl --silent --fail "$api_url/api/health" 2>/dev/null)" &&
        [[ "$health_payload" == *'"status":"ok"'* ]]; then
        ready=true
        break
    fi
    sleep 1
done

if [[ "$ready" != true ]]; then
    echo "A API não respondeu ao health check em $api_url/api/health." >&2
    echo "Veja os logs em $log_file" >&2
    kill "$api_pid" 2>/dev/null || true
    rm -f "$pid_file"
    exit 1
fi

if ! kill -0 "$api_pid" 2>/dev/null; then
    echo "A API respondeu ao health check, mas o processo encerrou em seguida." >&2
    echo "Veja os logs em $log_file" >&2
    rm -f "$pid_file"
    exit 1
fi

echo
echo "Ambiente local pronto."
echo "Lab visual:   $api_url/lab"
echo "OpenAPI JSON:  $api_url/openapi/v1.json"
echo "Logs da API:   $log_file"
echo "PID da API:    $api_pid"
docker compose ps

if [[ "${1:-}" == "--open-browser" ]]; then
    open "$api_url/lab"
    open "$api_url/swagger"
fi
