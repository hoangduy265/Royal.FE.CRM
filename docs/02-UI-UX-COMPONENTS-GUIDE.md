# 🎨 Hướng Dẫn Sử Dụng Bộ Giao Diện `@royal/admin-sdk`

Tất cả thành phần UI dùng chung được import trực tiếp từ gói `@royal/admin-sdk`:

```typescript
import {
  RoyalPageHeaderComponent,
  RoyalModalComponent,
  RoyalSearchSelectComponent,
  RoyalSelectOption,
  TableDataComponent,
  TableColumn,
  PaginationComponent,
  PaginationConfig,
  RoyalPermissionDirective,
  RoyalToastService,
  RoyalConfirmationService,
  RoyalErrorHandlerService,
  ROYAL_API_BASE_URL,
} from '@royal/admin-sdk';
```

---

## 1. Tiêu Đề Trang (`<app-royal-page-header>`)
```html
<app-royal-page-header
  title="Quản lý Khách hàng CRM"
  subtitle="Theo dõi hồ sơ khách hàng và giai đoạn chăm sóc theo công ty"
  icon="fas fa-address-book"
  [breadcrumbs]="[
    { label: 'CRM', route: '/crm/customers' },
    { label: 'Khách hàng' }
  ]"
></app-royal-page-header>
```

---

## 2. Ô Chọn Giá Trị Chuẩn (`<app-royal-search-select>` — Thay Thế 100% `<select>`)
- Danh sách ngắn 2–5 mục: đặt `[searchable]="false"`.
- Danh sách dài (Nhân viên, Tỉnh thành, Nguồn khách...): đặt `[searchable]="true"` (hỗ trợ sẵn tìm tiếng Việt có dấu và không dấu).

```html
<!-- Trong Reactive Form (KHÔNG gắn [disabled] trên HTML!) -->
<app-royal-search-select
  formControlName="stage"
  [options]="stageOptions"
  [searchable]="false"
  placeholder="-- Chọn giai đoạn --"
></app-royal-search-select>
```

---

## 3. Bảng Dữ Liệu Thông Minh (`<app-table-data>` + `<app-pagination>`)
Tự động hỗ trợ: Responsive chuyển sang dạng Card trên điện thoại (`< 768px`), sắp xếp cột, ẩn/hiện cột và đổi thứ tự cột lưu riêng theo từng User.

```html
<div class="card card-royal">
  <div class="card-body p-0">
    <app-table-data
      tableKey="crm-customers"
      [columns]="columns"
      [data]="items()"
      [loading]="loading()"
      emptyMessage="Chưa có khách hàng nào phù hợp bộ lọc."
    ></app-table-data>

    <app-pagination
      [config]="pagination()"
      (pageChange)="onPageChange($event)"
    ></app-pagination>
  </div>
</div>
```

---

## 4. Hộp Thoại Thêm / Sửa (`<app-royal-modal>`)
```html
<app-royal-modal
  [(visible)]="modalVisible"
  [header]="editingId() ? 'Cập nhật khách hàng' : 'Thêm mới khách hàng'"
  headerIcon="fas fa-user-tie"
  width="680px"
  [maximizable]="true"
>
  <form [formGroup]="form" id="crmCustomerForm" (ngSubmit)="save()">
    <!-- Nội dung các trường nhập liệu -->
  </form>

  <div royalModalFooter class="d-flex justify-content-end gap-2">
    <button type="button" class="btn btn-royal-surface" (click)="modalVisible.set(false)">
      Hủy
    </button>
    <button type="submit" form="crmCustomerForm" class="btn btn-crimson" [disabled]="saving()">
      <i class="fas fa-save me-1"></i> Lưu thông tin
    </button>
  </div>
</app-royal-modal>
```

---

## 5. Phân Quyền Nút Bấm (`*royalPermission`) & Hộp Thoại Xác Nhận Xóa
```html
<button
  *royalPermission="'CRM_CUSTOMER'; bit: 'Create'"
  type="button"
  class="btn btn-crimson"
  (click)="openCreate()"
>
  <i class="fas fa-plus me-1"></i> Thêm mới
</button>
```

```typescript
this.confirmationService
  .confirm({
    title: 'Xác nhận xóa khách hàng',
    message: `Bạn có chắc chắn muốn xóa khách hàng "${row.fullName}"?`,
    confirmText: 'Xóa',
    cancelText: 'Hủy',
    confirmClass: 'btn-danger',
  })
  .pipe(switchMap((ok) => (ok ? this.customerService.delete(row.id) : of(null))))
  .subscribe({
    next: (res) => {
      if (res) {
        this.toastService.success('Thành công', 'Đã xóa khách hàng.');
        this.loadData();
      }
    },
    error: (err) =>
      this.errorHandler.handleHttpError(err, {
        action: 'Xóa khách hàng',
        defaultTitle: 'Không thể xóa khách hàng',
      }),
  });
```

---

## 6. Bảng Biến Màu Ngữ Nghĩa Chuẩn Light & Dark Mode
Luôn dùng các biến sau trong file `.scss` (nếu thực sự cần viết thêm CSS riêng):
- Nền trang / card / ô phụ: `var(--royal-bg-page)`, `var(--royal-bg-card)`, `var(--royal-bg-subtle)`, `var(--royal-bg-hover)`
- Viền: `var(--royal-border)`
- Chữ tiêu đề / nội dung / ghi chú: `var(--royal-text-title)`, `var(--royal-text-body)`, `var(--royal-text-muted)`
- Màu nhấn thương hiệu: `var(--royal-primary)`
