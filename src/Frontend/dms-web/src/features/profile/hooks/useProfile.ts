import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { useNavigate } from 'react-router-dom';
import { authKeys } from '../../auth/hooks/useAuth';
import { clearCsrfToken } from '../../../services/apiClient';
import { profileApi } from '../api/profileApi';
import type {
  ChangeMyPasswordRequest,
  UpdateMyAvatarRequest,
  UpdateMyProfileRequest,
} from '../types/profile.types';

export const profileKeys = {
  all: ['profile'] as const,
  me: ['profile', 'me'] as const,
};

export function useMyProfile() {
  return useQuery({
    queryKey: profileKeys.me,
    queryFn: () => profileApi.get(),
    staleTime: 60_000,
  });
}

export function useUpdateMyProfile() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (payload: UpdateMyProfileRequest) => profileApi.update(payload),
    onSuccess: async () => {
      await queryClient.invalidateQueries({ queryKey: profileKeys.me });
      await queryClient.invalidateQueries({ queryKey: authKeys.me });
    },
  });
}

export function useUpdateMyAvatar() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (payload: UpdateMyAvatarRequest) =>
      profileApi.updateAvatar(payload),
    onSuccess: async () => {
      await queryClient.invalidateQueries({ queryKey: profileKeys.me });
      await queryClient.invalidateQueries({ queryKey: authKeys.me });
    },
  });
}

export function useChangeMyPassword() {
  const queryClient = useQueryClient();
  const navigate = useNavigate();

  return useMutation({
    mutationFn: (payload: ChangeMyPasswordRequest) =>
      profileApi.changePassword(payload),
    onSuccess: () => {
      clearCsrfToken();
      queryClient.setQueryData(authKeys.me, null);
      queryClient.removeQueries({ queryKey: profileKeys.all });
      navigate('/login', { replace: true });
    },
  });
}
