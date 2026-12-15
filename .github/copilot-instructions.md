# GitHub Copilot Custom Instructions — Royal.FE.CRM

Luôn phản hồi giải thích bằng **tiếng Việt**, viết tên biến/hàm/class/comment code bằng **tiếng Anh**, và tuân thủ nghiêm ngặt các luật sau (đồng bộ với `AGENTS.md` & `docs/01-DEVELOPER-HANDBOOK.md`):

1. **Phạm vi**: Chỉ đặt code nghiệp vụ BE trong `backend/Royal.Module.Crm/` và FE trong `frontend/projects/feature-crm/src/lib/`. Không bao giờ sửa `sdk/`, không đặt nghiệp vụ vào `DevHost` hay `sandbox-app`.
2. **Database `[crm]`**:
   - Mọi bảng mới đặt trong schema `crm` (`.ToTable("CRM_<Name>", "crm")`), có Filtered Index `IsDeleted = 0`.
   - Chỉ đọc danh mục chung qua `[directory].[vw_Users]`, `[vw_Companies]`, `[vw_Departments]`, `[vw_Employees]` (`.ToView(..., "directory")`). Cấm tạo FK chéo schema, cấm `DROP TABLE`.
   - Inject `IDbContextFactory<CrmDbContext>`, dùng `.AsNoTracking()` + `.Select()` cho truy vấn đọc, cấm N+1 query trong vòng lặp, áp dụng Safe Upsert (cấm bẫy lỗi `2627/2601`). Giữ EF Core `8.0.11`.
3. **Backend API & Quyền**:
   - Route `[Route("api/crm/...")]`, trả về `ApiResponse<TDto>`, gắn `[RequireMenuPermission("CRM_...", PermissionBits.X)]`, đọc user/company từ `IRoyalCurrentUserContext`, cấm `[AllowAnonymous]`.
4. **Frontend Angular 20 & Royal UI**:
   - Đọc `.agents/templates/UI Element Template/Light mode/INDEX.md` & `Dark mode/INDEX.md` trước khi tạo UI.
   - Dùng `<app-royal-page-header>`, `<app-table-data>`, `<app-pagination>`, `<app-royal-modal>`, `<app-royal-search-select>`, `*royalPermission` từ `@royal/admin-sdk`.
   - **Cấm tuyệt đối**: thẻ `<select>` thô, `primeng`, hardcode mã màu `#fff`/`#000`, `ViewEncapsulation.None`, `[disabled]` trên thẻ có `formControlName`, gọi Toast trong `Service`, `console.log`, `window.confirm()`.
5. **Kiểm chứng**: Chạy `powershell -NoProfile -ExecutionPolicy Bypass -File .\scripts\validate-crm-rules.ps1` đạt 0 lỗi trước khi kết thúc.
