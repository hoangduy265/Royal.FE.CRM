import { ChangeDetectionStrategy, Component, PLATFORM_ID, inject } from '@angular/core';
import { isPlatformBrowser } from '@angular/common';
import { bootstrapApplication } from '@angular/platform-browser';
import { provideAnimations } from '@angular/platform-browser/animations';
import { HttpInterceptorFn, provideHttpClient, withInterceptors } from '@angular/common/http';
import { Routes, provideRouter } from '@angular/router';
import {
  ROYAL_API_BASE_URL,
  RoyalSandboxLayoutComponent,
  RoyalSandboxNavItem,
} from '@royal/admin-sdk';
import { CRM_ROUTES } from '@royal/feature-crm';

const sandboxCompanyInterceptor: HttpInterceptorFn = (req, next) => {
  const isBrowser = isPlatformBrowser(inject(PLATFORM_ID));
  const companyId =
    (isBrowser ? globalThis.localStorage?.getItem('royal_sandbox_company_id') : null) || '1';
  return next(
    req.clone({
      setHeaders: {
        'X-Company-Id': companyId,
      },
    }),
  );
};

@Component({
  selector: 'crm-sandbox-root',
  standalone: true,
  imports: [RoyalSandboxLayoutComponent],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <royal-sandbox-layout appTitle="ROYAL CRM SANDBOX" [navItems]="navItems"></royal-sandbox-layout>
  `,
})
export class CrmSandboxRootComponent {
  readonly navItems: RoyalSandboxNavItem[] = [
    {
      label: 'Khách hàng CRM',
      route: '/crm/customers',
      icon: 'fas fa-address-book',
      menuCode: 'CRM_CUSTOMER',
    },
  ];
}

const SANDBOX_ROUTES: Routes = [
  { path: '', redirectTo: 'crm', pathMatch: 'full' },
  { path: 'crm', children: CRM_ROUTES },
];

bootstrapApplication(CrmSandboxRootComponent, {
  providers: [
    provideAnimations(),
    provideRouter(SANDBOX_ROUTES),
    provideHttpClient(withInterceptors([sandboxCompanyInterceptor])),
    { provide: ROYAL_API_BASE_URL, useValue: 'http://localhost:5310/api' },
  ],
}).catch((err) => globalThis.console?.error(err));
