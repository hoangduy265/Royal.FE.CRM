# 📘 Sổ Tay Lập Trình Viên CRM: PHẢI LÀM · NÊN LÀM · CẤM LÀM

> ⚠️ **Lưu ý quan trọng**: Khi bạn nộp code, hệ thống của Team Lead sẽ chạy **Engine Kiểm Định Tự Động 7 Lớp**. Mọi vi phạm mục **⛔ CẤM LÀM** sẽ tự động bị từ chối nhận bàn giao kèm vị trí dòng lỗi.

---

## 1. Phân Quyền, Xác Thực & Đa Công Ty (Authen / Author / Multi-Tenant)

Bạn **KHÔNG cần và KHÔNG được** tự xây dựng Login, JWT, Cookie, Role hay Guard. Hệ thống Core sẽ tự động bọc bảo mật khi ghép module của bạn lên Server.

| Phân loại | Quy định cụ thể |
| :--- | :--- |
| **✅ PHẢI LÀM** | 1. **Gắn nhãn quyền trên mọi Action/Controller BE**:<br>`[RequireMenuPermission(CrmPermissions.Customers, PermissionBits.Read)]`<br>*(Các bit chuẩn: `Read = 1`, `Create = 2`, `Update = 4`, `Delete = 8`)*.<br>2. **Khai báo `data.menuCode` trên mọi Route trang FE** trong `crm.routes.ts`:<br>`data: { menuCode: 'CRM_CUSTOMER', menuTitle: 'Khách hàng CRM' }`.<br>3. **Gắn `*royalPermission` lên các nút Thêm / Sửa / Xóa trên HTML**:<br>`<button *royalPermission="'CRM_CUSTOMER'; bit: 'Create'">...</button>`.<br>4. **Lấy `UserId` và `CompanyId` hiện tại** hoàn toàn qua `IRoyalCurrentUserContext` được inject vào Service/Controller. |
| **💡 NÊN LÀM** | Dùng thanh công cụ trên đỉnh màn hình **Sandbox (`localhost:4310`)** để bấm thử *"Đổi Công ty"* và bỏ tick *"Test Quyền (Thêm/Sửa/Xóa)"* nhằm kiểm chứng giao diện tự ẩn nút và lọc đúng dữ liệu theo công ty. |
| **⛔ CẤM LÀM** | • **CẤM** gắn `[AllowAnonymous]` lên bất kỳ API nào.<br>• **CẤM** nhận `CompanyId` hoặc `CreatedByUserId` từ body JSON do client gửi lên để tin tưởng tuyệt đối — luôn lấy từ `IRoyalCurrentUserContext`. |

---

## 2. Cơ Sở Dữ Liệu SQL Server & EF Core 8 (`[crm]` Schema)

| Phân loại | Quy định cụ thể |
| :--- | :--- |
| **✅ PHẢI LÀM** | 1. **100% bảng mới đặt trong schema `crm`** và tiền tố `CRM_`: `.ToTable("CRM_Leads", "crm")`.<br>2. **Inject `IDbContextFactory<CrmDbContext>`** vào Service (`await using var db = await _dbFactory.CreateDbContextAsync(ct);`), không inject trực tiếp `CrmDbContext`.<br>3. **Truy vấn đọc (GET/List/Dropdown)**: Bắt buộc có `.AsNoTracking()` và `.Select(x => new MyDto { ... })`, đẩy `Where / OrderBy / Skip / Take / CountAsync` xuống SQL.<br>4. **Safe Upsert (Anti-2627)**: Trước khi `Add`, luôn kiểm tra trùng mã bằng LINQ (Local Tracker + DB) và trả thông báo lỗi nghiệp vụ `ApiResponse.Fail(...)`.<br>5. **Soft Delete + Filtered Index**: Dùng `IsDeleted = false` và đánh Filtered Index `.HasFilter("[IsDeleted] = 0")`. |
| **💡 NÊN LÀM** | Khi cần hiển thị Tên nhân viên phụ trách, Tên phòng ban, Tên công ty: Join trực tiếp với các Read-Only Views có sẵn trong `CrmDbContext` (`db.DirectoryUsers`, `db.DirectoryCompanies`, `db.DirectoryDepartments`, `db.DirectoryEmployees`) trong cùng 1 câu `.Select()` projection để đạt tốc độ `< 15ms`. |
| **⛔ CẤM LÀM** | • **CẤM** tạo bảng vào `[dbo]` hoặc bất kỳ schema nào ngoài `[crm]`.<br>• **CẤM** dùng `.ToTable(...)` lên các View của `[directory]` (chỉ dùng `.ToView(..., "directory")`).<br>• **CẤM** tạo Foreign Key vật lý (`REFERENCES`) từ bảng `[crm]` sang `[directory]` hoặc schema khác (chỉ lưu cột `int OwnerUserId`, `int CompanyId` + đánh Index).<br>• **CẤM** dùng `DROP TABLE` hoặc `TRUNCATE TABLE` trong bất kỳ Migration hay SQL script nào.<br>• **CẤM** gọi query DB bên trong vòng lặp `foreach / for / while` (**Zero N+1 Policy**).<br>• **CẤM** cố tình `INSERT` rồi `catch (DbUpdateException)` mã `2627/2601` (**Anti-2627 Policy**). |

### Ví dụ Đúng ✅ vs Sai ❌ (Safe Upsert & Zero N+1):
```csharp
// ❌ SAI (Bị Tool Audit BLOCK ngay lập tức):
try {
    db.Customers.Add(entity);
    await db.SaveChangesAsync(ct);
} catch (DbUpdateException) { /* Bẫy lỗi trùng khóa 2627 -> CẤM! */ }

// ✅ ĐÚNG CHUẨN ROYAL:
var normalizedCode = request.Code.Trim().ToUpperInvariant();
var exists = db.Customers.Local.Any(x => x.CompanyId == companyId && x.Code == normalizedCode && !x.IsDeleted)
    || await db.Customers.AsNoTracking().AnyAsync(x => x.CompanyId == companyId && x.Code == normalizedCode && !x.IsDeleted, ct);
if (exists)
    return ApiResponse<CrmCustomerDto>.Fail($"Mã khách hàng '{normalizedCode}' đã tồn tại.");
```

---

## 3. Backend Architecture (`.NET 8`)

| Phân loại | Quy định cụ thể |
| :--- | :--- |
| **✅ PHẢI LÀM** | • Đặt file đúng 7 thư mục chuẩn trong `Royal.Module.Crm`: `AppDataContext/`, `Constants/`, `Models/`, `Contracts/`, `Interfaces/`, `Services/`, `Controllers/`.<br>• Mọi API route bắt đầu bằng `[Route("api/crm/...")]` và trả về `ActionResult<ApiResponse<T>>`.<br>• Viết tên class, biến, hàm, comment kỹ thuật bằng **tiếng Anh**; thông báo trả về cho người dùng cuối bằng **tiếng Việt lịch sự, dễ hiểu**.<br>• Giữ nguyên phiên bản `Microsoft.EntityFrameworkCore.*` ở **`8.0.11`** (khớp với Host). |
| **⛔ CẤM LÀM** | • **CẤM** trả thẳng Entity (`CrmCustomer`) ra ngoài Controller mà không qua DTO.<br>• **CẤM** viết code nghiệp vụ vào project vỏ `Royal.Module.Crm.DevHost`.<br>• **CẤM** dùng `System.Diagnostics.Process`, `Environment.Exit`, `File.Delete`, `Directory.Delete` hoặc ghép chuỗi SQL thô. |

---

## 4. Frontend & Giao Diện Chuẩn Royal Admin (`Angular 20.2`)

| Phân loại | Quy định cụ thể |
| :--- | :--- |
| **✅ PHẢI LÀM** | • Trước khi làm màn hình mới, mở xem mẫu chuẩn trong `.agents/templates/UI Element Template/Light mode/` & `Dark mode/` và màn hình mẫu `pages/customer-management`.<br>• Dùng Standalone Component + `ChangeDetectionStrategy.OnPush` + Angular Signals (`signal`, `computed`).<br>• Dùng **100% component từ `@royal/admin-sdk`**:<br>  - Tiêu đề trang: `<app-royal-page-header>`<br>  - Bảng danh sách: `<app-table-data tableKey="crm-...">` + `<app-pagination>`<br>  - Hộp thoại Thêm/Sửa: `<app-royal-modal>`<br>  - Mọi ô chọn Dropdown: `<app-royal-search-select>` (`[searchable]="false"` cho 2–5 mục tĩnh; `[searchable]="true"` cho danh sách dài).<br>• Màu nền, chữ, viền dùng **100% biến CSS** `var(--royal-bg-card)`, `var(--royal-bg-subtle)`, `var(--royal-border)`, `var(--royal-text-title)`, `var(--royal-text-body)`, `var(--royal-text-muted)`.<br>• Dùng **Reactive Forms**, bật/tắt ô nhập qua TypeScript (`this.form.controls.code.disable({ emitEvent: false })`).<br>• Xác nhận xóa dùng `RoyalConfirmationService`; báo lỗi HTTP tại Component qua `RoyalErrorHandlerService`; ghi log qua `RoyalLoggerService`. |
| **⛔ CẤM LÀM** | • **CẤM** cài đặt hoặc import `primeng` / `@primeng/*`.<br>• **CẤM** dùng thẻ `<select>` thô trong Form, Modal hay thanh Bộ lọc.<br>• **CẤM** hardcode mã màu nền/chữ sáng hoặc tối (`#fff`, `#ffffff`, `#000`, `#f8fafc`, `#0f172a`, `#1e293b`...) làm hỏng Dark Mode, hoặc dùng `ViewEncapsulation.None`.<br>• **CẤM** gắn `[disabled]="..."` hoặc `disabled` trên thẻ HTML đã có `formControlName`.<br>• **CẤM** gọi `RoyalToastService` hay `RoyalErrorHandlerService` bên trong `services/*.service.ts` (Service chỉ gọi API và rethrow lỗi).<br>• **CẤM** dùng `console.log`, `console.error`, `window.alert()`, `window.confirm()`, hoặc truy cập trực tiếp `window`/`localStorage` mà không kiểm tra `isPlatformBrowser`. |
