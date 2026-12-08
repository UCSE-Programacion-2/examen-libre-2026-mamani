# Starts only the local infrastructure (MongoDB and Azurite) in Docker Desktop.
# The API is NOT started: run it from Visual Studio (F5) or with "dotnet run".
# Uses docker-compose.yml + docker-compose.dev.yml, so ports are published on 127.0.0.1 only:
#   MongoDB: 127.0.0.1:27017    Azurite (blob): 127.0.0.1:10000
#
# Usage (from the repo root):
#   powershell -ExecutionPolicy Bypass -File .\scripts\start-dev-infra.ps1

#requires -Version 5.1
param(
    [int]$TimeoutSeconds = 120
)

$ErrorActionPreference = 'Stop'
$repoRoot = Resolve-Path (Join-Path $PSScriptRoot '..')
Set-Location $repoRoot

$envFile = Join-Path $repoRoot '.env'
$composeArgs = @('compose', '-f', 'docker-compose.yml', '-f', 'docker-compose.dev.yml', '--env-file', $envFile)
$services = @('mongo', 'azurite')

function Invoke-Compose {
    param([string[]]$Arguments)
    & docker @composeArgs @Arguments
    if ($LASTEXITCODE -ne 0) {
        throw "docker compose $($Arguments -join ' ') failed (exit code $LASTEXITCODE)."
    }
}

# 1. Docker Desktop must be running.
if (-not (Get-Command docker -ErrorAction SilentlyContinue)) {
    throw 'docker is not on PATH. Install Docker Desktop first.'
}
& docker info *> $null
if ($LASTEXITCODE -ne 0) {
    throw 'Docker engine is not running. Start Docker Desktop and retry.'
}

# 2. .env is required: compose validates all required variables, even for a subset of services.
if (-not (Test-Path -LiteralPath $envFile)) {
    throw 'Missing .env at the repo root. Copy .env.example to .env and fill in the values.'
}

# 3. Start only mongo and azurite.
Write-Host "Starting $($services -join ', ')..."
Invoke-Compose (@('up', '-d', '--remove-orphans') + $services)

# 4. Wait until mongo reports healthy (its healthcheck runs the authenticated ping).
$mongoContainer = (& docker @composeArgs ps -q mongo).Trim()
if (-not $mongoContainer) { throw 'mongo container was not created.' }

Write-Host 'Waiting for mongo to become healthy...'
$deadline = (Get-Date).AddSeconds($TimeoutSeconds)
$status = ''
while ((Get-Date) -lt $deadline) {
    $status = (& docker inspect --format '{{.State.Health.Status}}' $mongoContainer).Trim()
    if ($status -eq 'healthy') { break }
    Start-Sleep -Seconds 3
}
if ($status -ne 'healthy') {
    Write-Host 'Last mongo logs:'
    & docker @composeArgs logs --tail 30 mongo
    throw "mongo is not healthy after $TimeoutSeconds seconds (status: '$status')."
}

Write-Host ''
Write-Host 'Infrastructure is up.'
Write-Host '  MongoDB:  mongodb://USER:PASSWORD@127.0.0.1:27017/curl_milanesa?authSource=admin'
Write-Host '  Azurite:  http://127.0.0.1:10000/devstoreaccount1'
Write-Host ''
Write-Host 'Run the API from Visual Studio (F5) or: dotnet run --project src\CurlAndMilanesa.Api'
Write-Host 'Stop infra: docker compose -f docker-compose.yml -f docker-compose.dev.yml stop mongo azurite'
