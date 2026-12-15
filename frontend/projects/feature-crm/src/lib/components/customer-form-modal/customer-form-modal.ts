import {
  ChangeDetectionStrategy,
  Component,
  effect,
  inject,
  input,
  model,
  output,
} from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import {
  RoyalModalComponent,
  RoyalSearchSelectComponent,
  RoyalSelectOption,
} from '@royal/admin-sdk';
import {
  CrmCustomerDto,
  CrmCustomerStage,
  CrmCustomerUpsertPayload,
} from '../../models';

// Create/Edit Customer Modal strictly conforming to Royal form-modal.html & Reactive Forms Policy
@Component({
  selector: 'crm-customer-form-modal',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    RoyalModalComponent,
    RoyalSearchSelectComponent,
  ],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <app-royal-modal
      [(visible)]="visible"
      [header]="customer() ? 'Cập nhật hồ sơ khách hàng' : 'Thêm mới khách hàng CRM'"
      headerIcon="fas fa-user-tie"
      width="700px"
      [maximizable]="true"
      (onHide)="closed.emit()"
    >
      <form [formGroup]="form" id="crmCustomerUpsertForm" (ngSubmit)="submitForm()">
        <div class="row g-3">
          <div class="col-md-4">
            <label class="form-label">Mã khách hàng <span class="text-danger">*</span></label>
            <input
              type="text"
              class="form-control"
              formControlName="code"
              placeholder="VD: CUS-001"
            />
            @if (form.controls.code.touched && form.controls.code.invalid) {
              <small class="text-danger">Vui lòng nhập mã khách hàng (tối đa 32 ký tự).</small>
            }
          </div>

          <div class="col-md-8">
            <label class="form-label">Tên khách hàng <span class="text-danger">*</span></label>
            <input
              type="text"
              class="form-control"
              formControlName="fullName"
              placeholder="Nhập họ tên người liên hệ..."
            />
            @if (form.controls.fullName.touched && form.controls.fullName.invalid) {
              <small class="text-danger">Vui lòng nhập tên khách hàng.</small>
            }
          </div>

          <div class="col-md-6">
            <label class="form-label">Tổ chức / Doanh nghiệp</label>
            <input
              type="text"
              class="form-control"
              formControlName="organization"
              placeholder="Tên công ty / đối tác..."
            />
          </div>

          <div class="col-md-6">
            <label class="form-label">Giai đoạn chăm sóc</label>
            <app-royal-search-select
              formControlName="stage"
              [options]="stageOptions"
              [searchable]="false"
              placeholder="-- Chọn giai đoạn --"
            ></app-royal-search-select>
          </div>

          <div class="col-md-6">
            <label class="form-label">Số điện thoại</label>
            <input
              type="text"
              class="form-control"
              formControlName="phone"
              placeholder="09xxxxxxxx"
            />
          </div>

          <div class="col-md-6">
            <label class="form-label">Email liên hệ</label>
            <input
              type="email"
              class="form-control"
              formControlName="email"
              placeholder="contact@company.vn"
            />
            @if (form.controls.email.touched && form.controls.email.invalid) {
              <small class="text-danger">Địa chỉ email chưa hợp lệ.</small>
            }
          </div>

          <div class="col-md-8">
            <label class="form-label">Nhân sự phụ trách</label>
            <app-royal-search-select
              formControlName="ownerUserId"
              [options]="ownerOptions()"
              [searchable]="true"
              [clearable]="true"
              placeholder="-- Chọn nhân viên phụ trách --"
              searchPlaceholder="Gõ tên hoặc tài khoản nhân viên..."
            ></app-royal-search-select>
          </div>

          <div class="col-md-4">
            <label class="form-label">Trạng thái</label>
            <app-royal-search-select
              formControlName="isActive"
              [options]="statusOptions"
              [searchable]="false"
            ></app-royal-search-select>
          </div>

          <div class="col-12">
            <label class="form-label">Ghi chú chăm sóc</label>
            <textarea
              rows="3"
              class="form-control"
              formControlName="notes"
              placeholder="Ghi chú nhu cầu, lịch sử trao đổi..."
            ></textarea>
          </div>
        </div>
      </form>

      <div royalModalFooter class="d-flex justify-content-end gap-2">
        <button type="button" class="btn btn-royal-surface" (click)="visible.set(false)">
          Hủy bỏ
        </button>
        <button
          type="submit"
          form="crmCustomerUpsertForm"
          class="btn btn-crimson"
          [disabled]="saving()"
        >
          <i class="fas fa-save me-1"></i>
          <span>{{ saving() ? 'Đang lưu...' : 'Lưu thông tin' }}</span>
        </button>
      </div>
    </app-royal-modal>
  `,
})
export class CrmCustomerFormModalComponent {
  private readonly fb = inject(FormBuilder);

  readonly visible = model<boolean>(false);
  readonly customer = input<CrmCustomerDto | null>(null);
  readonly ownerOptions = input<RoyalSelectOption<number>[]>([]);
  readonly saving = input<boolean>(false);

  readonly submitted = output<CrmCustomerUpsertPayload>();
  readonly closed = output<void>();

  readonly stageOptions: RoyalSelectOption<CrmCustomerStage>[] = [
    { value: 'LEAD', label: 'Tiềm năng mới (Lead)' },
    { value: 'QUALIFIED', label: 'Đã xác thực nhu cầu' },
    { value: 'PROPOSAL', label: 'Đang gửi báo giá' },
    { value: 'WON', label: 'Đã chốt hợp đồng' },
    { value: 'INACTIVE', label: 'Tạm ngưng' },
  ];

  readonly statusOptions: RoyalSelectOption<boolean>[] = [
    { value: true, label: 'Đang hoạt động' },
    { value: false, label: 'Tạm khóa' },
  ];

  readonly form = this.fb.nonNullable.group({
    code: ['', [Validators.required, Validators.maxLength(32)]],
    fullName: ['', [Validators.required, Validators.maxLength(200)]],
    organization: [''],
    phone: [''],
    email: ['', [Validators.email, Validators.maxLength(150)]],
    stage: ['LEAD' as CrmCustomerStage, [Validators.required]],
    ownerUserId: [null as number | null],
    notes: [''],
    isActive: [true],
  });

  constructor() {
    // Sync input customer & saving disabled state purely through TypeScript (Angular Reactive Forms Policy)
    effect(() => {
      const item = this.customer();
      const isOpen = this.visible();
      if (!isOpen) return;

      if (item) {
        this.form.reset({
          code: item.code,
          fullName: item.fullName,
          organization: item.organization ?? '',
          phone: item.phone ?? '',
          email: item.email ?? '',
          stage: item.stage,
          ownerUserId: item.ownerUserId ?? null,
          notes: item.notes ?? '',
          isActive: item.isActive,
        });
        this.form.controls.code.disable({ emitEvent: false });
      } else {
        this.form.reset({
          code: '',
          fullName: '',
          organization: '',
          phone: '',
          email: '',
          stage: 'LEAD',
          ownerUserId: null,
          notes: '',
          isActive: true,
        });
        this.form.controls.code.enable({ emitEvent: false });
      }
    });

    effect(() => {
      if (this.saving()) {
        this.form.disable({ emitEvent: false });
      } else {
        this.form.enable({ emitEvent: false });
        if (this.customer()) {
          this.form.controls.code.disable({ emitEvent: false });
        }
      }
    });
  }

  submitForm(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const raw = this.form.getRawValue();
    this.submitted.emit({
      code: raw.code.trim(),
      fullName: raw.fullName.trim(),
      organization: raw.organization?.trim() || null,
      phone: raw.phone?.trim() || null,
      email: raw.email?.trim() || null,
      stage: raw.stage,
      ownerUserId: raw.ownerUserId,
      notes: raw.notes?.trim() || null,
      isActive: raw.isActive,
    });
  }
}
