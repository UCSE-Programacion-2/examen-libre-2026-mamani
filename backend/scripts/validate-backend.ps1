# Valida el backend: build, formato de espacios y reglas de estilo (.editorconfig).
# Si hay violaciones y no se pasa -CheckOnly, las corrige con dotnet format y vuelve a verificar.
#
# Uso:
#   pwsh ./backend/scripts/validate-backend.ps1            # valida y corrige
#   pwsh ./backend/scripts/validate-backend.ps1 -CheckOnly # solo valida (para CI)
#
# Exit code: 0 si todo pasa; 1 si queda algún error.

[CmdletBinding()]
param(
  [switch]$CheckOnly
)

$ErrorActionPreference = 'Stop'
$backendRoot = Split-Path -Parent $PSScriptRoot
$solution = Join-Path $backendRoot 'CurlAndMilanesa.slnx'

Push-Location $backendRoot
try {
  if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    Write-Error 'No se encontró dotnet en el PATH. Instalá el SDK de .NET 10.'
    exit 1
  }

  function Invoke-Dotnet {
    param([string]$Label, [string[]]$Arguments)
    Write-Host "==> $Label" -ForegroundColor Cyan
    & dotnet @Arguments | Out-Host
    return $LASTEXITCODE
  }

  function Test-Format {
    $whitespace = Invoke-Dotnet 'Verificando espacios (whitespace)' @('format', 'whitespace', $solution, '--verify-no-changes')
    $style = Invoke-Dotnet 'Verificando reglas de estilo (IDE0161, IDE0065)' @('format', 'style', $solution, '--verify-no-changes', '--severity', 'warn', '--diagnostics', 'IDE0161', 'IDE0065')
    return ($whitespace -eq 0 -and $style -eq 0)
  }

  # 1. Build: un error de compilación corta la validación.
  if ((Invoke-Dotnet 'Compilando' @('build', $solution, '--nologo')) -ne 0) {
    Write-Host 'FALLO: el build no compila.' -ForegroundColor Red
    exit 1
  }

  # 2. Formato y estilo.
  if (Test-Format) {
    Write-Host 'OK: backend válido.' -ForegroundColor Green
    exit 0
  }

  if ($CheckOnly) {
    Write-Host 'FALLO: hay violaciones de formato o estilo (ejecutar sin -CheckOnly para corregir).' -ForegroundColor Red
    exit 1
  }

  # 3. Corregir y volver a verificar.
  Write-Host 'Hay violaciones: corrigiendo con dotnet format...' -ForegroundColor Yellow
  Invoke-Dotnet 'Corrigiendo espacios' @('format', 'whitespace', $solution) | Out-Null
  Invoke-Dotnet 'Corrigiendo estilo' @('format', 'style', $solution, '--severity', 'warn', '--diagnostics', 'IDE0161', 'IDE0065') | Out-Null

  if (Test-Format) {
    Write-Host 'OK: violaciones corregidas. Revisá git diff antes de commitear.' -ForegroundColor Green
    exit 0
  }

  Write-Host 'FALLO: quedan violaciones que dotnet format no corrige automáticamente.' -ForegroundColor Red
  exit 1
}
finally {
  Pop-Location
}
