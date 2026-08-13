import {
  apiDelete,
  apiGet,
  apiPost,
  apiPut,
  buildQuery,
} from '../../../services/apiClient';
import type { CreateMenu, Menu, UpdateMenu } from '../types/navigation.types';

export const menuApi = {
  getAll: (functionGroupId?: string) =>
    apiGet<Menu[]>(`/api/menus${buildQuery({ functionGroupId })}`),
  getById: (id: string) => apiGet<Menu>(`/api/menus/${id}`),
  create: (payload: CreateMenu) => apiPost<Menu>('/api/menus', payload),
  update: (id: string, payload: UpdateMenu) =>
    apiPut<Menu>(`/api/menus/${id}`, payload),
  remove: (id: string) => apiDelete(`/api/menus/${id}`),
};
