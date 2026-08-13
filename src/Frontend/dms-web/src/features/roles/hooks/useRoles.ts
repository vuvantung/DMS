import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { roleApi } from '../api/roleApi';
import type { CreateRole, UpdateRole } from '../types/role.types';

export const roleKeys = {
  all: ['roles'] as const,
  byCompany: (companyId?: string) =>
    ['roles', { companyId: companyId ?? null }] as const,
  detail: (id: string) => ['roles', id] as const,
};

export function useRoles(companyId?: string) {
  return useQuery({
    queryKey: roleKeys.byCompany(companyId),
    queryFn: () => roleApi.getAll(companyId),
  });
}

export function useCreateRole() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (payload: CreateRole) => roleApi.create(payload),
    onSuccess: async () => {
      await queryClient.invalidateQueries({ queryKey: roleKeys.all });
    },
  });
}

export function useUpdateRole() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({ id, payload }: { id: string; payload: UpdateRole }) =>
      roleApi.update(id, payload),
    onSuccess: async () => {
      await queryClient.invalidateQueries({ queryKey: roleKeys.all });
    },
  });
}

export function useDeleteRole() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (id: string) => roleApi.remove(id),
    onSuccess: async () => {
      await queryClient.invalidateQueries({ queryKey: roleKeys.all });
    },
  });
}
