import { z } from 'zod';
import type { MessageKey } from '../../../i18n/messages';

export function createLoginSchema(t: (key: MessageKey) => string) {
  return z.object({
    username: z.string().trim().min(1, t('usernameRequired')).max(100),
    password: z.string().min(1, t('passwordRequired')).max(200),
    rememberMe: z.boolean(),
  });
}

export type LoginFormValues = {
  username: string;
  password: string;
  rememberMe: boolean;
};

const REMEMBERED_USERNAME_KEY = 'dms.rememberedUsername';

export function loadRememberedUsername(): string | null {
  try {
    const value = localStorage.getItem(REMEMBERED_USERNAME_KEY);
    return value?.trim() ? value.trim() : null;
  } catch {
    return null;
  }
}

export function persistRememberedUsername(username: string, rememberMe: boolean): void {
  try {
    if (rememberMe) {
      localStorage.setItem(REMEMBERED_USERNAME_KEY, username.trim());
    } else {
      localStorage.removeItem(REMEMBERED_USERNAME_KEY);
    }
  } catch {
    // Ignore storage failures (private mode, quota, etc.).
  }
}
