import { useQuery } from '@tanstack/react-query';
import { actionApi } from '../api/actionApi';

export const actionKeys = {
  all: ['actions'] as const,
  detail: (id: string) => ['actions', id] as const,
};

export function useActions() {
  return useQuery({
    queryKey: actionKeys.all,
    queryFn: () => actionApi.getAll(),
  });
}
