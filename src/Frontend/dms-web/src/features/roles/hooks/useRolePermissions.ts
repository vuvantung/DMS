import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { rolePermissionApi } from '../api/rolePermissionApi';
import type {
  AssignRolePermission,
  UpdateRolePermission,
} from '../types/role.types';

export const rolePermissionKeys = {
  all: ['rolePermissions'] as const,
  byRole: (roleId: string) => ['rolePermissions', { roleId }] as const,
};

export function useRolePermissions(roleId: string | undefined) {
  return useQuery({
    queryKey: rolePermissionKeys.byRole(roleId ?? ''),
    queryFn: () => rolePermissionApi.getByRole(roleId!),
    enabled: Boolean(roleId),
  });
}

export function useAssignRolePermission(roleId: string) {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (payload: AssignRolePermission) =>
      rolePermissionApi.assign(roleId, payload),
    onSuccess: async () => {
      await queryClient.invalidateQueries({
        queryKey: rolePermissionKeys.byRole(roleId),
      });
    },
  });
}

export function useUpdateRolePermission(roleId: string) {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({
      rolePermissionId,
      payload,
    }: {
      rolePermissionId: string;
      payload: UpdateRolePermission;
    }) => rolePermissionApi.update(roleId, rolePermissionId, payload),
    onSuccess: async () => {
      await queryClient.invalidateQueries({
        queryKey: rolePermissionKeys.byRole(roleId),
      });
    },
  });
}

export function useRemoveRolePermission(roleId: string) {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (rolePermissionId: string) =>
      rolePermissionApi.remove(roleId, rolePermissionId),
    onSuccess: async () => {
      await queryClient.invalidateQueries({
        queryKey: rolePermissionKeys.byRole(roleId),
      });
    },
  });
}
