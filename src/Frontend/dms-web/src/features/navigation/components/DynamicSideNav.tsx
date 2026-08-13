import {
  Box,
  Collapse,
  List,
  ListItemButton,
  ListItemIcon,
  ListItemText,
  Typography,
} from '@mui/material';
import ExpandLess from '@mui/icons-material/ExpandLess';
import ExpandMore from '@mui/icons-material/ExpandMore';
import { useState } from 'react';
import { Link as RouterLink, useLocation } from 'react-router-dom';
import { translateNavLabel } from '../../../i18n/navLabels';
import { useI18n } from '../../../i18n/useI18n';
import type {
  NavigationGroupDto,
  NavigationMenuDto,
} from '../types/navigation.types';
import { resolveNavIcon } from '../utils/navIcons';

type DynamicSideNavProps = {
  groups: NavigationGroupDto[];
  onNavigate?: () => void;
};

function isPathActive(pathname: string, path?: string | null): boolean {
  if (!path) {
    return false;
  }

  if (path === '/') {
    return pathname === '/';
  }

  return pathname === path || pathname.startsWith(`${path}/`);
}

function hasActiveDescendant(
  pathname: string,
  menu: NavigationMenuDto,
): boolean {
  if (isPathActive(pathname, menu.path)) {
    return true;
  }

  return menu.children.some((child) => hasActiveDescendant(pathname, child));
}

type NavMenuItemProps = {
  menu: NavigationMenuDto;
  depth: number;
  onNavigate?: () => void;
};

function NavMenuItem({ menu, depth, onNavigate }: NavMenuItemProps) {
  const location = useLocation();
  const { locale } = useI18n();
  const label = translateNavLabel(locale, menu.code, menu.name);
  const hasChildren = menu.children.length > 0;
  const active =
    isPathActive(location.pathname, menu.path) ||
    hasActiveDescendant(location.pathname, menu);
  const [open, setOpen] = useState(active);
  const Icon = resolveNavIcon(menu.icon);
  const pl = 2 + depth * 1.5;

  if (hasChildren) {
    return (
      <>
        <ListItemButton
          selected={Boolean(menu.path) && isPathActive(location.pathname, menu.path)}
          onClick={() => {
            if (menu.path) {
              onNavigate?.();
            }
            setOpen((prev) => !prev);
          }}
          component={menu.path ? RouterLink : 'div'}
          to={menu.path ?? undefined}
          sx={{ pl }}
        >
          <ListItemIcon sx={{ minWidth: 36 }}>
            <Icon fontSize="small" />
          </ListItemIcon>
          <ListItemText primary={label} />
          {open ? <ExpandLess fontSize="small" /> : <ExpandMore fontSize="small" />}
        </ListItemButton>
        <Collapse in={open} timeout="auto" unmountOnExit>
          <List disablePadding>
            {menu.children.map((child) => (
              <NavMenuItem
                key={child.id}
                menu={child}
                depth={depth + 1}
                onNavigate={onNavigate}
              />
            ))}
          </List>
        </Collapse>
      </>
    );
  }

  if (!menu.path) {
    return (
      <ListItemButton disabled sx={{ pl }}>
        <ListItemIcon sx={{ minWidth: 36 }}>
          <Icon fontSize="small" />
        </ListItemIcon>
        <ListItemText primary={label} />
      </ListItemButton>
    );
  }

  return (
    <ListItemButton
      component={RouterLink}
      to={menu.path}
      selected={isPathActive(location.pathname, menu.path)}
      onClick={onNavigate}
      sx={{ pl }}
    >
      <ListItemIcon sx={{ minWidth: 36 }}>
        <Icon fontSize="small" />
      </ListItemIcon>
      <ListItemText primary={label} />
    </ListItemButton>
  );
}

export function DynamicSideNav({ groups, onNavigate }: DynamicSideNavProps) {
  const { t, locale } = useI18n();

  if (groups.length === 0) {
    return (
      <Box sx={{ p: 2 }}>
        <Typography variant="body2" color="text.secondary">
          {t('noAuthorizedMenus')}
        </Typography>
      </Box>
    );
  }

  return (
    <Box sx={{ py: 1 }}>
      {groups.map((group) => (
        <Box key={group.id} sx={{ mb: 1 }}>
          <Typography
            variant="caption"
            color="text.secondary"
            sx={{
              px: 2,
              py: 0.5,
              display: 'block',
              fontWeight: 600,
              letterSpacing: 0.4,
              textTransform: 'uppercase',
            }}
          >
            {translateNavLabel(locale, group.code, group.name)}
          </Typography>
          <List dense disablePadding>
            {group.menus.map((menu) => (
              <NavMenuItem
                key={menu.id}
                menu={menu}
                depth={0}
                onNavigate={onNavigate}
              />
            ))}
          </List>
        </Box>
      ))}
    </Box>
  );
}
