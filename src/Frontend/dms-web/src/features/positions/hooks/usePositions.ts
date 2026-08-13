import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { positionApi } from '../api/positionApi';
import type {
  CreatePosition,
  PositionListParams,
  UpdatePosition,
} from '../types/position.types';

export const positionKeys = {
  all: ['positions'] as const,
  list: (params?: PositionListParams) =>
    ['positions', params ?? {}] as const,
};

export function usePositions(params?: PositionListParams, enabled = true) {
  return useQuery({
    queryKey: positionKeys.list(params),
    queryFn: () => positionApi.getAll(params),
    enabled,
  });
}

export function useCreatePosition() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (payload: CreatePosition) => positionApi.create(payload),
    onSuccess: async () => {
      await queryClient.invalidateQueries({ queryKey: positionKeys.all });
    },
  });
}

export function useUpdatePosition() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({ id, payload }: { id: string; payload: UpdatePosition }) =>
      positionApi.update(id, payload),
    onSuccess: async () => {
      await queryClient.invalidateQueries({ queryKey: positionKeys.all });
    },
  });
}

export function useDeletePosition() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (id: string) => positionApi.remove(id),
    onSuccess: async () => {
      await queryClient.invalidateQueries({ queryKey: positionKeys.all });
    },
  });
}
