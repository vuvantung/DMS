import { useQuery } from '@tanstack/react-query';
import { navigationApi } from '../api/navigationApi';

export const navigationKeys = {
  all: ['navigation'] as const,
  authorized: ['navigation', 'authorized'] as const,
};

export function useAuthorizedNavigation() {
  return useQuery({
    queryKey: navigationKeys.authorized,
    queryFn: () => navigationApi.getAuthorized(),
  });
}
