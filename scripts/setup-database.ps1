param(
    [string]$Server = "(localdb)\MSSQLLocalDB",
    [switch]$Reset
)

$ErrorActionPreference = "Stop"

if (-not $Reset) {
    Write-Host "This script recreates PPIUEnrollmentDB and deletes existing local data." -ForegroundColor Yellow
    Write-Host "Run again with: .\scripts\setup-database.ps1 -Reset" -ForegroundColor Yellow
    exit 1
}

$sqlcmd = Get-Command sqlcmd -ErrorAction SilentlyContinue
if ($null -eq $sqlcmd) {
    throw "sqlcmd was not found. Install SQL Server command-line tools or use SQL Server Management Studio."
}

$databaseFolder = Join-Path $PSScriptRoot "..\Database"
$scripts = @(
    "00_ResetDatabase.sql",
    "01_Tables.sql",
    "02_StoredProcedures.sql",
    "03_SeedData.sql",
    "04_Verify.sql"
)

foreach ($script in $scripts) {
    $path = Join-Path $databaseFolder $script
    if (-not (Test-Path -LiteralPath $path)) {
        throw "Missing database script: $path"
    }

    Write-Host "Running $script..." -ForegroundColor Cyan
    & sqlcmd -S $Server -E -b -i $path
    if ($LASTEXITCODE -ne 0) {
        throw "Database script failed: $script"
    }
}

Write-Host "PPIUEnrollmentDB setup completed." -ForegroundColor Green
Write-Host "Login: admin / Admin@123"
Write-Host "Login: registrar / Registrar@123"
