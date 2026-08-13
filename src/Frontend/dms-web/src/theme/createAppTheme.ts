import { createTheme, type Theme } from '@mui/material/styles';
import type { ColorMode } from '../stores/preferencesStore';

export function createAppTheme(colorMode: ColorMode): Theme {
  return createTheme({
    palette: {
      mode: colorMode,
      primary: {
        main: colorMode === 'light' ? '#1565c0' : '#90caf9',
      },
      secondary: {
        main: colorMode === 'light' ? '#455a64' : '#b0bec5',
      },
      background:
        colorMode === 'light'
          ? {
              default: '#f4f6f8',
              paper: '#ffffff',
            }
          : {
              default: '#0f1419',
              paper: '#1a2332',
            },
    },
    shape: {
      borderRadius: 8,
    },
  });
}
