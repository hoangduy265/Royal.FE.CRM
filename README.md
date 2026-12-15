# Royal.FE.CRM — Phân Hệ Quản Trị Khách Hàng (Royal Group)

Dự án phát triển độc lập phân hệ **CRM** trên nền tảng **Royal Enterprise SDK** (`.NET 8` + `Angular 20.2` + `SQL Server Schema [crm]`).

---

## 🚀 1. Khởi Chạy Nhanh Trong 5 Phút (Local Sandbox)

### Bước 1: Cấu hình biến môi trường (`.env`)

Sao chép `.env.example` thành `.env` và điền chuỗi kết nối SQL Server do Team Lead cấp (tài khoản `crm_dev_user`):

```env
CRM_SQL_CONNECTION_STRING=Server=...;Database=RoyalDB;User Id=crm_dev_user;Password=...;TrustServerCertificate=True;Encrypt=False
DEV_MOCK_USER_ID=1
DEV_MOCK_COMPANY_ID=1
```

*(Nếu để trống `CRM_SQL_CONNECTION_STRING`, `DevHost` sẽ tự động chạy chế độ **In-Memory Database** có sẵn dữ liệu mẫu để bạn test UI ngay lập tức).*

### Bước 2: Chạy Backend Sandbox (`http://localhost:5310/swagger`)

```powershell
dotnet run --project .\backend\Royal.Module.Crm.DevHost\Royal.Module.Crm.DevHost.csproj
```

### Bước 3: Chạy Frontend Sandbox (`http://localhost:4310/crm/customers`)

```powershell
yarn --cwd .\frontend install
yarn --cwd .\frontend start
```

---

## 📚 2. Bộ Sổ Tay Bắt Buộc Đọc Trước Khi Code (`docs/`)

| Tài liệu                                                                 | Nội dung cốt lõi                                                                                                                                                                                      |
| :------------------------------------------------------------------------- | :------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| **[01-DEVELOPER-HANDBOOK.md](docs/01-DEVELOPER-HANDBOOK.md)**         | Quy định rạch ròi **✅ PHẢI LÀM · 💡 NÊN LÀM · ⛔ CẤM LÀM** cho Database `[crm]`, Backend `.NET 8`, Frontend `Angular 20` và cơ chế gắn nhãn phân quyền (0% đụng Auth). |
| **[02-UI-UX-COMPONENTS-GUIDE.md](docs/02-UI-UX-COMPONENTS-GUIDE.md)** | Cheat-sheet sử dụng bộ UI chuẩn `@royal/admin-sdk`: `<app-table-data>`, `<app-royal-modal>`, `<app-royal-search-select>`, `*royalPermission`, Light/Dark CSS tokens.                       |
| **[03-DELIVERY-CHECKLIST.md](docs/03-DELIVERY-CHECKLIST.md)**         | Quy trình Dev tự kiểm tra và push source code lên GitHub kèm danh sách `MenuCode` gửi Team Lead (không cần tự đóng gói `.dll`/`.tgz`).                                                |

---

## 📂 3. Cấu Trúc Thư Mục & Vùng Được Phép Chỉnh Sửa

```text
Royal.FE.CRM/
├── sdk/                                # ⛔ KHÔNG SỬA (Gói SDK biên dịch từ Core)
├── backend/
│   ├── Royal.Module.Crm/               # ✅ CODE BACKEND TẠI ĐÂY (Xuất ra Royal.Module.Crm.dll)
│   ├── Royal.Module.Crm.DevHost/       # ⚠️ Chỉ là vỏ chạy Swagger local, KHÔNG viết nghiệp vụ vào đây
│   └── Royal.Module.Crm.Tests/         # ✅ Viết Unit Test tại đây (Không tắt CrmArchitectureTests)
├── frontend/
│   └── projects/
│       ├── feature-crm/                # ✅ CODE FRONTEND TẠI ĐÂY (Xuất ra @royal/feature-crm)
│       └── sandbox-app/                # ⚠️ Chỉ là vỏ chạy giao diện thử, KHÔNG viết nghiệp vụ vào đây
└── scripts/
    ├── validate-crm-rules.ps1          # Chạy kiểm tra tuân thủ quy chuẩn trước khi commit & push GitHub
    └── pack-deliverables.ps1           # Script build/đóng gói tự động (chạy bởi pipeline nghiệm thu của Team Lead sau git pull)
```
