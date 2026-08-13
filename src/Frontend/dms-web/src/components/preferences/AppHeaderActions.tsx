import DarkModeOutlinedIcon from '@mui/icons-material/DarkModeOutlined';
import LightModeOutlinedIcon from '@mui/icons-material/LightModeOutlined';
import NotificationsNoneOutlinedIcon from '@mui/icons-material/NotificationsNoneOutlined';
import PersonOutlineOutlinedIcon from '@mui/icons-material/PersonOutlineOutlined';
import {
  Avatar,
  Badge,
  Box,
  Divider,
  IconButton,
  ListItemText,
  Menu,
  MenuItem,
  Stack,
  Tooltip,
  Typography,
} from '@mui/material';
import { useState, type MouseEvent } from 'react';
import { useNavigate } from 'react-router-dom';
import { useCurrentUser, useLogout } from '../../features/auth/hooks/useAuth';
import { useI18n } from '../../i18n/useI18n';
import { usePreferencesStore } from '../../stores/preferencesStore';
import { LanguageCombobox } from './LanguageCombobox';

type AppHeaderActionsProps = {
  /** Login page: only language + theme. */
  variant?: 'app' | 'login';
};

export function AppHeaderActions({ variant = 'app' }: AppHeaderActionsProps) {
  const { t } = useI18n();
  const navigate = useNavigate();
  const colorMode = usePreferencesStore((state) => state.colorMode);
  const setColorMode = usePreferencesStore((state) => state.setColorMode);
  const currentUser = useCurrentUser();
  const logout = useLogout();

  const [userAnchor, setUserAnchor] = useState<null | HTMLElement>(null);
  const [notifAnchor, setNotifAnchor] = useState<null | HTMLElement>(null);

  const displayName =
    currentUser.data?.fullName || currentUser.data?.username || t('user');
  const email = currentUser.data?.email;
  const username = currentUser.data?.username;
  const avatarUrl = currentUser.data?.avatarUrl;

  const openUserMenu = (event: MouseEvent<HTMLElement>) => {
    setUserAnchor(event.currentTarget);
  };

  const closeUserMenu = () => setUserAnchor(null);

  const goProfile = (tab?: 'info' | 'password') => {
    closeUserMenu();
    if (!tab || tab === 'info') {
      navigate('/profile');
      return;
    }
    navigate(`/profile?tab=${tab}`);
  };

  const toggleTheme = () => {
    setColorMode(colorMode === 'light' ? 'dark' : 'light');
  };

  const themeTooltip =
    colorMode === 'light' ? t('switchToDark') : t('switchToLight');

  const themeButtonSx =
    variant === 'login'
      ? {
          bgcolor: 'rgba(255,255,255,0.85)',
          '&:hover': { bgcolor: 'rgba(255,255,255,0.95)' },
        }
      : undefined;

  return (
    <Stack direction="row" spacing={1} sx={{ alignItems: 'center' }}>
      {variant === 'app' ? (
        <>
          <Box
            sx={{
              display: { xs: 'none', sm: 'flex' },
              flexDirection: 'column',
              alignItems: 'flex-end',
              mr: 0.5,
              lineHeight: 1.2,
            }}
          >
            <Typography variant="body2" sx={{ fontWeight: 600 }}>
              {displayName}
            </Typography>
            {username ? (
              <Typography variant="caption" color="text.secondary">
                {username}
              </Typography>
            ) : null}
          </Box>

          <Tooltip title={t('account')}>
            <IconButton
              color="inherit"
              onClick={openUserMenu}
              aria-label={t('account')}
              size="small"
            >
              <Avatar
                src={avatarUrl ?? undefined}
                sx={{
                  width: 34,
                  height: 34,
                  bgcolor: 'primary.main',
                  fontSize: 14,
                }}
              >
                <PersonOutlineOutlinedIcon fontSize="small" />
              </Avatar>
            </IconButton>
          </Tooltip>

          <Menu
            anchorEl={userAnchor}
            open={Boolean(userAnchor)}
            onClose={closeUserMenu}
            anchorOrigin={{ vertical: 'bottom', horizontal: 'right' }}
            transformOrigin={{ vertical: 'top', horizontal: 'right' }}
          >
            <Box sx={{ px: 2, py: 1.5, minWidth: 240 }}>
              <Typography variant="subtitle2">{displayName}</Typography>
              {username ? (
                <Typography variant="body2" color="text.secondary">
                  {username}
                </Typography>
              ) : null}
              {email ? (
                <Typography variant="caption" color="text.secondary">
                  {email}
                </Typography>
              ) : null}
            </Box>
            <Divider />
            <MenuItem onClick={() => goProfile('info')}>
              <ListItemText primary={t('personalProfile')} />
            </MenuItem>
            <MenuItem onClick={() => goProfile('info')}>
              <ListItemText primary={t('changeAvatar')} />
            </MenuItem>
            <MenuItem onClick={() => goProfile('password')}>
              <ListItemText primary={t('changePassword')} />
            </MenuItem>
            <Divider />
            <MenuItem
              onClick={() => {
                closeUserMenu();
                logout.mutate();
              }}
              disabled={logout.isPending}
            >
              <ListItemText
                primary={logout.isPending ? t('signingOut') : t('logout')}
              />
            </MenuItem>
          </Menu>

          <Tooltip title={t('notifications')}>
            <IconButton
              color="inherit"
              size="small"
              aria-label={t('notifications')}
              onClick={(event) => setNotifAnchor(event.currentTarget)}
            >
              <Badge badgeContent={0} color="error" invisible>
                <NotificationsNoneOutlinedIcon />
              </Badge>
            </IconButton>
          </Tooltip>

          <Menu
            anchorEl={notifAnchor}
            open={Boolean(notifAnchor)}
            onClose={() => setNotifAnchor(null)}
            anchorOrigin={{ vertical: 'bottom', horizontal: 'right' }}
            transformOrigin={{ vertical: 'top', horizontal: 'right' }}
          >
            <MenuItem disabled>
              <ListItemText primary={t('noNotifications')} />
            </MenuItem>
          </Menu>
        </>
      ) : null}

      <Tooltip title={themeTooltip}>
        <IconButton
          color="inherit"
          size="small"
          onClick={toggleTheme}
          aria-label={themeTooltip}
          sx={themeButtonSx}
        >
          {colorMode === 'light' ? (
            <LightModeOutlinedIcon />
          ) : (
            <DarkModeOutlinedIcon />
          )}
        </IconButton>
      </Tooltip>

      <LanguageCombobox onDarkBackdrop={variant === 'login'} />
    </Stack>
  );
}
