#!/usr/bin/env bash

set -Eeuo pipefail

repo_root="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
pid_file="$repo_root/.tenant-billing-api.pid"

cd "$repo_root"

echo "[1/2] Encerrando a API local..."
if [[ -f "$pid_file" ]]; then
    api_pid="$(<"$pid_file")"
    if kill -0 "$api_pid" 2>/dev/null; then
        kill "$api_pid" 2>/dev/null || true
        for attempt in {1..10}; do
            kill -0 "$api_pid" 2>/dev/null || break
            sleep 1
        done
        if kill -0 "$api_pid" 2>/dev/null; then
            kill -9 "$api_pid" 2>/dev/null || true
        fi
        echo "Processo $api_pid encerrado."
    else
        echo "Nenhuma API local encontrada pelo PID salvo."
    fi
    rm -f "$pid_file"
else
    echo "Nenhum PID de API salvo encontrado."
fi

for api_pid in $(lsof -ti tcp:5066 2>/dev/null || true); do
    api_command="$(ps -p "$api_pid" -o command= 2>/dev/null || true)"
    if [[ "$api_command" == *"TenantBilling.Api"* ]]; then
        kill "$api_pid" 2>/dev/null || true
        echo "Processo $api_pid encontrado na porta 5066 e encerrado."
    fi
done

echo "[2/2] Parando PostgreSQL..."
docker compose down

echo
echo "Ambiente local parado. O volume do PostgreSQL foi preservado."
docker compose ps
