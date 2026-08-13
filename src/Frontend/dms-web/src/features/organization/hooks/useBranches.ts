import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { branchApi } from '../api/branchApi';
import type { CreateBranch, UpdateBranch } from '../types/organization.types';

export const branchKeys = {
  all: ['branches'] as const,
  byCompany: (companyId?: string) =>
    ['branches', { companyId: companyId ?? null }] as const,
};

export function useBranches(companyId?: string) {
  return useQuery({
    queryKey: branchKeys.byCompany(companyId),
    queryFn: () => branchApi.getAll(companyId),
  });
}

export function useCreateBranch() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (payload: CreateBranch) => branchApi.create(payload),
    onSuccess: async () => {
      await queryClient.invalidateQueries({ queryKey: branchKeys.all });
    },
  });
}

export function useUpdateBranch() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({ id, payload }: { id: string; payload: UpdateBranch }) =>
      branchApi.update(id, payload),
    onSuccess: async () => {
      await queryClient.invalidateQueries({ queryKey: branchKeys.all });
    },
  });
}

export function useDeleteBranch() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (id: string) => branchApi.remove(id),
    onSuccess: async () => {
      await queryClient.invalidateQueries({ queryKey: branchKeys.all });
    },
  });
}
