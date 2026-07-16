$ErrorActionPreference = 'Stop'
$repoRoot = Split-Path -Parent $PSScriptRoot
$composeFile = Join-Path $repoRoot 'docker-compose.yml'

try {
    Push-Location $repoRoot

    Write-Host '[1/2] Encerrando a API na porta 5066...' -ForegroundColor Cyan
    $connections = Get-NetTCPConnection -LocalPort 5066 -State Listen -ErrorAction SilentlyContinue
    $processIds = $connections | Select-Object -ExpandProperty OwningProcess -Unique
    foreach ($processId in $processIds) {
        if ($processId -and $processId -ne 0) {
            Stop-Process -Id $processId -Force -ErrorAction SilentlyContinue
            Write-Host "Processo $processId encerrado."
        }
    }
    $apiProcesses = Get-CimInstance Win32_Process -ErrorAction SilentlyContinue |
        Where-Object { $_.CommandLine -match 'TenantBilling.Api' } |
        Select-Object -ExpandProperty ProcessId -Unique
    foreach ($processId in $apiProcesses) {
        if ($processId -and $processId -ne $PID) {
            Stop-Process -Id $processId -Force -ErrorAction SilentlyContinue
            Write-Host "Processo auxiliar $processId encerrado."
        }
    }
    if (-not $processIds) { Write-Host 'Nenhuma API local encontrada.' -ForegroundColor DarkGray }

    Write-Host '[2/2] Parando PostgreSQL...' -ForegroundColor Cyan
    docker compose -f $composeFile down
    if ($LASTEXITCODE -ne 0) { throw 'Falha ao parar os servicos Docker.' }

    Write-Host ''
    Write-Host 'Ambiente local parado. O volume do PostgreSQL foi preservado.' -ForegroundColor Green
    docker compose -f $composeFile ps
}
finally {
    Pop-Location -ErrorAction SilentlyContinue
}
