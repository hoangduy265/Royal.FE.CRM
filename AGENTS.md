# Royal.FE.CRM — Mandatory AI Agent Rules

> Mọi AI Coding Assistant (Antigravity, GitHub Copilot, Cursor, Claude Code, Windsurf, Trae) hoạt động trong workspace `Royal.FE.CRM` **BẮT BUỘC** đọc và tuân thủ tuyệt đối toàn bộ quy tắc trong tệp này và thư mục `.agents/rules/`.

## 1. Ranh Giới Cô Lập Tuyệt Đối (Module Boundaries)
- **CHỈ** viết code nghiệp vụ Backend tại `backend/Royal.Module.Crm/` (theo đúng 7 thư mục: `AppDataContext`, `Constants`, `Models`, `Contracts`, `Interfaces`, `Services`, `Controllers`) và Unit Tests tại `backend/Royal.Module.Crm.Tests/`.
- **CHỈ** viết code nghiệp vụ Frontend tại `frontend/projects/feature-crm/src/lib/` (theo đúng 4 thư mục: `pages`, `components`, `services`, `models` + `crm.routes.ts`).
- ⛔ **TUYỆT ĐỐI CẤM** chỉnh sửa bất kỳ tệp nào trong `sdk/`, hoặc đặt code nghiệp vụ vào vỏ chạy thử `Royal.Module.Crm.DevHost` và `sandbox-app`.
- ⛔ **TUYỆT ĐỐI CẤM** tự viết Login, JWT, Cookie, Guard, hoặc cài thêm package UI ngoài (`primeng`, `@angular/material`, `ng-zorro`...).

## 2. Quy Tắc Database `[crm]` & EF Core 8 (Zero Tolerance)
- **Schema `[crm]` Duy Nhất**: Mọi Entity ghi dữ liệu bắt buộc cấu hình `.ToTable("CRM_<Name>", "crm")`. Lịch sử migration lưu tại `[crm].[__EFMigrationsHistory]`.
- **Danh Mục Chỉ Đọc `[directory]`**: Chỉ đọc thông tin User/Company/Department/Employee qua các View `[directory].[vw_Users]`, `[vw_Companies]`, `[vw_Departments]`, `[vw_Employees]` bằng `.ToView(..., "directory")`. **CẤM** tạo Foreign Key vật lý (`REFERENCES`) sang `[directory]` hoặc bất kỳ schema nào ngoài `[crm]`.
- **Cấm Mất Dữ Liệu**: **TUYỆT ĐỐI CẤM** dùng `DROP TABLE` hoặc `TRUNCATE TABLE`. Mọi script SQL phải dùng `IF OBJECT_ID(N'[crm].[...]', N'U') IS NULL`.
- **Hiệu Năng & Chống Trùng Khóa**:
  - Inject `IDbContextFactory<CrmDbContext>` vào Service (không inject trực tiếp `CrmDbContext`).
  - **Zero N+1**: Cấm gọi DB query bên trong vòng lặp `for/foreach/while`.
  - Mọi truy vấn đọc (`GET` / List / Lookup) bắt buộc có `.AsNoTracking()` và `.Select()` projection.
  - **Safe Upsert (Anti-2627)**: Cấm cố tình `INSERT` rồi `catch` lỗi `2627/2601`. Luôn kiểm tra trùng trong `Local` + `AsNoTracking().AnyAsync(...)` trước khi thêm mới.
  - Giữ nguyên phiên bản `Microsoft.EntityFrameworkCore.*` ở **`8.0.11`**.

## 3. Quy Tắc API & Gắn Nhãn Phân Quyền Backend
- Mọi Controller dùng `[Route("api/crm/...")]`, trả về `ActionResult<ApiResponse<T>>` (từ `Royal.Core.Abstractions.Responses`). Cấm trả thẳng Entity ra Controller.
- Mọi Action bắt buộc gắn `[RequireMenuPermission("CRM_<FEATURE>", PermissionBits.Read|Create|Update|Delete)]`. Cấm dùng `[AllowAnonymous]`.
- Lấy `UserId`, `CompanyId`, `DepartmentId` hoàn toàn từ `IRoyalCurrentUserContext`.

## 4. Quy Tắc Frontend Angular 20 & Royal UI/UX (Light + Dark Mode)
- **UI Template Gate**: Trước khi viết HTML/SCSS/TS cho màn hình mới, **BẮT BUỘC** đọc `.agents/templates/UI Element Template/Light mode/INDEX.md` (cùng bản `Dark mode/INDEX.md`) và tham chiếu `pages/customer-management`.
- **100% `@royal/admin-sdk` Components**:
  - Bảng danh sách: `<app-table-data tableKey="crm-...">` + `<app-pagination>`.
  - Hộp thoại Thêm/Sửa: `<app-royal-modal>`.
  - **Zero Raw `<select>` Policy**: Cấm tuyệt đối thẻ `<select>` thô trong Form, Modal, Filter Bar — bắt buộc dùng `<app-royal-search-select>` (`[searchable]="false"` cho 2–5 mục; `[searchable]="true"` cho danh sách dài).
  - Gắn `data: { menuCode: 'CRM_<FEATURE>', menuTitle: '...' }` trên mọi route trang trong `crm.routes.ts` và gắn `*royalPermission` lên các nút Thêm/Sửa/Xóa.
- **Dual-Theme Light/Dark Tokens**: Dùng biến `var(--royal-bg-card)`, `var(--royal-bg-subtle)`, `var(--royal-border)`, `var(--royal-text-title)`, `var(--royal-text-body)`, `var(--royal-text-muted)`, `var(--royal-primary)`. **CẤM** hardcode hex nền/chữ (`#fff`, `#000`, `#f8fafc`, `#0f172a`...), cấm `:host { --royal-* }`, cấm `ViewEncapsulation.None`.
- **Reactive Forms Policy**: Cấm gắn `[disabled]` hoặc `disabled` trên thẻ HTML có `formControlName`; bật/tắt hoàn toàn qua TypeScript (`.disable({ emitEvent: false })` / `.enable({ emitEvent: false })`).
- **SSR & Error Safety**: Kiểm tra `isPlatformBrowser` trước khi chạm `window`/`localStorage`; cấm gọi Toast trong `Service` (chỉ gọi `RoyalErrorHandlerService` / `RoyalToastService` tại Page/Component); dùng `RoyalLoggerService` thay `console.log`; dùng `RoyalConfirmationService` thay `window.confirm()`.

## 5. Kiểm Chứng Bắt Buộc Trước Khi Hoàn Tất Task
Sau mỗi thay đổi code, AI Agent phải chạy và pass 0 lỗi:
```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\scripts\validate-crm-rules.ps1
```
