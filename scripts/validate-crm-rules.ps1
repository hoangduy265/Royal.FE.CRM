Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

$CrmRoot = (Resolve-Path (Join-Path $PSScriptRoot '..')).Path

Write-Host "=== [1/4] Checking Git Secret & Admin-Only File Isolation ===" -ForegroundColor Cyan
if (Test-Path (Join-Path $CrmRoot '.git')) {
    $TrackedSecrets = git -C $CrmRoot ls-files ".env" "*_ADMIN_ONLY_*.sql"
    if (-not [string]::IsNullOrWhiteSpace($TrackedSecrets)) {
        throw "CRITICAL SECURITY VIOLATION: Secret or Admin-Only file is tracked in Git: $TrackedSecrets"
    }
}

Write-Host "=== [2/4] Verifying Required Agent Rules & Developer Docs ===" -ForegroundColor Cyan
$RequiredFiles = @(
    'AGENTS.md',
    'CLAUDE.md',
    '.github\copilot-instructions.md',
    '.cursor\rules\royal-crm-governance.mdc',
    'docs\01-DEVELOPER-HANDBOOK.md',
    'docs\02-UI-UX-COMPONENTS-GUIDE.md',
    'docs\03-DELIVERY-CHECKLIST.md',
    'sdk\be\Royal.Core.Abstractions.1.0.0.nupkg',
    'sdk\fe\royal-admin-sdk-1.0.0.tgz'
)
foreach ($rel in $RequiredFiles) {
    $full = Join-Path $CrmRoot $rel
    if (-not (Test-Path $full)) {
        throw "Missing mandatory governance/SDK file: $rel"
    }
}

Write-Host "=== [3/4] Running Frontend Royal UI/UX Compliance Gate ===" -ForegroundColor Cyan
node (Join-Path $CrmRoot 'frontend\scripts\check-crm-ui-compliance.mjs')
if ($LASTEXITCODE -ne 0) {
    throw "Frontend UI compliance check failed."
}

Write-Host "=== [4/4] Running Backend Architecture & Unit Tests ===" -ForegroundColor Cyan
dotnet test (Join-Path $CrmRoot 'backend\Royal.CRM.sln') -c Release /nologo
if ($LASTEXITCODE -ne 0) {
    throw "Backend tests or CrmArchitectureTests failed."
}

Write-Host "SUCCESS: Royal.FE.CRM passed all local governance, UI, and architecture checks!" -ForegroundColor Green
