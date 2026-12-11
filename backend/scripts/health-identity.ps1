# Verifica que el API que responde en un puerto sea esta instancia del proyecto.
# El token viene de Health:Token (appsettings.json de la API). Una variable de entorno Health__Token lo reemplaza,
# igual que hace ASP.NET dentro del contenedor.
#
# Uso desde otro script:  . "$PSScriptRoot/health-identity.ps1"

$script:healthRepoRoot = Resolve-Path (Join-Path $PSScriptRoot '..')

function Get-ExpectedHealthToken {
    if (-not [string]::IsNullOrWhiteSpace($env:Health__Token)) {
        return $env:Health__Token
    }
    $settingsPath = Join-Path $script:healthRepoRoot 'src/CurlAndMilanesa.Api/appsettings.json'
    $settings = Get-Content -Raw -Path $settingsPath | ConvertFrom-Json
    $token = $settings.Health.Token
    if ([string]::IsNullOrWhiteSpace($token)) {
        throw "No hay Health:Token configurado en $settingsPath."
    }
    return $token
}

function Test-ApiIdentity {
    param(
        [Parameter(Mandatory)][string]$BaseUrl,
        [Parameter(Mandatory)][string]$ExpectedToken
    )
    # Devuelve un objeto con Ok y Reason para que el llamador pueda mostrar por qué falla.
    try {
        $response = Invoke-RestMethod -Uri "$BaseUrl/api/health" -TimeoutSec 5
    }
    catch {
        return [pscustomobject]@{ Ok = $false; Reason = "sin respuesta en $BaseUrl/api/health" }
    }
    if ($response.status -ne 'ok') {
        return [pscustomobject]@{ Ok = $false; Reason = "status '$($response.status)'" }
    }
    if ($response.token -ne $ExpectedToken) {
        return [pscustomobject]@{ Ok = $false; Reason = 'el token no coincide: otro servicio responde en ese puerto' }
    }
    return [pscustomobject]@{ Ok = $true; Reason = 'ok' }
}
