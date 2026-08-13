import { apiDelete, apiGet, apiPost, apiPut } from '../../../services/apiClient';
import type {
  Company,
  CreateCompany,
  UpdateCompany,
} from '../types/organization.types';

export const companyApi = {
  getAll: () => apiGet<Company[]>('/api/companies'),
  getById: (id: string) => apiGet<Company>(`/api/companies/${id}`),
  create: (payload: CreateCompany) =>
    apiPost<Company>('/api/companies', payload),
  update: (id: string, payload: UpdateCompany) =>
    apiPut<Company>(`/api/companies/${id}`, payload),
  remove: (id: string) => apiDelete(`/api/companies/${id}`),
};
