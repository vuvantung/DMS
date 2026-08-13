import {
  apiDelete,
  apiGet,
  apiPost,
  apiPut,
  buildQuery,
} from '../../../services/apiClient';
import type {
  CreateUser,
  SetPasswordRequest,
  UpdateUser,
  User,
} from '../types/user.types';

export const userApi = {
  getAll: (companyId?: string) =>
    apiGet<User[]>(`/api/users${buildQuery({ companyId })}`),
  getById: (id: string) => apiGet<User>(`/api/users/${id}`),
  create: (payload: CreateUser) => apiPost<User>('/api/users', payload),
  update: (id: string, payload: UpdateUser) =>
    apiPut<User>(`/api/users/${id}`, payload),
  remove: (id: string) => apiDelete(`/api/users/${id}`),
  setPassword: (id: string, payload: SetPasswordRequest) =>
    apiPut<void>(`/api/users/${id}/password`, payload),
};
