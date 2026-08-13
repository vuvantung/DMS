import {
  apiDelete,
  apiGet,
  apiPost,
  apiPut,
  buildQuery,
} from '../../../services/apiClient';
import type {
  CreateDepartment,
  Department,
  UpdateDepartment,
} from '../types/organization.types';

export const departmentApi = {
  getAll: (branchId?: string) =>
    apiGet<Department[]>(
      `/api/departments${buildQuery({ branchId })}`,
    ),
  getById: (id: string) => apiGet<Department>(`/api/departments/${id}`),
  create: (payload: CreateDepartment) =>
    apiPost<Department>('/api/departments', payload),
  update: (id: string, payload: UpdateDepartment) =>
    apiPut<Department>(`/api/departments/${id}`, payload),
  remove: (id: string) => apiDelete(`/api/departments/${id}`),
};
