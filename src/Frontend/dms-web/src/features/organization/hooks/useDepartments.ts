import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { departmentApi } from '../api/departmentApi';
import type {
  CreateDepartment,
  UpdateDepartment,
} from '../types/organization.types';

export const departmentKeys = {
  all: ['departments'] as const,
  byBranch: (branchId?: string) =>
    ['departments', { branchId: branchId ?? null }] as const,
};

export function useDepartments(branchId?: string) {
  return useQuery({
    queryKey: departmentKeys.byBranch(branchId),
    queryFn: () => departmentApi.getAll(branchId),
  });
}

export function useCreateDepartment() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (payload: CreateDepartment) => departmentApi.create(payload),
    onSuccess: async () => {
      await queryClient.invalidateQueries({ queryKey: departmentKeys.all });
    },
  });
}

export function useUpdateDepartment() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({
      id,
      payload,
    }: {
      id: string;
      payload: UpdateDepartment;
    }) => departmentApi.update(id, payload),
    onSuccess: async () => {
      await queryClient.invalidateQueries({ queryKey: departmentKeys.all });
    },
  });
}

export function useDeleteDepartment() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (id: string) => departmentApi.remove(id),
    onSuccess: async () => {
      await queryClient.invalidateQueries({ queryKey: departmentKeys.all });
    },
  });
}
