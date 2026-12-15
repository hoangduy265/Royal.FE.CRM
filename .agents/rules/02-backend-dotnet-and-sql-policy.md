# Rule 02 — Backend .NET 8 & SQL Server `[crm]` Policy

1. **Schema Isolation**:
   - Every writable entity MUST map explicitly to schema `crm` with `CRM_` table prefix: `builder.ToTable("CRM_<EntityPlural>", "crm")`.
   - Shared directory projections (`vw_Users`, `vw_Companies`, `vw_Departments`, `vw_Employees`) MUST map via `.ToView("vw_...", "directory")` with `.HasNoKey()`.
   - Never create physical Foreign Keys (`REFERENCES`) outside `[crm]`. Store `CompanyId`, `DepartmentId`, `OwnerUserId` as `int` / `int?` with non-clustered indexes.
   - Never use `DROP TABLE` or `TRUNCATE TABLE`.
2. **Query Performance & Anti-2627**:
   - Inject `IDbContextFactory<CrmDbContext>` into Services.
   - Read endpoints MUST use `.AsNoTracking()` and `.Select(...)` DTO projection with SQL pushdown (`Where`, `OrderBy`, `Skip`, `Take`, `CountAsync`).
   - Zero N+1: Never execute `await db...` inside loops.
   - Safe Upsert: Always pre-check `Local` + `AsNoTracking().AnyAsync(...)` before inserting unique records; never catch SQL `2627`/`2601` exceptions for control flow.
3. **Security & Package Alignment**:
   - Keep `Microsoft.EntityFrameworkCore.*` pinned to `8.0.11`.
   - Decorate every endpoint with `[RequireMenuPermission("CRM_...", PermissionBits.X)]`. Never use `[AllowAnonymous]`.
   - Always scope queries and mutations by `IRoyalCurrentUserContext.CompanyId`.
   - Return `ApiResponse<TDto>` from all Controller actions; never expose EF entities directly.
