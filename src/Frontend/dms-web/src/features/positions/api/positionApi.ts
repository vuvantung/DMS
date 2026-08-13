import {
  apiDelete,
  apiGet,
  apiPost,
  apiPut,
  buildQuery,
} from '../../../services/apiClient';
import type {
  CreatePosition,
  Position,
  PositionListParams,
  UpdatePosition,
} from '../types/position.types';

function toQuery(params?: PositionListParams) {
  if (!params) {
    return {};
  }

  return {
    companyId: params.companyId,
    branchId: params.branchId,
    departmentId: params.departmentId,
    forAssignment: params.forAssignment ? 'true' : undefined,
  };
}

export const positionApi = {
  getAll: (params?: PositionListParams) =>
    apiGet<Position[]>(`/api/positions${buildQuery(toQuery(params))}`),
  getById: (id: string) => apiGet<Position>(`/api/positions/${id}`),
  create: (payload: CreatePosition) =>
    apiPost<Position>('/api/positions', payload),
  update: (id: string, payload: UpdatePosition) =>
    apiPut<Position>(`/api/positions/${id}`, payload),
  remove: (id: string) => apiDelete(`/api/positions/${id}`),
};
