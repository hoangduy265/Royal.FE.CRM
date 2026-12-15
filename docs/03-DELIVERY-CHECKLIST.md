# ✅ Quy Trình Kiểm Tra & Push Source Code Lên GitHub (Gửi Team Lead)

Trước mỗi lần tạo Pull Request / push đợt release mới lên GitHub để Team Lead `git pull` về nghiệm thu, bạn **BẮT BUỘC** thực hiện đủ 3 bước sau *(Dev **không cần** tự đóng gói `.dll` / `.tgz` — hệ thống kiểm định của Team Lead sẽ tự build & đóng gói sau khi `git pull`)*:

---

## Bước 1: Chạy Kiểm Tra Quy Chuẩn Tự Động (`validate-crm-rules.ps1`)
Từ thư mục gốc `Royal.FE.CRM/`, chạy lệnh:
```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\scripts\validate-crm-rules.ps1
```
Lệnh này sẽ tự động kiểm tra:
- Không lộ file `.env` hoặc file `*_ADMIN_ONLY_*.sql` vào Git.
- Không chỉnh sửa trái phép thư mục `sdk/`.
- Vượt qua 100% bài kiểm tra kiến trúc Backend (`CrmArchitectureTests`: đúng schema `[crm]`, đúng `ApiResponse<T>`, gắn đủ `[RequireMenuPermission]`, không dùng API cấm).
- Vượt qua 100% bài kiểm tra giao diện Frontend (`check-crm-ui-compliance.mjs`: không dùng `<select>` thô, không hardcode màu hex, không cài `primeng`, không dùng `[disabled]` sai quy tắc, khai báo đủ `data.menuCode`).

---

## Bước 2: Kiểm Tra Lại Script SQL & Push Source Code Lên GitHub
1. Nếu có thêm/sửa bảng hoặc cột trong schema `[crm]`, đảm bảo đã có script SQL **idempotent** (`IF OBJECT_ID ... IS NULL`, tuyệt đối không dùng `DROP TABLE`) tại `backend/Royal.Module.Crm/AppDataContext/Migrations/Scripts/`.
2. Chỉ commit & push **source code** lên GitHub (`dist-deliverables/`, `bin/`, `obj/`, `.env`, `*_ADMIN_ONLY_*.sql` đã được chặn sẵn trong `.gitignore`).
3. **Không cần** chạy `pack-deliverables.ps1` hay gửi file build `.dll`/`.tgz` riêng cho Team Lead.

---

## Bước 3: Điền Bảng Kê Khai Gửi Trong Mô Tả PR / Tin Nhắn Bàn Giao Cho Team Lead
Copy mẫu ngắn gọn dưới đây dán vào mô tả Pull Request để Team Lead `git pull` về tự kiểm định, build và bật Menu/Phân quyền trên hệ thống chính:

```markdown
### 📋 Kê Khai Bàn Giao Đợt Release CRM (Source-Only Push)
1. **MenuCode & Màn hình mới / cập nhật**:
   - `CRM_CUSTOMER` — Đường dẫn FE: `/crm/customers` — Tên menu: `Khách hàng CRM`
2. **Bảng Database `[crm]` mới / thay đổi**:
   - `[crm].[CRM_Customers]` (Đã kiểm tra script idempotent `IF OBJECT_ID ... IS NULL`, không có `DROP TABLE`)
3. **Kết quả tự kiểm định trước khi push**:
   - `validate-crm-rules.ps1`: PASS (0 errors, 0 UI violations)
```

---

> 💡 **Ghi chú quy trình phía Team Lead sau khi `git pull`**: Team Lead sẽ chạy `audit-external-module.ps1 -ModulePath ".\Royal.FE.CRM" -ExpectedSchema "crm" -RoutePrefix "crm" -IntegrateOnPass` ở workspace chính để tự động quét 7 lớp, build `.dll`/`.tgz`, xuất script SQL idempotent và nạp thẳng vào `Royal.API` + `Royal.FE.Admin`.
