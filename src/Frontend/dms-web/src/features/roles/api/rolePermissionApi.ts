import {
  apiDelete,
  apiGet,
  apiPost,
  apiPut,
} from '../../../services/apiClient';
import type {
  AssignRolePermission,
  RolePermission,
  UpdateRolePermission,
} from '../types/role.types';

export const rolePermissionApi = {
  getByRole: (roleId: string) =>
    apiGet<RolePermission[]>(`/api/roles/${roleId}/permissions`),
  assign: (roleId: string, payload: AssignRolePermission) =>
    apiPost<RolePermission>(`/api/roles/${roleId}/permissions`, payload),
  update: (
    roleId: string,
    rolePermissionId: string,
    payload: UpdateRolePermission,
  ) =>
    apiPut<RolePermission>(
      `/api/roles/${roleId}/permissions/${rolePermissionId}`,
      payload,
    ),
  remove: (roleId: string, rolePermissionId: string) =>
    apiDelete(`/api/roles/${roleId}/permissions/${rolePermissionId}`),
};
