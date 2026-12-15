import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, catchError, throwError } from 'rxjs';
import { ROYAL_API_BASE_URL } from '@royal/admin-sdk';
import {
  CrmApiResponse,
  CrmCustomerDto,
  CrmCustomerFilter,
  CrmCustomerUpsertPayload,
  CrmPagedResult,
  CrmUserLookupDto,
} from '../models';

// Pure data-access service for /api/crm/customers (never invokes UI Toast directly)
@Injectable({ providedIn: 'root' })
export class CrmCustomerService {
  private readonly http = inject(HttpClient);
  private readonly apiBase = inject(ROYAL_API_BASE_URL);

  private get baseUrl(): string {
    return `${this.apiBase.replace(/\/+$/, '')}/crm/customers`;
  }

  // Fetch paginated customer list filtered by active company tenant
  getPaged(filter: CrmCustomerFilter): Observable<CrmApiResponse<CrmPagedResult<CrmCustomerDto>>> {
    let params = new HttpParams()
      .set('pageNumber', String(filter.pageNumber))
      .set('pageSize', String(filter.pageSize));

    if (filter.keyword?.trim()) {
      params = params.set('keyword', filter.keyword.trim());
    }
    if (filter.stage) {
      params = params.set('stage', filter.stage);
    }
    if (filter.isActive !== null && filter.isActive !== undefined) {
      params = params.set('isActive', String(filter.isActive));
    }

    return this.http
      .get<CrmApiResponse<CrmPagedResult<CrmCustomerDto>>>(this.baseUrl, { params })
      .pipe(catchError((err) => throwError(() => err)));
  }

  // Fetch active directory users for the Owner searchable dropdown
  getOwnerLookups(): Observable<CrmApiResponse<CrmUserLookupDto[]>> {
    return this.http
      .get<CrmApiResponse<CrmUserLookupDto[]>>(`${this.baseUrl}/owners`)
      .pipe(catchError((err) => throwError(() => err)));
  }

  // Create a new customer record
  create(payload: CrmCustomerUpsertPayload): Observable<CrmApiResponse<CrmCustomerDto>> {
    return this.http
      .post<CrmApiResponse<CrmCustomerDto>>(this.baseUrl, payload)
      .pipe(catchError((err) => throwError(() => err)));
  }

  // Update an existing customer record
  update(id: number, payload: CrmCustomerUpsertPayload): Observable<CrmApiResponse<CrmCustomerDto>> {
    return this.http
      .put<CrmApiResponse<CrmCustomerDto>>(`${this.baseUrl}/${id}`, payload)
      .pipe(catchError((err) => throwError(() => err)));
  }

  // Soft-delete a customer record
  delete(id: number): Observable<CrmApiResponse<boolean>> {
    return this.http
      .delete<CrmApiResponse<boolean>>(`${this.baseUrl}/${id}`)
      .pipe(catchError((err) => throwError(() => err)));
  }
}
