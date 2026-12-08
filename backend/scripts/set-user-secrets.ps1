# Loads local development secrets for CurlAndMilanesa.Api into dotnet user-secrets.
# Secrets are stored outside the repository (%APPDATA%\Microsoft\UserSecrets\<id>\secrets.json).
# Nothing secret is written to the repository or printed to the console.
#
# Usage (from the repo root):
#   powershell -ExecutionPolicy Bypass -File .\scripts\set-user-secrets.ps1

#requires -Version 5.1
$ErrorActionPreference = 'Stop'

$projectPath = Join-Path $PSScriptRoot '..\src\CurlAndMilanesa.Api\CurlAndMilanesa.Api.csproj'
if (-not (Test-Path -LiteralPath $projectPath)) {
    throw "API project not found: $projectPath"
}
if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    throw 'dotnet is not on PATH. Install the .NET SDK first.'
}

function ConvertTo-PlainText {
    param([securestring]$SecureValue)
    $bstr = [Runtime.InteropServices.Marshal]::SecureStringToBSTR($SecureValue)
    try {
        return [Runtime.InteropServices.Marshal]::PtrToStringBSTR($bstr)
    }
    finally {
        [Runtime.InteropServices.Marshal]::ZeroFreeBSTR($bstr)
    }
}

# The csproj needs <UserSecretsId>. If it is missing, `dotnet user-secrets init` adds it (documented in docs/SECRETS.md).
if (-not (Select-String -LiteralPath $projectPath -Pattern '<UserSecretsId>' -Quiet)) {
    Write-Host 'UserSecretsId missing in csproj: running dotnet user-secrets init...'
    & dotnet user-secrets init --project $projectPath
    if ($LASTEXITCODE -ne 0) { throw 'dotnet user-secrets init failed.' }
}

function Set-UserSecret {
    param([string]$Key, [string]$Value)
    & dotnet user-secrets set $Key $Value --project $projectPath | Out-Null
    if ($LASTEXITCODE -ne 0) {
        throw "dotnet user-secrets failed for key '$Key'."
    }
    Write-Host "  set $Key"
}

# 1. Jwt:SigningKey: 32 random bytes encoded as 64 hex characters (the API requires at least 32 UTF-8 bytes).
$keyBytes = New-Object byte[] 32
$rng = [Security.Cryptography.RandomNumberGenerator]::Create()
try { $rng.GetBytes($keyBytes) } finally { $rng.Dispose() }
$jwtKey = -join ($keyBytes | ForEach-Object { $_.ToString('x2') })

# 2. MongoDB: ask for user and password (the same values as MONGO_ROOT_USERNAME / MONGO_ROOT_PASSWORD in .env),
#    then build the connection string here, percent-encoding both so @ : / ? # % are safe in the URI.
$mongoUser = (Read-Host 'MongoDB user (MONGO_ROOT_USERNAME in .env)').Trim()
$mongoPassword = ConvertTo-PlainText (Read-Host 'MongoDB password (MONGO_ROOT_PASSWORD in .env)' -AsSecureString)
if ([string]::IsNullOrEmpty($mongoUser) -or [string]::IsNullOrEmpty($mongoPassword)) { throw 'MongoDB user and password are required.' }
$encUser = [Uri]::EscapeDataString($mongoUser)
$encPassword = [Uri]::EscapeDataString($mongoPassword)
$mongoConnection = "mongodb://${encUser}:${encPassword}@127.0.0.1:27017/curl_milanesa?authSource=admin"
$mongoPassword = $null; $encPassword = $null

# 3. Bootstrap admin account.
# Same email rule as frontend/src/api/validation.js (isValidEmail).
$adminEmail = (Read-Host 'Bootstrap:AdminEmail').Trim()
if ($adminEmail -notmatch '^[^\s@]+@[^\s@]+\.[^\s@]+$') { throw 'Admin email is not valid.' }

# Same rules as frontend validation.js: min 8 characters and the confirmation must match.
# The backend also limits BCrypt input to 72 UTF-8 bytes.
do {
    $adminPassword = ConvertTo-PlainText (Read-Host 'Bootstrap:AdminPassword' -AsSecureString)
    $confirmPassword = ConvertTo-PlainText (Read-Host 'Confirm Bootstrap:AdminPassword' -AsSecureString)
    $passwordBytes = [Text.Encoding]::UTF8.GetByteCount($adminPassword)
    $valid = $true
    if ($adminPassword.Length -lt 8) { Write-Warning 'Password must be at least 8 characters.'; $valid = $false }
    elseif ($passwordBytes -gt 72) { Write-Warning 'Password exceeds 72 UTF-8 bytes (BCrypt limit).'; $valid = $false }
    elseif ($adminPassword -cne $confirmPassword) { Write-Warning 'Passwords do not match.'; $valid = $false }
    $confirmPassword = $null
} until ($valid)

Write-Host ''
Write-Host 'Writing user secrets:'
Set-UserSecret 'Jwt:SigningKey' $jwtKey
Set-UserSecret 'MongoDb:ConnectionString' $mongoConnection
Set-UserSecret 'Bootstrap:AdminEmail' $adminEmail
Set-UserSecret 'Bootstrap:AdminPassword' $adminPassword

# Drop plain-text copies from memory as far as PowerShell allows.
$jwtKey = $null; $mongoConnection = $null; $adminPassword = $null

Write-Host ''
Write-Host 'Done. Note: changing Jwt:SigningKey invalidates all previously issued tokens.'
Write-Host 'Verify with: dotnet user-secrets list --project src\CurlAndMilanesa.Api\CurlAndMilanesa.Api.csproj (values are shown; do not paste the output anywhere).'
