import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { menuPermissionApi } from '../api/menuPermissionApi';
import type { AssignMenuPermission } from '../types/navigation.types';
import { menuKeys } from './useMenus';

export const menuPermissionKeys = {
  all: ['menuPermissions'] as const,
  byMenu: (menuId: string) => ['menuPermissions', { menuId }] as const,
};

export function useMenuPermissions(menuId: string | undefined) {
  return useQuery({
    queryKey: menuPermissionKeys.byMenu(menuId ?? ''),
    queryFn: () => menuPermissionApi.getByMenu(menuId!),
    enabled: Boolean(menuId),
  });
}

export function useAssignMenuPermission(menuId: string) {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (payload: AssignMenuPermission) =>
      menuPermissionApi.assign(menuId, payload),
    onSuccess: async () => {
      await queryClient.invalidateQueries({
        queryKey: menuPermissionKeys.byMenu(menuId),
      });
      await queryClient.invalidateQueries({ queryKey: menuKeys.all });
    },
  });
}

export function useRemoveMenuPermission(menuId: string) {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (menuPermissionId: string) =>
      menuPermissionApi.remove(menuId, menuPermissionId),
    onSuccess: async () => {
      await queryClient.invalidateQueries({
        queryKey: menuPermissionKeys.byMenu(menuId),
      });
      await queryClient.invalidateQueries({ queryKey: menuKeys.all });
    },
  });
}
