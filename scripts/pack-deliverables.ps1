Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

$CrmRoot = (Resolve-Path (Join-Path $PSScriptRoot '..')).Path
$OutRoot = Join-Path $CrmRoot 'dist-deliverables'
$OutBe   = Join-Path $OutRoot 'be'
$OutFe   = Join-Path $OutRoot 'fe'
$OutDb   = Join-Path $OutRoot 'db'

Write-Host "=== Step 1: Validating All Governance & Architecture Gates ===" -ForegroundColor Cyan
& (Join-Path $PSScriptRoot 'validate-crm-rules.ps1')

if (Test-Path $OutRoot) {
    Remove-Item -Recurse -Force $OutRoot
}
New-Item -ItemType Directory -Force -Path $OutBe, $OutFe, $OutDb | Out-Null

Write-Host "=== Step 2: Exporting Backend Plugin Assembly (Royal.Module.Crm.dll) ===" -ForegroundColor Cyan
$CrmProj = Join-Path $CrmRoot 'backend\Royal.Module.Crm\Royal.Module.Crm.csproj'
dotnet build $CrmProj -c Release /nologo
$BinDir = Join-Path $CrmRoot 'backend\Royal.Module.Crm\bin\Release\net8.0'
Copy-Item (Join-Path $BinDir 'Royal.Module.Crm.dll') $OutBe -Force
if (Test-Path (Join-Path $BinDir 'Royal.Module.Crm.pdb')) {
    Copy-Item (Join-Path $BinDir 'Royal.Module.Crm.pdb') $OutBe -Force
}

Write-Host "=== Step 3: Compiling & Packing Frontend Library (@royal/feature-crm) ===" -ForegroundColor Cyan
node (Join-Path $CrmRoot 'frontend\scripts\build-feature-lib.mjs')
if ($LASTEXITCODE -ne 0) {
    throw "Failed to compile @royal/feature-crm."
}

$FeLibDist = Join-Path $CrmRoot 'frontend\dist\feature-crm'
Push-Location $FeLibDist
try {
    $Packed = (npm pack --quiet).Trim()
    Move-Item (Join-Path $FeLibDist $Packed) (Join-Path $OutFe 'royal-feature-crm-1.0.0.tgz') -Force
}
finally {
    Pop-Location
}

Write-Host "=== Step 4: Collecting Idempotent SQL Scripts ([crm] Schema) ===" -ForegroundColor Cyan
$SqlScriptsDir = Join-Path $CrmRoot 'backend\Royal.Module.Crm\AppDataContext\Migrations\Scripts'
if (Test-Path $SqlScriptsDir) {
    $CombinedSql = Join-Path $OutDb 'crm-migrations-idempotent.sql'
    $SqlFiles = @(Get-ChildItem -Path $SqlScriptsDir -Filter '*.sql' | Sort-Object Name)
    $Sb = [System.Text.StringBuilder]::new()
    foreach ($f in $SqlFiles) {
        [void]$Sb.AppendLine("-- Source: $($f.Name)")
        [void]$Sb.AppendLine((Get-Content -Path $f.FullName -Raw -Encoding UTF8))
        [void]$Sb.AppendLine()
    }
    [System.IO.File]::WriteAllText($CombinedSql, $Sb.ToString(), [System.Text.UTF8Encoding]::new($false))
}

Write-Host "SUCCESS: Deliverables packaged in $OutRoot" -ForegroundColor Green
Get-ChildItem -Path $OutRoot -Recurse -File | Select-Object FullName, Length
