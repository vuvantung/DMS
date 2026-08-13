import {
  apiDelete,
  apiGet,
  apiPost,
  apiPut,
} from '../../../services/apiClient';
import type {
  CreateFunctionGroup,
  FunctionGroup,
  UpdateFunctionGroup,
} from '../types/navigation.types';

export const functionGroupApi = {
  getAll: () => apiGet<FunctionGroup[]>('/api/function-groups'),
  getById: (id: string) =>
    apiGet<FunctionGroup>(`/api/function-groups/${id}`),
  create: (payload: CreateFunctionGroup) =>
    apiPost<FunctionGroup>('/api/function-groups', payload),
  update: (id: string, payload: UpdateFunctionGroup) =>
    apiPut<FunctionGroup>(`/api/function-groups/${id}`, payload),
  remove: (id: string) => apiDelete(`/api/function-groups/${id}`),
};
