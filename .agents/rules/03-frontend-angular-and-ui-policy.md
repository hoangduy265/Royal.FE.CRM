# Rule 03 — Frontend Angular 20 & Royal UI/UX Policy

1. **UI Template Gate**:
   - Always inspect `.agents/templates/UI Element Template/Light mode/INDEX.md` and `Dark mode/INDEX.md` before building UI.
2. **Mandatory `@royal/admin-sdk` Components**:
   - Page Header: `<app-royal-page-header>`
   - Data Tables: `<app-table-data tableKey="crm-...">` + `<app-pagination>`
   - Modals: `<app-royal-modal>` (Zero PrimeNG)
   - Dropdowns/Selects: `<app-royal-search-select>` (Zero Raw `<select>` Policy)
   - Action Permissions: `*royalPermission="'CRM_...'; bit: 'Create|Update|Delete'"`
   - Route Metadata: Every page route in `crm.routes.ts` MUST declare `data: { menuCode: 'CRM_...', menuTitle: '...' }`.
3. **Dual-Theme Light/Dark CSS**:
   - Use semantic CSS variables (`var(--royal-bg-card)`, `var(--royal-bg-subtle)`, `var(--royal-border)`, `var(--royal-text-title)`, `var(--royal-text-body)`, `var(--royal-text-muted)`, `var(--royal-primary)`).
   - Never hardcode hex surface/text colors (`#fff`, `#ffffff`, `#000`, `#f8fafc`, `#0f172a`, `#1e293b`), never override `:host { --royal-* }`, and never use `ViewEncapsulation.None`.
4. **Angular 20 & SSR Cleanliness**:
   - Standalone components with `ChangeDetectionStrategy.OnPush` and Signals.
   - Manage Reactive Form control disabled state via TypeScript only (`.disable({ emitEvent: false })` / `.enable({ emitEvent: false })`); never bind `[disabled]` on an element with `formControlName`.
   - Guard browser globals (`window`, `localStorage`) with `isPlatformBrowser(inject(PLATFORM_ID))`.
   - Services only return `HttpClient` Observables and rethrow errors; UI error toasts (`RoyalErrorHandlerService` / `RoyalToastService`) and confirmations (`RoyalConfirmationService`) belong strictly in Pages/Components.
