# Helpers para leer y actualizar backend\.env sin imprimir valores. Los usa levantar-todo.ps1.

# Devuelve el valor de una clave (sin comillas exteriores) o $null si no existe.
function Get-EnvValue {
    param([string]$Path, [string]$Key)
    if (-not (Test-Path -LiteralPath $Path)) { return $null }
    foreach ($line in [IO.File]::ReadAllLines($Path)) {
        if ($line -match ('^\s*' + [regex]::Escape($Key) + '\s*=\s*(.*?)\s*$')) {
            $value = $Matches[1]
            if ($value.Length -ge 2 -and (($value[0] -eq '"' -and $value[-1] -eq '"') -or ($value[0] -eq "'" -and $value[-1] -eq "'"))) {
                $value = $value.Substring(1, $value.Length - 2)
            }
            return $value
        }
    }
    return $null
}

# Reemplaza una clave existente o la agrega al final. El valor se escribe tal cual (quien llama pone las comillas).
# Escribe en UTF-8 sin BOM, porque Docker Compose no siempre acepta el BOM en el archivo de entorno.
function Set-EnvValue {
    param([string]$Path, [string]$Key, [string]$RawValue)
    $lines = [System.Collections.Generic.List[string]]::new()
    $found = $false
    foreach ($line in [IO.File]::ReadAllLines($Path)) {
        if ($line -match ('^\s*' + [regex]::Escape($Key) + '\s*=')) {
            $lines.Add("$Key=$RawValue")
            $found = $true
        }
        else {
            $lines.Add($line)
        }
    }
    if (-not $found) { $lines.Add("$Key=$RawValue") }
    [IO.File]::WriteAllLines($Path, $lines.ToArray(), (New-Object Text.UTF8Encoding($false)))
}

# Cadena para la API DENTRO de Docker: host "mongo" (nombre del servicio), authSource=admin,
# y usuario y clave escapados para que @ : / ? # % no rompan la URI.
function New-MongoConnectionString {
    param([string]$User, [string]$Password)
    $encUser = [Uri]::EscapeDataString($User)
    $encPassword = [Uri]::EscapeDataString($Password)
    return "mongodb://${encUser}:${encPassword}@mongo:27017/curl_milanesa?authSource=admin"
}
