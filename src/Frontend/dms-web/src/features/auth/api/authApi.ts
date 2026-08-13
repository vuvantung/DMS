import { ensureCsrfToken, apiGet, apiPost } from '../../../services/apiClient';
import type {
  CsrfResponse,
  CurrentUser,
  LoginRequest,
  LoginResponse,
} from '../types/auth.types';

export const authApi = {
  getCsrf: async (): Promise<CsrfResponse> => {
    const token = await ensureCsrfToken();
    return { token };
  },
  login: (payload: LoginRequest) =>
    apiPost<LoginResponse>('/api/auth/login', payload),
  logout: () => apiPost<void>('/api/auth/logout'),
  me: () => apiGet<CurrentUser>('/api/auth/me'),
};
