# Claude Code Instructions — Royal.FE.CRM

Read and strictly follow all mandatory architectural, SQL Server `[crm]` schema, and Angular 20 UI/UX rules defined in:
- `AGENTS.md`
- `.agents/rules/01-module-boundaries-and-delivery.md`
- `.agents/rules/02-backend-dotnet-and-sql-policy.md`
- `.agents/rules/03-frontend-angular-and-ui-policy.md`
- `docs/01-DEVELOPER-HANDBOOK.md`

Always verify changes by running:
`powershell -NoProfile -ExecutionPolicy Bypass -File .\scripts\validate-crm-rules.ps1`
