import { apiGet, buildQuery } from '../../../services/apiClient';
import type { Permission } from '../types/permission.types';

export const permissionApi = {
  getAll: (module?: string) =>
    apiGet<Permission[]>(`/api/permissions${buildQuery({ module })}`),
  getById: (id: string) => apiGet<Permission>(`/api/permissions/${id}`),
};
