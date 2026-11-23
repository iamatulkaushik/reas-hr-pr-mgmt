<#
  One-click database setup for the HRMS (development PC or server).
  Creates the database if it is missing, then applies every script in database\migrations in number order.
  Scripts that are already applied are skipped, so running it again is safe. A script edited after it was applied stops the run (ADR 0004); for a development database the answer is to start fresh (-Recreate, or type the name when asked).
  Double-click setup-database.cmd, or run:  powershell -ExecutionPolicy Bypass -File scripts\setup-database.ps1
#>
param(
    [string]$Server,
    [string]$Database,
    [switch]$SqlLogin,
    [switch]$Biometric,
    [switch]$Recreate
)
$ErrorActionPreference = 'Stop'
$repo = Split-Path -Parent $PSScriptRoot
Set-Location $repo

function Ask([string]$prompt, [string]$default) {
    $value = Read-Host "$prompt [$default]"
    if ([string]::IsNullOrWhiteSpace($value)) { return $default }
    return $value.Trim()
}

if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    throw 'The .NET SDK was not found. Install the .NET 10 SDK first.'
}
if (-not (Test-Path 'database\migrations')) { throw "database\migrations not found. Run this from the repository (scripts folder)." }

if (-not $Server)   { $Server   = Ask 'SQL Server name' 'DESKTOP-I2SNL1U\SQLEXPRESS' }
if (-not $Database) { $Database = Ask 'Database name' 'HRMS' }
if (-not $PSBoundParameters.ContainsKey('SqlLogin')) {
    $SqlLogin = (Ask 'Sign in with a SQL login instead of Windows login? (y/n)' 'n') -match '^[yY]'
}
if ($SqlLogin) {
    $user = Read-Host 'SQL login name'
    $secure = Read-Host 'Password' -AsSecureString
    $password = [Runtime.InteropServices.Marshal]::PtrToStringAuto([Runtime.InteropServices.Marshal]::SecureStringToBSTR($secure))
    $auth = "User Id=$user;Password=$password"
} else {
    $auth = 'Integrated Security=True'
}
if (-not $PSBoundParameters.ContainsKey('Biometric')) {
    $Biometric = (Ask 'Also apply the biometric special build (punch agent)? (y/n)' 'n') -match '^[yY]'
}

$common = "Encrypt=True;TrustServerCertificate=True"
$quoted = '[' + $Database.Replace(']', ']]') + ']'
Write-Host ''
Write-Host "Checking the database $Database on $Server ..." -ForegroundColor Cyan
$conn = New-Object System.Data.SqlClient.SqlConnection "Server=$Server;Database=master;$auth;$common"
$conn.Open()
try {
    $cmd = $conn.CreateCommand()
    $cmd.CommandText = "SELECT DB_ID(@n)"
    [void]$cmd.Parameters.AddWithValue('@n', $Database)
    $exists = -not ($cmd.ExecuteScalar() -is [DBNull])
    if ($exists) {
        $drop = $Recreate.IsPresent
        if (-not $drop) {
            Write-Host "Database $Database already exists. Migrations that were edited after they were applied to it will stop the run." -ForegroundColor Yellow
            $answer = Read-Host "To DROP it and start fresh (ALL ITS DATA IS LOST) type the database name, or press Enter to keep it"
            $drop = ($answer.Trim() -eq $Database)
        }
        if ($drop) {
            $cmd = $conn.CreateCommand()
            $cmd.CommandText = "ALTER DATABASE $quoted SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE $quoted;"
            [void]$cmd.ExecuteNonQuery()
            Write-Host "Database $Database dropped."
            $exists = $false
        }
    }
    if (-not $exists) {
        $cmd = $conn.CreateCommand()
        $cmd.CommandText = "CREATE DATABASE $quoted;"
        [void]$cmd.ExecuteNonQuery()
        Write-Host "Database $Database created."
    } else {
        Write-Host "Keeping the existing database $Database."
    }
} finally { $conn.Close() }

$env:HRMS_SETUP_CONNECTION = "Server=$Server;Database=$Database;$auth;$common"

Write-Host ''
Write-Host 'Applying the migrations ...' -ForegroundColor Cyan
& dotnet run --project src\Revolution.Setup -c Release -- migrate
if ($LASTEXITCODE -ne 0) { throw "The migrations stopped with an error (exit code $LASTEXITCODE). Fix the script named above and run this again." }

if ($Biometric) {
    Write-Host ''
    Write-Host 'Applying the biometric special build ...' -ForegroundColor Cyan
    & dotnet run --project src\Revolution.Setup -c Release -- migrate database\special\biometric
    if ($LASTEXITCODE -ne 0) { throw "The biometric scripts stopped with an error (exit code $LASTEXITCODE)." }
}

Remove-Item Env:\HRMS_SETUP_CONNECTION -ErrorAction SilentlyContinue
Write-Host ''
Write-Host 'Database is ready.' -ForegroundColor Green
Write-Host 'Next: create the first company and user (see: dotnet run --project src\Revolution.Setup -- add-company / add-user).'