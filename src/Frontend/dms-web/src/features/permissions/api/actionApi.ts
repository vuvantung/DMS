import { apiGet } from '../../../services/apiClient';
import type { Action } from '../types/permission.types';

export const actionApi = {
  getAll: () => apiGet<Action[]>('/api/actions'),
  getById: (id: string) => apiGet<Action>(`/api/actions/${id}`),
};
