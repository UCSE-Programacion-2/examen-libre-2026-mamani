# Starts the full local stack (MongoDB, Azurite, API) in Docker Desktop with the development override.
# Uses docker-compose.yml + docker-compose.dev.yml and the .env file at the repo root.
# Mongo and Azurite are published on 127.0.0.1 only; the catalog seeds on start.
#
# Usage (from the repo root):
#   powershell -ExecutionPolicy Bypass -File .\scripts\start-dev-docker.ps1
#   powershell -ExecutionPolicy Bypass -File .\scripts\start-dev-docker.ps1 -ApiPort 8081

#requires -Version 5.1
param(
    [int]$ApiPort = 0,
    [int]$TimeoutSeconds = 180
)

$ErrorActionPreference = 'Stop'
$repoRoot = Resolve-Path (Join-Path $PSScriptRoot '..')
Set-Location $repoRoot

$envFile = Join-Path $repoRoot '.env'
$composeArgs = @('compose', '-f', 'docker-compose.yml', '-f', 'docker-compose.dev.yml', '--env-file', $envFile)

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

# 2. .env is required (compose fails on missing required variables).
if (-not (Test-Path -LiteralPath $envFile)) {
    throw 'Missing .env at the repo root. Copy .env.example to .env and fill in the values (the JWT key can be generated with openssl rand -hex 32).'
}

# 3. Resolve the API host port: -ApiPort, then API_PORT from .env, then 8080.
if ($ApiPort -eq 0) {
    $line = Select-String -Path $envFile -Pattern '^\s*API_PORT\s*=\s*(\d+)\s*$' | Select-Object -First 1
    $ApiPort = if ($line) { [int]$line.Matches[0].Groups[1].Value } else { 8080 }
}

# 4. Validate the merged compose config before touching containers.
Write-Host 'Validating compose configuration...'
Invoke-Compose @('config', '--quiet')

# 5. Build and start everything in the background.
Write-Host 'Building and starting containers (mongo, azurite, api)...'
Invoke-Compose @('up', '-d', '--build', '--remove-orphans')

# 6. Wait until Mongo is reachable (/health) and this API instance answers /api/health with the expected token.
. (Join-Path $PSScriptRoot 'health-identity.ps1')
$baseUrl = "http://localhost:$ApiPort"
$expectedToken = Get-ExpectedHealthToken
$healthUrl = "$baseUrl/api/health"
Write-Host "Waiting for $healthUrl (timeout ${TimeoutSeconds}s)..."
$deadline = (Get-Date).AddSeconds($TimeoutSeconds)
$healthy = $false
$lastReason = 'sin respuesta'
while ((Get-Date) -lt $deadline) {
    $mongoReady = $false
    try {
        $probe = Invoke-WebRequest -Uri "$baseUrl/health" -UseBasicParsing -TimeoutSec 5
        $mongoReady = ($probe.StatusCode -eq 200)
    }
    catch {
        $mongoReady = $false
    }
    if ($mongoReady) {
        $identity = Test-ApiIdentity -BaseUrl $baseUrl -ExpectedToken $expectedToken
        $lastReason = $identity.Reason
        if ($identity.Ok) { $healthy = $true; break }
    }
    Start-Sleep -Seconds 3
}

Write-Host ''
if ($healthy) {
    Write-Host 'Stack is up.'
    Write-Host "  API:      $baseUrl"
    Write-Host "  Health:   $healthUrl (token verificado)"
    Write-Host '  MongoDB:  127.0.0.1:27017 (loopback only)'
    Write-Host '  Azurite:  127.0.0.1:10000 (loopback only)'
    Write-Host ''
    Write-Host 'Logs:  docker compose -f docker-compose.yml -f docker-compose.dev.yml logs -f api'
    Write-Host 'Stop:  docker compose -f docker-compose.yml -f docker-compose.dev.yml down'
}
else {
    Write-Warning "API did not report healthy within $TimeoutSeconds seconds. Ultimo motivo: $lastReason"
    Write-Host 'Last API logs:'
    & docker @composeArgs logs --tail 50 api
    throw 'Startup failed. Review the logs above.'
}
