import MenuIcon from '@mui/icons-material/Menu';
import {
  AppBar,
  Box,
  Drawer,
  IconButton,
  Toolbar,
  Typography,
  useMediaQuery,
} from '@mui/material';
import { useTheme } from '@mui/material/styles';
import { Outlet } from 'react-router-dom';
import { AppHeaderActions } from '../components/preferences/AppHeaderActions';
import { DynamicSideNav } from '../features/navigation/components/DynamicSideNav';
import { useAuthorizedNavigation } from '../features/navigation/hooks/useAuthorizedNavigation';
import { useI18n } from '../i18n/useI18n';
import { useUiStore } from '../stores/uiStore';

const DRAWER_WIDTH = 260;

export function MainLayout() {
  const theme = useTheme();
  const isMobile = useMediaQuery(theme.breakpoints.down('md'));
  const sidebarOpen = useUiStore((state) => state.sidebarOpen);
  const setSidebarOpen = useUiStore((state) => state.setSidebarOpen);
  const toggleSidebar = useUiStore((state) => state.toggleSidebar);
  const { t } = useI18n();
  const navigationQuery = useAuthorizedNavigation();

  const closeMobileDrawer = () => {
    if (isMobile) {
      setSidebarOpen(false);
    }
  };

  const drawerContent = (
    <Box
      sx={{
        height: '100%',
        display: 'flex',
        flexDirection: 'column',
        overflow: 'auto',
      }}
    >
      <Toolbar>
        <Typography variant="subtitle1" sx={{ fontWeight: 600 }}>
          {t('navigation')}
        </Typography>
      </Toolbar>

      {navigationQuery.isLoading ? (
        <Box sx={{ px: 2, py: 1 }}>
          <Typography variant="body2" color="text.secondary">
            {t('loadingNavigation')}
          </Typography>
        </Box>
      ) : navigationQuery.error ? (
        <Box sx={{ px: 2, py: 1 }}>
          <Typography variant="body2" color="error">
            {(navigationQuery.error as Error).message}
          </Typography>
        </Box>
      ) : (
        <DynamicSideNav
          groups={navigationQuery.data ?? []}
          onNavigate={closeMobileDrawer}
        />
      )}
    </Box>
  );

  return (
    <Box sx={{ display: 'flex', minHeight: '100vh' }}>
      <AppBar
        position="fixed"
        elevation={0}
        color="default"
        sx={{
          zIndex: (t) => t.zIndex.drawer + 1,
          borderBottom: 1,
          borderColor: 'divider',
        }}
      >
        <Toolbar sx={{ gap: 1 }}>
          <IconButton
            edge="start"
            color="inherit"
            aria-label="toggle sidebar"
            onClick={toggleSidebar}
          >
            <MenuIcon />
          </IconButton>

          <Typography variant="h6" component="div" sx={{ mr: 1 }}>
            {t('appName')}
          </Typography>

          <Box sx={{ flexGrow: 1 }} />

          <AppHeaderActions variant="app" />
        </Toolbar>
      </AppBar>

      <Box
        component="nav"
        sx={{
          width: { md: sidebarOpen ? DRAWER_WIDTH : 0 },
          flexShrink: { md: 0 },
        }}
      >
        {isMobile ? (
          <Drawer
            variant="temporary"
            open={sidebarOpen}
            onClose={() => setSidebarOpen(false)}
            ModalProps={{ keepMounted: true }}
            sx={{
              '& .MuiDrawer-paper': {
                width: DRAWER_WIDTH,
                boxSizing: 'border-box',
              },
            }}
          >
            {drawerContent}
          </Drawer>
        ) : (
          <Drawer
            variant="persistent"
            open={sidebarOpen}
            sx={{
              '& .MuiDrawer-paper': {
                width: DRAWER_WIDTH,
                boxSizing: 'border-box',
              },
            }}
          >
            {drawerContent}
          </Drawer>
        )}
      </Box>

      <Box
        component="main"
        sx={{
          flexGrow: 1,
          width: {
            md: sidebarOpen ? `calc(100% - ${DRAWER_WIDTH}px)` : '100%',
          },
          bgcolor: 'background.default',
        }}
      >
        <Toolbar />
        <Box sx={{ p: 3 }}>
          <Outlet />
        </Box>
      </Box>
    </Box>
  );
}
