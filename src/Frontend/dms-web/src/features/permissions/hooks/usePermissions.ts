import { useQuery } from '@tanstack/react-query';
import { permissionApi } from '../api/permissionApi';

export const permissionKeys = {
  all: ['permissions'] as const,
  byModule: (module?: string) =>
    ['permissions', { module: module ?? null }] as const,
  detail: (id: string) => ['permissions', id] as const,
};

export function usePermissions(module?: string) {
  return useQuery({
    queryKey: permissionKeys.byModule(module),
    queryFn: () => permissionApi.getAll(module),
  });
}
