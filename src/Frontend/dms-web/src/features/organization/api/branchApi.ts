import {
  apiDelete,
  apiGet,
  apiPost,
  apiPut,
  buildQuery,
} from '../../../services/apiClient';
import type {
  Branch,
  CreateBranch,
  UpdateBranch,
} from '../types/organization.types';

export const branchApi = {
  getAll: (companyId?: string) =>
    apiGet<Branch[]>(
      `/api/branches${buildQuery({ companyId })}`,
    ),
  getById: (id: string) => apiGet<Branch>(`/api/branches/${id}`),
  create: (payload: CreateBranch) =>
    apiPost<Branch>('/api/branches', payload),
  update: (id: string, payload: UpdateBranch) =>
    apiPut<Branch>(`/api/branches/${id}`, payload),
  remove: (id: string) => apiDelete(`/api/branches/${id}`),
};
