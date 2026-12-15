# ✅ Quy Trình Tự Kiểm Tra & Đóng Gói Bàn Giao Cho Team Lead

Trước mỗi lần tạo Pull Request hoặc bàn giao đợt release mới cho Team Lead, bạn **BẮT BUỘC** thực hiện đủ 3 bước sau:

---

## Bước 1: Chạy Kiểm Tra Quy Chuẩn Tự Động (`validate-crm-rules.ps1`)
Từ thư mục gốc `Royal.FE.CRM/`, chạy lệnh:
```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\scripts\validate-crm-rules.ps1
```
Lệnh này sẽ tự động kiểm tra:
- Không lộ file `.env` hoặc thông tin mật vào Git.
- Không chỉnh sửa trái phép thư mục `sdk/`.
- Vượt qua 100% bài kiểm tra kiến trúc Backend (`CrmArchitectureTests`: đúng schema `[crm]`, đúng `ApiResponse<T>`, gắn đủ `[RequireMenuPermission]`, không dùng API cấm).
- Vượt qua 100% bài kiểm tra giao diện Frontend (`check-crm-ui-compliance.mjs`: không dùng `<select>` thô, không hardcode màu hex, không cài `primeng`, không dùng `[disabled]` sai quy tắc, khai báo đủ `data.menuCode`).

---

## Bước 2: Đóng Gói Thành Phẩm (`pack-deliverables.ps1`)
```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\scripts\pack-deliverables.ps1
```
Đảm bảo lệnh kết thúc với dòng màu xanh `SUCCESS` và sinh đủ bộ file trong `dist-deliverables/`:
- `be/Royal.Module.Crm.dll`
- `fe/royal-feature-crm-1.0.0.tgz`
- `db/crm-migrations-idempotent.sql` *(nếu có thêm/sửa bảng trong `[crm]`)*

---

## Bước 3: Điền Bảng Kê Khai Gửi Trong Mô Tả PR Cho Team Lead
Copy mẫu ngắn gọn dưới đây dán vào mô tả Pull Request để Team Lead bật Menu & Phân quyền trên hệ thống chính:

```markdown
### 📋 Kê Khai Bàn Giao Đợt Release CRM
1. **MenuCode & Màn hình mới / cập nhật**:
   - `CRM_CUSTOMER` — Đường dẫn FE: `/crm/customers` — Tên menu: `Khách hàng CRM`
2. **Bảng Database `[crm]` mới / thay đổi**:
   - `[crm].[CRM_Customers]` (Đã kiểm tra script idempotent `IF OBJECT_ID ... IS NULL`, không có `DROP TABLE`)
3. **Kết quả tự kiểm định**:
   - `validate-crm-rules.ps1`: PASS
   - `pack-deliverables.ps1`: PASS
```
