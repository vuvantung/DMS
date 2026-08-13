import { apiGet, apiPut } from '../../../services/apiClient';
import type {
  ChangeMyPasswordRequest,
  MyProfile,
  UpdateMyAvatarRequest,
  UpdateMyProfileRequest,
} from '../types/profile.types';

export const profileApi = {
  get: () => apiGet<MyProfile>('/api/profile'),
  update: (payload: UpdateMyProfileRequest) =>
    apiPut<MyProfile>('/api/profile', payload),
  updateAvatar: (payload: UpdateMyAvatarRequest) =>
    apiPut<MyProfile>('/api/profile/avatar', payload),
  changePassword: (payload: ChangeMyPasswordRequest) =>
    apiPut<void>('/api/profile/password', payload),
};
