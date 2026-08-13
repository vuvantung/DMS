import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { userRoleApi, type AssignUserRole } from '../api/userRoleApi';

export const userRoleKeys = {
  all: ['userRoles'] as const,
  byUser: (userId: string) => ['userRoles', { userId }] as const,
};

export function useUserRoles(userId: string | undefined) {
  return useQuery({
    queryKey: userRoleKeys.byUser(userId ?? ''),
    queryFn: () => userRoleApi.getByUser(userId!),
    enabled: Boolean(userId),
  });
}

export function useAssignUserRole(userId: string) {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (payload: AssignUserRole) =>
      userRoleApi.assign(userId, payload),
    onSuccess: async () => {
      await queryClient.invalidateQueries({
        queryKey: userRoleKeys.byUser(userId),
      });
    },
  });
}

export function useRemoveUserRole(userId: string) {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (userRoleId: string) =>
      userRoleApi.remove(userId, userRoleId),
    onSuccess: async () => {
      await queryClient.invalidateQueries({
        queryKey: userRoleKeys.byUser(userId),
      });
    },
  });
}
