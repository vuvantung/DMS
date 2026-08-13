import { CssBaseline, ThemeProvider } from '@mui/material';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { type ReactNode, useEffect, useMemo, useState } from 'react';
import { BrowserRouter } from 'react-router-dom';
import { authKeys } from '../features/auth/hooks/useAuth';
import { AppRoutes } from '../routes/AppRoutes';
import {
  clearCsrfToken,
  setUnauthorizedHandler,
} from '../services/apiClient';
import { usePreferencesStore } from '../stores/preferencesStore';
import { createAppTheme } from '../theme/createAppTheme';

type AppProvidersProps = {
  children?: ReactNode;
};

function ThemedApp({ children }: { children?: ReactNode }) {
  const colorMode = usePreferencesStore((state) => state.colorMode);
  const locale = usePreferencesStore((state) => state.locale);
  const theme = useMemo(() => createAppTheme(colorMode), [colorMode]);

  useEffect(() => {
    document.documentElement.lang = locale;
  }, [locale]);

  useEffect(() => {
    document.documentElement.setAttribute('data-color-mode', colorMode);
  }, [colorMode]);

  return (
    <ThemeProvider theme={theme}>
      <CssBaseline />
      <BrowserRouter>{children ?? <AppRoutes />}</BrowserRouter>
    </ThemeProvider>
  );
}

export function AppProviders({ children }: AppProvidersProps) {
  const [queryClient] = useState(
    () =>
      new QueryClient({
        defaultOptions: {
          queries: {
            retry: false,
          },
        },
      }),
  );

  useEffect(() => {
    setUnauthorizedHandler(() => {
      clearCsrfToken();
      queryClient.setQueryData(authKeys.me, null);
    });

    return () => setUnauthorizedHandler(null);
  }, [queryClient]);

  return (
    <QueryClientProvider client={queryClient}>
      <ThemedApp>{children}</ThemedApp>
    </QueryClientProvider>
  );
}
