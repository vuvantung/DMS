import KeyboardArrowDownIcon from '@mui/icons-material/KeyboardArrowDown';
import {
  Box,
  ButtonBase,
  ListItemIcon,
  ListItemText,
  Menu,
  MenuItem,
  Typography,
} from '@mui/material';
import { useState, type MouseEvent } from 'react';
import { useI18n } from '../../i18n/useI18n';
import type { AppLocale } from '../../stores/preferencesStore';
import { UnitedKingdomFlag, VietnamFlag } from './LocaleFlags';

type LanguageComboboxProps = {
  onDarkBackdrop?: boolean;
};

const options: { locale: AppLocale; Flag: typeof VietnamFlag; labelKey: 'vietnamese' | 'english' }[] =
  [
    { locale: 'vi', Flag: VietnamFlag, labelKey: 'vietnamese' },
    { locale: 'en', Flag: UnitedKingdomFlag, labelKey: 'english' },
  ];

export function LanguageCombobox({ onDarkBackdrop = false }: LanguageComboboxProps) {
  const { t, locale, setLocale } = useI18n();
  const [anchor, setAnchor] = useState<null | HTMLElement>(null);
  const current = options.find((item) => item.locale === locale) ?? options[0];
  const CurrentFlag = current.Flag;

  const open = (event: MouseEvent<HTMLElement>) => {
    setAnchor(event.currentTarget);
  };

  const close = () => setAnchor(null);

  const select = (next: AppLocale) => {
    setLocale(next);
    close();
  };

  return (
    <>
      <ButtonBase
        onClick={open}
        aria-label={t('language')}
        aria-haspopup="listbox"
        aria-expanded={Boolean(anchor)}
        sx={{
          display: 'inline-flex',
          alignItems: 'center',
          gap: 1,
          px: 1.25,
          py: 0.75,
          borderRadius: 999,
          border: '1px solid',
          borderColor: onDarkBackdrop ? 'rgba(255,255,255,0.55)' : 'divider',
          bgcolor: onDarkBackdrop ? 'rgba(255,255,255,0.92)' : 'background.paper',
          color: 'text.primary',
          boxShadow: onDarkBackdrop ? 'none' : 0,
          '&:hover': {
            bgcolor: onDarkBackdrop ? 'rgba(255,255,255,1)' : 'action.hover',
          },
        }}
      >
        <Box
          sx={{
            width: 22,
            height: 22,
            borderRadius: '50%',
            overflow: 'hidden',
            display: 'inline-flex',
            alignItems: 'center',
            justifyContent: 'center',
            flexShrink: 0,
            boxShadow: '0 0 0 1px rgba(0,0,0,0.08)',
          }}
        >
          <CurrentFlag size={28} />
        </Box>
        <Typography variant="body2" sx={{ fontWeight: 600, lineHeight: 1 }}>
          {t(current.labelKey)}
        </Typography>
        <KeyboardArrowDownIcon sx={{ fontSize: 18, color: 'text.secondary' }} />
      </ButtonBase>

      <Menu
        anchorEl={anchor}
        open={Boolean(anchor)}
        onClose={close}
        anchorOrigin={{ vertical: 'bottom', horizontal: 'right' }}
        transformOrigin={{ vertical: 'top', horizontal: 'right' }}
        slotProps={{
          paper: {
            sx: {
              mt: 1,
              minWidth: 180,
              borderRadius: 2,
              boxShadow: 4,
            },
          },
        }}
      >
        {options.map(({ locale: optionLocale, Flag, labelKey }) => (
          <MenuItem
            key={optionLocale}
            selected={locale === optionLocale}
            onClick={() => select(optionLocale)}
          >
            <ListItemIcon sx={{ minWidth: 36 }}>
              <Box
                sx={{
                  width: 22,
                  height: 22,
                  borderRadius: '50%',
                  overflow: 'hidden',
                  display: 'inline-flex',
                  alignItems: 'center',
                  justifyContent: 'center',
                }}
              >
                <Flag size={28} />
              </Box>
            </ListItemIcon>
            <ListItemText primary={t(labelKey)} />
          </MenuItem>
        ))}
      </Menu>
    </>
  );
}
