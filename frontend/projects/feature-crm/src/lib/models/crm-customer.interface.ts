export type CrmCustomerStage = 'LEAD' | 'QUALIFIED' | 'PROPOSAL' | 'WON' | 'INACTIVE';

export interface CrmApiResponse<T> {
  success: boolean;
  message?: string | null;
  data: T;
  errors: string[];
}

export interface CrmPagedResult<T> {
  items: T[];
  totalCount: number;
  pageNumber: number;
  pageSize: number;
  totalPages: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
}

export interface CrmCustomerDto {
  id: number;
  companyId: number;
  code: string;
  fullName: string;
  organization?: string | null;
  phone?: string | null;
  email?: string | null;
  stage: CrmCustomerStage;
  ownerUserId?: number | null;
  ownerFullName?: string | null;
  notes?: string | null;
  isActive: boolean;
  createdAt: string;
}

export interface CrmCustomerFilter {
  keyword?: string;
  stage?: string | null;
  isActive?: boolean | null;
  pageNumber: number;
  pageSize: number;
}

export interface CrmCustomerUpsertPayload {
  code: string;
  fullName: string;
  organization?: string | null;
  phone?: string | null;
  email?: string | null;
  stage: CrmCustomerStage;
  ownerUserId?: number | null;
  notes?: string | null;
  isActive: boolean;
}

export interface CrmUserLookupDto {
  id: number;
  label: string;
  workEmail?: string | null;
}

export const CRM_MENU_CODES = {
  CUSTOMERS: 'CRM_CUSTOMER',
} as const;
