import { create } from 'zustand';

export type AppLocale = 'en' | 'vi';
export type ColorMode = 'light' | 'dark';

const STORAGE_KEY = 'dms.preferences';

type StoredPreferences = {
  locale: AppLocale;
  colorMode: ColorMode;
};

type PreferencesState = StoredPreferences & {
  setLocale: (locale: AppLocale) => void;
  setColorMode: (colorMode: ColorMode) => void;
};

function readStored(): StoredPreferences {
  try {
    const raw = localStorage.getItem(STORAGE_KEY);
    if (!raw) {
      return { locale: 'vi', colorMode: 'light' };
    }

    const parsed = JSON.parse(raw) as Partial<StoredPreferences>;
    return {
      locale: parsed.locale === 'en' || parsed.locale === 'vi' ? parsed.locale : 'vi',
      colorMode:
        parsed.colorMode === 'dark' || parsed.colorMode === 'light'
          ? parsed.colorMode
          : 'light',
    };
  } catch {
    return { locale: 'vi', colorMode: 'light' };
  }
}

function persist(state: StoredPreferences): void {
  try {
    localStorage.setItem(
      STORAGE_KEY,
      JSON.stringify({
        locale: state.locale,
        colorMode: state.colorMode,
      }),
    );
  } catch {
    // Ignore private-mode / quota failures.
  }
}

const initial = readStored();

export const usePreferencesStore = create<PreferencesState>((set) => ({
  locale: initial.locale,
  colorMode: initial.colorMode,
  setLocale: (locale) =>
    set((state) => {
      const next = { ...state, locale };
      persist(next);
      return { locale };
    }),
  setColorMode: (colorMode) =>
    set((state) => {
      const next = { ...state, colorMode };
      persist(next);
      return { colorMode };
    }),
}));
