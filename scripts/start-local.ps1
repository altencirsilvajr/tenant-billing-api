param(
    [switch]$OpenBrowser
)

$ErrorActionPreference = 'Stop'
$repoRoot = Split-Path -Parent $PSScriptRoot
$userDotnet = Join-Path $env:USERPROFILE 'AppData\Local\Microsoft\dotnet\dotnet.exe'
$dotnet = if (Test-Path $userDotnet) { $userDotnet } else { (Get-Command dotnet -ErrorAction Stop).Source }

$apiProject = Join-Path $repoRoot 'src\TenantBilling.Api\TenantBilling.Api.csproj'
$infraProject = Join-Path $repoRoot 'src\TenantBilling.Infrastructure\TenantBilling.Infrastructure.csproj'
$composeFile = Join-Path $repoRoot 'docker-compose.yml'
$apiProcess = $null

try {
    Push-Location $repoRoot

    Write-Host '[1/4] Subindo PostgreSQL...' -ForegroundColor Cyan
    docker compose -f $composeFile up -d

    Write-Host '[2/4] Restaurando ferramenta EF Core...' -ForegroundColor Cyan
    & $dotnet tool restore
    if ($LASTEXITCODE -ne 0) { throw 'Falha ao restaurar a ferramenta EF Core.' }

    Write-Host '[3/4] Aplicando migrations...' -ForegroundColor Cyan
    & $dotnet tool run dotnet-ef database update --project $infraProject --startup-project $apiProject
    if ($LASTEXITCODE -ne 0) { throw 'Falha ao aplicar as migrations.' }

    Write-Host '[4/4] Iniciando API...' -ForegroundColor Cyan
    $apiProcess = Start-Process -FilePath $dotnet -ArgumentList @('run', '--project', $apiProject) -WorkingDirectory $repoRoot -NoNewWindow -PassThru
    $healthUri = 'http://localhost:5066/api/health'
    $ready = $false
    for ($attempt = 1; $attempt -le 30; $attempt++) {
        try {
            $health = Invoke-RestMethod -Uri $healthUri -TimeoutSec 2
            if ($health.status -eq 'ok') { $ready = $true; break }
        } catch { Start-Sleep -Seconds 1 }
    }
    if (-not $ready) { throw 'A API nao respondeu ao health check em http://localhost:5066/api/health.' }

    Write-Host ''
    Write-Host 'Ambiente local pronto. Mantenha esta janela aberta.' -ForegroundColor Green
    Write-Host 'Lab visual:   http://localhost:5066/lab'
    Write-Host 'Swagger UI:   http://localhost:5066/swagger'
    Write-Host 'OpenAPI JSON:  http://localhost:5066/openapi/v1.json'
    Write-Host 'Docker status:' -ForegroundColor Yellow
    docker compose -f $composeFile ps

    if ($OpenBrowser) {
        Start-Process 'http://localhost:5066/lab'
        Start-Process 'http://localhost:5066/swagger'
    }

    Write-Host 'Pressione Ctrl+C para encerrar a API (o PostgreSQL permanece no Docker).' -ForegroundColor DarkGray
    Wait-Process -Id $apiProcess.Id
}
finally {
    if ($apiProcess -and -not $apiProcess.HasExited) { Stop-Process -Id $apiProcess.Id }
    Pop-Location -ErrorAction SilentlyContinue
}
