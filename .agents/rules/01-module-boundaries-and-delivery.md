# Rule 01 — Module Boundaries & Deliverable Governance

1. **Editable Zones**:
   - Backend Plugin: `backend/Royal.Module.Crm/` (`AppDataContext/`, `Constants/`, `Models/`, `Contracts/`, `Interfaces/`, `Services/`, `Controllers/`, `Extensions/`).
   - Backend Tests: `backend/Royal.Module.Crm.Tests/`.
   - Frontend Library: `frontend/projects/feature-crm/src/lib/` (`pages/`, `components/`, `services/`, `models/`, `crm.routes.ts`).
2. **Read-Only / Non-Deliverable Zones**:
   - `sdk/be/*.nupkg` and `sdk/fe/*.tgz` are integrity-checked via SHA-256 by the Team Lead's Automated Auditor. Modifying them will immediately block delivery.
   - `Royal.Module.Crm.DevHost` and `projects/sandbox-app` are local runners only and are discarded when integrating into Host Production. Never place business logic inside them.
3. **Secrets**:
   - Never commit `.env` or real connection strings/passwords into Git or `appsettings.json`.
