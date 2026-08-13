import type { AppLocale } from '../stores/preferencesStore';

const labels: Record<AppLocale, Record<string, string>> = {
  en: {
    HOME: 'Home',
    ORGANIZATION: 'Organization',
    POSITIONS: 'Positions',
    IDENTITY: 'Identity',
    AUTHORIZATION: 'Authorization',
    NAVIGATION: 'Navigation',
    USERS: 'Users',
    PERSONAL_PROFILE: 'Personal Profile',
    ROLES: 'Roles',
    PERMISSIONS: 'Permissions',
    FUNCTION_GROUPS: 'Function Groups',
    MENUS: 'Menus',
  },
  vi: {
    HOME: 'Trang chủ',
    ORGANIZATION: 'Tổ chức',
    POSITIONS: 'Chức vụ',
    IDENTITY: 'Định danh',
    AUTHORIZATION: 'Phân quyền',
    NAVIGATION: 'Điều hướng',
    USERS: 'Người dùng',
    PERSONAL_PROFILE: 'Thông tin cá nhân',
    ROLES: 'Vai trò',
    PERMISSIONS: 'Quyền hạn',
    FUNCTION_GROUPS: 'Nhóm chức năng',
    MENUS: 'Menu',
  },
};

const descriptions: Record<AppLocale, Record<string, string>> = {
  en: {
    HOME: 'System home',
    ORGANIZATION: 'Organization management',
    IDENTITY: 'Identity management',
    AUTHORIZATION: 'Authorization management',
    NAVIGATION: 'Navigation management',
  },
  vi: {
    HOME: 'Trang chủ hệ thống',
    ORGANIZATION: 'Quản lý tổ chức',
    IDENTITY: 'Quản lý định danh',
    AUTHORIZATION: 'Quản lý phân quyền',
    NAVIGATION: 'Quản lý điều hướng',
  },
};

export function translateNavLabel(
  locale: AppLocale,
  code: string,
  fallback: string,
): string {
  return labels[locale][code] ?? labels.en[code] ?? fallback;
}

export function translateNavDescription(
  locale: AppLocale,
  code: string,
  fallback?: string | null,
): string {
  const mapped = descriptions[locale][code] ?? descriptions.en[code];
  if (mapped) {
    return mapped;
  }
  return fallback?.trim() ? fallback : '—';
}
