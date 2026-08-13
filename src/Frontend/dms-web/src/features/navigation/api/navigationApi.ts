import { apiGet } from '../../../services/apiClient';
import type { NavigationGroupDto } from '../types/navigation.types';

export const navigationApi = {
  getAuthorized: () => apiGet<NavigationGroupDto[]>('/api/navigation/authorized'),
};
