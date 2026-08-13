import { apiDelete, apiGet, apiPost } from '../../../services/apiClient';

export type UserRole = {
  id: string;
  userId: string;
  roleId: string;
  roleCode: string;
  roleName: string;
  companyId: string;
  createdAt: string;
  updatedAt?: string | null;
};

export type AssignUserRole = {
  roleId: string;
};

export const userRoleApi = {
  getByUser: (userId: string) =>
    apiGet<UserRole[]>(`/api/users/${userId}/roles`),
  assign: (userId: string, payload: AssignUserRole) =>
    apiPost<UserRole>(`/api/users/${userId}/roles`, payload),
  remove: (userId: string, userRoleId: string) =>
    apiDelete(`/api/users/${userId}/roles/${userRoleId}`),
};
