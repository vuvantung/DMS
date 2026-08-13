import {
  apiDelete,
  apiGet,
  apiPost,
  apiPut,
  buildQuery,
} from '../../../services/apiClient';
import type { CreateRole, Role, UpdateRole } from '../types/role.types';

export const roleApi = {
  getAll: (companyId?: string) =>
    apiGet<Role[]>(`/api/roles${buildQuery({ companyId })}`),
  getById: (id: string) => apiGet<Role>(`/api/roles/${id}`),
  create: (payload: CreateRole) => apiPost<Role>('/api/roles', payload),
  update: (id: string, payload: UpdateRole) =>
    apiPut<Role>(`/api/roles/${id}`, payload),
  remove: (id: string) => apiDelete(`/api/roles/${id}`),
};
