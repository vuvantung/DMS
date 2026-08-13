import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { menuApi } from '../api/menuApi';
import type { CreateMenu, UpdateMenu } from '../types/navigation.types';

export const menuKeys = {
  all: ['menus'] as const,
  byFunctionGroup: (functionGroupId?: string) =>
    ['menus', { functionGroupId: functionGroupId ?? null }] as const,
  detail: (id: string) => ['menus', id] as const,
};

export function useMenus(functionGroupId?: string) {
  return useQuery({
    queryKey: menuKeys.byFunctionGroup(functionGroupId),
    queryFn: () => menuApi.getAll(functionGroupId),
  });
}

export function useCreateMenu() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (payload: CreateMenu) => menuApi.create(payload),
    onSuccess: async () => {
      await queryClient.invalidateQueries({ queryKey: menuKeys.all });
    },
  });
}

export function useUpdateMenu() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({ id, payload }: { id: string; payload: UpdateMenu }) =>
      menuApi.update(id, payload),
    onSuccess: async () => {
      await queryClient.invalidateQueries({ queryKey: menuKeys.all });
    },
  });
}

export function useDeleteMenu() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (id: string) => menuApi.remove(id),
    onSuccess: async () => {
      await queryClient.invalidateQueries({ queryKey: menuKeys.all });
    },
  });
}
