import { apiDelete, apiGet, apiPost } from '../../../services/apiClient';
import type {
  AssignMenuPermission,
  MenuPermission,
} from '../types/navigation.types';

export const menuPermissionApi = {
  getByMenu: (menuId: string) =>
    apiGet<MenuPermission[]>(`/api/menus/${menuId}/permissions`),
  assign: (menuId: string, payload: AssignMenuPermission) =>
    apiPost<MenuPermission>(`/api/menus/${menuId}/permissions`, payload),
  remove: (menuId: string, menuPermissionId: string) =>
    apiDelete(`/api/menus/${menuId}/permissions/${menuPermissionId}`),
};
