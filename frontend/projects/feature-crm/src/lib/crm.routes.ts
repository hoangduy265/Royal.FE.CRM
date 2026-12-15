import { Routes } from '@angular/router';
import { royalPermissionGuard } from '@royal/admin-sdk';
import { CRM_MENU_CODES } from './models';

export const CRM_ROUTES: Routes = [
  {
    path: '',
    redirectTo: 'customers',
    pathMatch: 'full',
  },
  {
    path: 'customers',
    canActivate: [royalPermissionGuard],
    data: {
      menuCode: CRM_MENU_CODES.CUSTOMERS,
      menuTitle: 'Quản lý Khách hàng CRM',
    },
    loadComponent: () =>
      import('./pages/customer-management/customer-management').then(
        (m) => m.CrmCustomerManagementPage,
      ),
  },
];
