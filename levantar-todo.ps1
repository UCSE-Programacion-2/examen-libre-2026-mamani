# levantar-todo.ps1: levanta en Docker MongoDB, Azurite, la API y el frontend (nginx).
# La parte del backend la hace backend\scripts\start-dev-docker.ps1; este script agrega el frontend
# y deja MONGODB_CONNECTION_STRING en backend\.env apuntando a "mongo" (la red interna de Docker).
#
# Uso (desde la raíz del repo):
#   powershell -ExecutionPolicy Bypass -File .\levantar-todo.ps1
#   powershell -ExecutionPolicy Bypass -File .\levantar-todo.ps1 -WebPort 5500
#   powershell -ExecutionPolicy Bypass -File .\levantar-todo.ps1 -Stop
#
# Requisitos: Docker Desktop en ejecución y backend\.env con MONGO_ROOT_USERNAME y MONGO_ROOT_PASSWORD.
# La API queda en http://127.0.0.1:5080, porque frontend\src\api\config.js apunta ahí.

#requires -Version 5.1
param(
    [int]$ApiPort = 5080,
    [int]$WebPort = 8080,
    [int]$TimeoutSeconds = 180,
    [switch]$Stop
)

$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot
$backendDir = Join-Path $root 'backend'
$envFile = Join-Path $backendDir '.env'
$backendStart = Join-Path $backendDir 'scripts\start-dev-docker.ps1'
$webCompose = Join-Path $root 'docker\docker-compose.web.yml'
$frontDir = Join-Path $root 'frontend'
$nginxConf = Join-Path $root 'docker\web\nginx.conf'

. (Join-Path $root 'docker\env-helpers.ps1')

# Archivos de compose: base + desarrollo + frontend. Se ejecuta desde backend\ (ahí está el .env).
$composeFiles = @('-f', 'docker-compose.yml', '-f', 'docker-compose.dev.yml', '-f', $webCompose)

if (-not (Get-Command docker -ErrorAction SilentlyContinue)) {
    throw 'docker no está en el PATH. Instalá Docker Desktop primero.'
}
& docker info *> $null
if ($LASTEXITCODE -ne 0) {
    throw 'El motor de Docker no está corriendo. Iniciá Docker Desktop y reintentá.'
}

Set-Location $backendDir

if ($Stop) {
    Write-Host 'Deteniendo frontend, API, Mongo y Azurite (los volúmenes se conservan)...'
    & docker compose @composeFiles --env-file $envFile down
    if ($LASTEXITCODE -ne 0) { throw "docker compose down falló (código $LASTEXITCODE)." }
    Write-Host 'Listo.'
    return
}

if (-not (Test-Path -LiteralPath $envFile)) {
    throw 'Falta backend\.env. Copiá backend\.env.example a backend\.env y completá los valores.'
}

# 1. Cadena de Mongo para la API dentro de Docker. Se arma desde MONGO_ROOT_* (no se muestran valores).
$mongoUser = Get-EnvValue $envFile 'MONGO_ROOT_USERNAME'
$mongoPassword = Get-EnvValue $envFile 'MONGO_ROOT_PASSWORD'
if ([string]::IsNullOrEmpty($mongoUser) -or [string]::IsNullOrEmpty($mongoPassword)) {
    throw 'Faltan MONGO_ROOT_USERNAME o MONGO_ROOT_PASSWORD en backend\.env.'
}
$connection = New-MongoConnectionString -User $mongoUser -Password $mongoPassword
Set-EnvValue $envFile 'MONGODB_CONNECTION_STRING' ('"' + $connection + '"')
$connection = $null; $mongoPassword = $null
Write-Host 'MONGODB_CONNECTION_STRING actualizada en backend\.env (host: mongo, authSource=admin).'

# 2. Puertos: se rechazan procesos ajenos. Los de Docker Desktop se ignoran.
foreach ($port in @($ApiPort, $WebPort)) {
    $listeners = Get-NetTCPConnection -State Listen -LocalPort $port -ErrorAction SilentlyContinue
    foreach ($listener in $listeners) {
        $owner = Get-Process -Id $listener.OwningProcess -ErrorAction SilentlyContinue
        if ($owner -and $owner.ProcessName -notmatch '^(com\.docker|docker|vpnkit|wslrelay)') {
            throw "El puerto $port ya lo usa '$($owner.ProcessName)' (PID $($owner.Id)). Detenelo o elegí otro puerto con -ApiPort / -WebPort."
        }
    }
}

# 3. Variables para el compose del frontend y CORS. Las del entorno ganan sobre .env.
$env:API_PORT = [string]$ApiPort
$env:WEB_PORT = [string]$WebPort
$env:CORS_ALLOWED_ORIGIN = "http://localhost:$WebPort"
$env:FRONT_DIR = $frontDir
$env:NGINX_CONF = $nginxConf

# 4. Backend: validación, build (usa caché) y espera a /api/health (token verificado). Lo hace su propio script.
#    Si falla (por ejemplo, la API no queda sana), igual se levanta el frontend y el error se muestra al final.
$backendError = $null
Write-Host 'Levantando backend (mongo, azurite, api) con start-dev-docker.ps1...'
try {
    & $backendStart -ApiPort $ApiPort -TimeoutSeconds $TimeoutSeconds
}
catch {
    $backendError = $_.Exception.Message
    Write-Warning "El backend no quedó listo: $backendError"
}

# 5. Frontend. Se levanta DESPUÉS del backend: start-dev-docker usa --remove-orphans y borraría el web si fuera primero.
Write-Host 'Levantando frontend (web)...'
& docker compose @composeFiles --env-file $envFile up -d web
if ($LASTEXITCODE -ne 0) { throw "docker compose up web falló (código $LASTEXITCODE)." }

$deadline = (Get-Date).AddSeconds($TimeoutSeconds)
$webOk = $false
while ((Get-Date) -lt $deadline) {
    try {
        $response = Invoke-WebRequest -Uri "http://localhost:$WebPort/" -UseBasicParsing -TimeoutSec 3
        if ($response.StatusCode -eq 200) { $webOk = $true; break }
    }
    catch {
        Start-Sleep -Seconds 2
    }
}
if (-not $webOk) { throw "El frontend no respondió en http://localhost:$WebPort/ (revisá: docker compose logs web)." }
if ($backendError) { throw "Frontend arriba, pero el backend falló: $backendError. Revisá: docker compose -f docker-compose.yml -f docker-compose.dev.yml logs --tail 20 api" }

$base = "http://127.0.0.1:$WebPort"
Write-Host ''
Write-Host 'Todo levantado. URLs para validar:'
Write-Host "  Tienda:       $base/"
Write-Host "  Login:        $base/src/views/auth/auth.html"
Write-Host "  API health:   http://127.0.0.1:$ApiPort/api/health"
Write-Host ''
Write-Host 'Pantallas de error (directo):'
foreach ($code in @(400, 401, 403, 404, 429, 500, 502, 503, 504)) {
    Write-Host "  $code  $base/src/views/errores/$code.html"
}
Write-Host "  offline  $base/src/views/errores/offline.html"
Write-Host ''
Write-Host "Error 404 real (nginx): $base/ruta-que-no-existe"
Write-Host 'Para apagar: powershell -ExecutionPolicy Bypass -File .\levantar-todo.ps1 -Stop'
