import {
  AfterViewInit,
  ChangeDetectionStrategy,
  Component,
  OnInit,
  TemplateRef,
  ViewChild,
  inject,
  signal,
} from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import { of, switchMap } from 'rxjs';
import {
  PaginationComponent,
  PaginationConfig,
  RoyalConfirmationService,
  RoyalErrorHandlerService,
  RoyalPageHeaderComponent,
  RoyalPermissionDirective,
  RoyalSearchSelectComponent,
  RoyalSelectOption,
  RoyalToastService,
  TableColumn,
  TableDataComponent,
} from '@royal/admin-sdk';
import {
  CRM_MENU_CODES,
  CrmCustomerDto,
  CrmCustomerStage,
  CrmCustomerUpsertPayload,
} from '../../models';
import { CrmCustomerService } from '../../services';
import { CrmCustomerFormModalComponent } from '../../components/customer-form-modal/customer-form-modal';

// Reference CRM Customer Management Page adhering 100% to Royal Admin list-page.html & Dual-Theme Tokens
@Component({
  selector: 'crm-customer-management-page',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    RoyalPageHeaderComponent,
    RoyalSearchSelectComponent,
    TableDataComponent,
    PaginationComponent,
    RoyalPermissionDirective,
    CrmCustomerFormModalComponent,
  ],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <app-royal-page-header
      title="Quản lý Khách hàng CRM"
      subtitle="Danh sách khách hàng, đối tác và tiến trình chăm sóc theo công ty"
      icon="fas fa-address-book"
      [breadcrumbs]="[
        { label: 'CRM', route: '/crm/customers' },
        { label: 'Khách hàng' }
      ]"
    ></app-royal-page-header>

    <!-- Filter Card (list-page.html standard) -->
    <div class="card card-royal card-outline-crimson mb-3">
      <div class="card-header d-flex justify-content-between align-items-center">
        <h3 class="card-title mb-0" style="font-size: 0.98rem; font-weight: 600;">
          <i class="fas fa-search me-1" style="color: var(--royal-primary, #c41e3a);"></i>
          Bộ lọc khách hàng
        </h3>
      </div>
      <div class="card-body">
        <form [formGroup]="filterForm" (ngSubmit)="onSearch()">
          <div class="row g-3 align-items-end">
            <div class="col-md-4">
              <label class="form-label">Từ khóa tìm kiếm</label>
              <input
                type="text"
                class="form-control"
                formControlName="keyword"
                placeholder="Nhập mã, tên khách hàng, SĐT, email..."
              />
            </div>

            <div class="col-md-3">
              <label class="form-label">Giai đoạn</label>
              <app-royal-search-select
                formControlName="stage"
                [options]="stageFilterOptions"
                [searchable]="false"
                placeholder="Tất cả giai đoạn"
              ></app-royal-search-select>
            </div>

            <div class="col-md-2">
              <label class="form-label">Trạng thái</label>
              <app-royal-search-select
                formControlName="isActive"
                [options]="statusFilterOptions"
                [searchable]="false"
                placeholder="Tất cả"
              ></app-royal-search-select>
            </div>

            <div class="col-md-3 d-flex gap-2 justify-content-md-end flex-wrap">
              <button type="submit" class="btn btn-crimson">
                <i class="fas fa-search me-1"></i> Tìm
              </button>
              <button type="button" class="btn btn-royal-surface" (click)="onResetFilter()">
                <i class="fas fa-undo me-1"></i> Đặt lại
              </button>
              <button
                *royalPermission="menuCode; bit: 'Create'"
                type="button"
                class="btn btn-crimson"
                (click)="openCreateModal()"
              >
                <i class="fas fa-plus me-1"></i> Thêm mới
              </button>
            </div>
          </div>
        </form>
      </div>
    </div>

    <!-- Smart Table Card -->
    <div class="card card-royal">
      <div class="card-body p-0">
        <app-table-data
          tableKey="crm-customers"
          [columns]="columns()"
          [data]="customers()"
          [loading]="loading()"
          emptyMessage="Chưa có dữ liệu khách hàng nào phù hợp."
        ></app-table-data>

        <app-pagination
          [config]="pagination()"
          (pageChange)="onPageChange($event)"
        ></app-pagination>
      </div>
    </div>

    <!-- Custom Cell Templates -->
    <ng-template #stageTpl let-row>
      <span class="badge badge-status">{{ formatStageLabel(row.stage) }}</span>
    </ng-template>

    <ng-template #statusTpl let-row>
      <span class="badge" [class.bg-success]="row.isActive" [class.bg-secondary]="!row.isActive">
        {{ row.isActive ? 'Hoạt động' : 'Tạm khóa' }}
      </span>
    </ng-template>

    <ng-template #actionsTpl let-row>
      <div class="d-flex justify-content-end gap-1">
        <button
          *royalPermission="menuCode; bit: 'Update'"
          type="button"
          class="btn btn-sm btn-royal-surface"
          title="Chỉnh sửa"
          (click)="openEditModal(row)"
        >
          <i class="fas fa-edit"></i>
        </button>
        <button
          *royalPermission="menuCode; bit: 'Delete'"
          type="button"
          class="btn btn-sm btn-danger"
          title="Xóa khách hàng"
          (click)="confirmDelete(row)"
        >
          <i class="fas fa-trash"></i>
        </button>
      </div>
    </ng-template>

    <!-- Upsert Modal -->
    <crm-customer-form-modal
      [(visible)]="modalVisible"
      [customer]="selectedCustomer()"
      [ownerOptions]="ownerOptions()"
      [saving]="saving()"
      (submitted)="onSaveCustomer($event)"
    ></crm-customer-form-modal>
  `,
})
export class CrmCustomerManagementPage implements OnInit, AfterViewInit {
  private readonly fb = inject(FormBuilder);
  private readonly customerService = inject(CrmCustomerService);
  private readonly toastService = inject(RoyalToastService);
  private readonly confirmService = inject(RoyalConfirmationService);
  private readonly errorHandler = inject(RoyalErrorHandlerService);

  readonly menuCode = CRM_MENU_CODES.CUSTOMERS;

  @ViewChild('stageTpl', { static: true }) stageTpl!: TemplateRef<{ $implicit: CrmCustomerDto; row: CrmCustomerDto; index: number }>;
  @ViewChild('statusTpl', { static: true }) statusTpl!: TemplateRef<{ $implicit: CrmCustomerDto; row: CrmCustomerDto; index: number }>;
  @ViewChild('actionsTpl', { static: true }) actionsTpl!: TemplateRef<{ $implicit: CrmCustomerDto; row: CrmCustomerDto; index: number }>;

  readonly customers = signal<CrmCustomerDto[]>([]);
  readonly columns = signal<TableColumn<CrmCustomerDto>[]>([]);
  readonly ownerOptions = signal<RoyalSelectOption<number>[]>([]);
  readonly loading = signal<boolean>(false);
  readonly saving = signal<boolean>(false);
  readonly modalVisible = signal<boolean>(false);
  readonly selectedCustomer = signal<CrmCustomerDto | null>(null);

  readonly pagination = signal<PaginationConfig>({
    currentPage: 1,
    pageSize: 20,
    totalCount: 0,
    totalPages: 0,
    hasNextPage: false,
    hasPreviousPage: false,
  });

  readonly filterForm = this.fb.group({
    keyword: [''],
    stage: [null as string | null],
    isActive: [null as boolean | null],
  });

  readonly stageFilterOptions: RoyalSelectOption<string | null>[] = [
    { value: null, label: 'Tất cả giai đoạn' },
    { value: 'LEAD', label: 'Tiềm năng mới (Lead)' },
    { value: 'QUALIFIED', label: 'Đã xác thực nhu cầu' },
    { value: 'PROPOSAL', label: 'Đang gửi báo giá' },
    { value: 'WON', label: 'Đã chốt hợp đồng' },
    { value: 'INACTIVE', label: 'Tạm ngưng' },
  ];

  readonly statusFilterOptions: RoyalSelectOption<boolean | null>[] = [
    { value: null, label: 'Tất cả' },
    { value: true, label: 'Hoạt động' },
    { value: false, label: 'Tạm khóa' },
  ];

  ngOnInit(): void {
    this.loadOwners();
    this.loadCustomers(1);
  }

  ngAfterViewInit(): void {
    this.columns.set([
      { key: 'code', label: 'Mã KH', width: '120px', sortable: true, locked: true },
      { key: 'fullName', label: 'Tên khách hàng', minWidth: '180px', sortable: true },
      { key: 'organization', label: 'Tổ chức / Công ty', minWidth: '180px', sortable: true },
      { key: 'phone', label: 'Điện thoại', width: '130px' },
      { key: 'email', label: 'Email', minWidth: '170px', hiddenByDefault: true },
      { key: 'stage', label: 'Giai đoạn', width: '165px', cellTemplate: this.stageTpl, sortable: true },
      { key: 'ownerFullName', label: 'Phụ trách', minWidth: '150px', sortable: true },
      { key: 'isActive', label: 'Trạng thái', width: '125px', align: 'center', cellTemplate: this.statusTpl },
      { key: 'actions', label: 'Thao tác', width: '110px', align: 'right', isActionColumn: true, cellTemplate: this.actionsTpl },
    ]);
  }

  loadCustomers(page: number): void {
    this.loading.set(true);
    const f = this.filterForm.getRawValue();
    this.customerService
      .getPaged({
        keyword: f.keyword ?? '',
        stage: f.stage,
        isActive: f.isActive,
        pageNumber: page,
        pageSize: this.pagination().pageSize,
      })
      .subscribe({
        next: (res) => {
          this.loading.set(false);
          if (!res.success) {
            this.toastService.error('Không thể tải dữ liệu', res.message ?? 'Lỗi truy vấn danh sách.');
            return;
          }
          this.customers.set(res.data.items);
          this.pagination.set({
            currentPage: res.data.pageNumber,
            pageSize: res.data.pageSize,
            totalCount: res.data.totalCount,
            totalPages: res.data.totalPages,
            hasNextPage: res.data.hasNextPage,
            hasPreviousPage: res.data.hasPreviousPage,
          });
        },
        error: (err) => {
          this.loading.set(false);
          this.errorHandler.handleHttpError(err, {
            action: 'Tải danh sách khách hàng CRM',
            defaultTitle: 'Lỗi tải danh sách khách hàng',
          });
        },
      });
  }

  loadOwners(): void {
    this.customerService.getOwnerLookups().subscribe({
      next: (res) => {
        if (res.success && res.data) {
          this.ownerOptions.set(
            res.data.map((u) => ({
              value: u.id,
              label: u.label,
              subLabel: u.workEmail ?? undefined,
            })),
          );
        }
      },
      error: (err) => {
        this.errorHandler.handleHttpError(err, {
          action: 'Tải danh mục nhân viên phụ trách',
          showToast: false,
        });
      },
    });
  }

  onSearch(): void {
    this.loadCustomers(1);
  }

  onResetFilter(): void {
    this.filterForm.reset({ keyword: '', stage: null, isActive: null });
    this.loadCustomers(1);
  }

  onPageChange(page: number): void {
    this.loadCustomers(page);
  }

  openCreateModal(): void {
    this.selectedCustomer.set(null);
    this.modalVisible.set(true);
  }

  openEditModal(row: CrmCustomerDto): void {
    this.selectedCustomer.set(row);
    this.modalVisible.set(true);
  }

  onSaveCustomer(payload: CrmCustomerUpsertPayload): void {
    this.saving.set(true);
    const editing = this.selectedCustomer();
    const req$ = editing
      ? this.customerService.update(editing.id, payload)
      : this.customerService.create(payload);

    req$.subscribe({
      next: (res) => {
        this.saving.set(false);
        if (!res.success) {
          this.toastService.warning('Chưa thể lưu hồ sơ', res.message ?? 'Dữ liệu chưa hợp lệ.');
          return;
        }
        this.modalVisible.set(false);
        this.toastService.success(
          'Thành công',
          editing ? 'Đã cập nhật hồ sơ khách hàng.' : 'Đã thêm khách hàng mới.',
        );
        this.loadCustomers(editing ? this.pagination().currentPage : 1);
      },
      error: (err) => {
        this.saving.set(false);
        this.errorHandler.handleHttpError(err, {
          action: 'Lưu khách hàng CRM',
          defaultTitle: 'Không thể lưu hồ sơ khách hàng',
        });
      },
    });
  }

  confirmDelete(row: CrmCustomerDto): void {
    this.confirmService
      .confirm({
        title: 'Xác nhận xóa khách hàng',
        message: `Bạn có chắc chắn muốn xóa hồ sơ "${row.fullName}" (${row.code})?`,
        confirmText: 'Xóa',
        cancelText: 'Hủy',
        confirmClass: 'btn-danger',
      })
      .pipe(
        switchMap((confirmed) => {
          if (!confirmed) return of(null);
          return this.customerService.delete(row.id);
        }),
      )
      .subscribe({
        next: (res) => {
          if (!res) return;
          if (!res.success) {
            this.toastService.error('Không thể xóa', res.message ?? 'Thao tác bị từ chối.');
            return;
          }
          this.toastService.success('Đã xóa', `Đã xóa khách hàng ${row.code}.`);
          this.loadCustomers(1);
        },
        error: (err) => {
          this.errorHandler.handleHttpError(err, {
            action: 'Xóa khách hàng CRM',
            defaultTitle: 'Không thể xóa khách hàng',
          });
        },
      });
  }

  formatStageLabel(stage: CrmCustomerStage | string): string {
    switch (stage) {
      case 'LEAD':
        return 'Tiềm năng mới';
      case 'QUALIFIED':
        return 'Đã xác thực';
      case 'PROPOSAL':
        return 'Đang báo giá';
      case 'WON':
        return 'Đã chốt HĐ';
      case 'INACTIVE':
        return 'Tạm ngưng';
      default:
        return stage;
    }
  }
}
