import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { functionGroupApi } from '../api/functionGroupApi';
import type {
  CreateFunctionGroup,
  UpdateFunctionGroup,
} from '../types/navigation.types';

export const functionGroupKeys = {
  all: ['functionGroups'] as const,
  detail: (id: string) => ['functionGroups', id] as const,
};

export function useFunctionGroups() {
  return useQuery({
    queryKey: functionGroupKeys.all,
    queryFn: () => functionGroupApi.getAll(),
  });
}

export function useCreateFunctionGroup() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (payload: CreateFunctionGroup) =>
      functionGroupApi.create(payload),
    onSuccess: async () => {
      await queryClient.invalidateQueries({ queryKey: functionGroupKeys.all });
    },
  });
}

export function useUpdateFunctionGroup() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({
      id,
      payload,
    }: {
      id: string;
      payload: UpdateFunctionGroup;
    }) => functionGroupApi.update(id, payload),
    onSuccess: async () => {
      await queryClient.invalidateQueries({ queryKey: functionGroupKeys.all });
    },
  });
}

export function useDeleteFunctionGroup() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (id: string) => functionGroupApi.remove(id),
    onSuccess: async () => {
      await queryClient.invalidateQueries({ queryKey: functionGroupKeys.all });
    },
  });
}
