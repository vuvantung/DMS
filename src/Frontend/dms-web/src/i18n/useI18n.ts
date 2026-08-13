import { useCallback } from 'react';
import { usePreferencesStore } from '../stores/preferencesStore';
import { translate, type MessageKey } from './messages';

export function useI18n() {
  const locale = usePreferencesStore((state) => state.locale);
  const setLocale = usePreferencesStore((state) => state.setLocale);

  const t = useCallback(
    (key: MessageKey, vars?: Record<string, string>) =>
      translate(locale, key, vars),
    [locale],
  );

  return { locale, setLocale, t };
}
