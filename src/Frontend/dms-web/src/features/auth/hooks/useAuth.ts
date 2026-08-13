import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { useNavigate } from 'react-router-dom';
import { clearCsrfToken, ensureCsrfToken } from '../../../services/apiClient';
import { authApi } from '../api/authApi';
import type { LoginRequest } from '../types/auth.types';

export const authKeys = {
  all: ['auth'] as const,
  me: ['auth', 'me'] as const,
};

export function useCurrentUser() {
  return useQuery({
    queryKey: authKeys.me,
    queryFn: () => authApi.me(),
    retry: false,
    staleTime: 5 * 60 * 1000,
  });
}

export function useLogin() {
  const queryClient = useQueryClient();
  const navigate = useNavigate();

  return useMutation({
    mutationFn: (payload: LoginRequest) => authApi.login(payload),
    onSuccess: async () => {
      // Antiforgery tokens issued before login are bound to the anonymous identity.
      clearCsrfToken();
      await ensureCsrfToken(true);
      await queryClient.invalidateQueries({ queryKey: authKeys.me });
      navigate('/', { replace: true });
    },
  });
}

export function useLogout() {
  const queryClient = useQueryClient();
  const navigate = useNavigate();

  return useMutation({
    mutationFn: () => authApi.logout(),
    onSettled: async () => {
      clearCsrfToken();
      queryClient.setQueryData(authKeys.me, null);
      navigate('/login', { replace: true });
    },
  });
}
