# Royal Admin Dark Mode UI Mockup & Template Index

Tài liệu và bộ **HTML UI Mockup mẫu cho Dark Mode**, đồng bộ 1:1 với hệ thống token của Royal Platform ([royal-tokens.css](file:///d:/03-ROYAL%20DEV/00-PROJECT/Project-Royal/shared/design-system/royal-tokens.css)) và cấu trúc trong [Light mode/INDEX.md](file:///d:/03-ROYAL%20DEV/00-PROJECT/Project-Royal/.agents/templates/admin/UI%20Element%20Template/Light%20mode/INDEX.md).

## Danh sách Mockup HTML (Mở trực tiếp trên trình duyệt)

| File | Mục đích | Điểm nhấn chính |
|------|----------|-----------------|
| [`dark-mode-shell-preview.html`](./dark-mode-shell-preview.html) | **Mockup App Shell đầy đủ** | So sánh trực tiếp **3 phương án phối màu Sidebar Dark Mode** (Obsidian Slate / Nocturne Burgundy / Carbon Minimal), Header đa tab, FullCalendar Today fix, Bảng nhân sự sửa lỗi `Bộ lọc & Tìm kiếm`, nút `.btn-royal-surface` hover |
| [`list-page-dark.html`](./list-page-dark.html) | **Mẫu Bảng Quản lý Công việc & So sánh UX (Dark)** | So sánh trực tiếp **Mới (Quiet Ghost Actions + Hover Slate trung tính + Tiến độ xanh)** vs **Cũ (Nhiều đỏ + Hover hồng `#fae4e4`)** |
| [`components-showcase-dark.html`](./components-showcase-dark.html) | **Bộ UI Element Catalog (Dark)** | Buttons & Hover Safety Net, Cards, Tabs/Segmented Control, Modal, Toast, Print Guard (`.royal-print-sheet`) |
| [`royal-theme-dark.css`](./royal-theme-dark.css) | **Stylesheet Dark Mode chuẩn** | Token CSS `:root[data-theme="dark"]` & component overrides |

## Quy ước Bảng màu Dark Mode

- **Canvas / Page**: `#0B1120` (`--royal-bg-page`), **Content Body**: `#0F172A` (`--royal-bg-body`)
- **Elevated Card / Modal / Dropdown**: `#182235` (`--royal-bg-card`), **Header Bar**: `#162032` (`--royal-bg-header`)
- **Interactive Hover Surface**: `#243247` (`--royal-bg-hover`)
- **Primary Brand Accent**: `#E11D48` (`--royal-primary`), **Royal Gold**: `#F5D142` (`--royal-gold`)
- **Border Subtle / Strong**: `#2D3B4E` / `#3E4F66`
- **Print Guard**: Khối xem trước/in ấn bọc `.royal-print-sheet` luôn khóa nền `#FFFFFF`, chữ `#1E293B`.
