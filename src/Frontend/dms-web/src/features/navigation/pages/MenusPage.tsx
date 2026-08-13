import {
  Alert,
  Box,
  Button,
  Chip,
  DialogContentText,
  FormControl,
  InputLabel,
  MenuItem,
  Paper,
  Select,
  Stack,
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableRow,
  Typography,
} from '@mui/material';
import { useMemo, useState } from 'react';
import { AppDialog } from '../../../components/dialogs/AppDialog';
import { translateNavLabel } from '../../../i18n/navLabels';
import { useI18n } from '../../../i18n/useI18n';
import { MenuFormDialog } from '../components/MenuFormDialog';
import { MenuPermissionsDialog } from '../components/MenuPermissionsDialog';
import { useFunctionGroups } from '../hooks/useFunctionGroups';
import {
  useCreateMenu,
  useDeleteMenu,
  useMenus,
  useUpdateMenu,
} from '../hooks/useMenus';
import type { MenuFormValues } from '../schemas/navigation.schemas';
import type { Menu } from '../types/navigation.types';

type FormMode = { open: false } | { open: true; mode: 'create' | 'edit' };

export function MenusPage() {
  const { t, locale } = useI18n();
  const [functionGroupFilter, setFunctionGroupFilter] = useState('');
  const [formState, setFormState] = useState<FormMode>({ open: false });
  const [editingMenu, setEditingMenu] = useState<Menu | null>(null);
  const [permissionsMenu, setPermissionsMenu] = useState<Menu | null>(null);
  const [formError, setFormError] = useState<string | null>(null);
  const [deleteTarget, setDeleteTarget] = useState<Menu | null>(null);

  const groupsQuery = useFunctionGroups();
  const menusQuery = useMenus(functionGroupFilter || undefined);
  const allMenusQuery = useMenus();
  const createMenu = useCreateMenu();
  const updateMenu = useUpdateMenu();
  const deleteMenu = useDeleteMenu();

  const groupById = useMemo(() => {
    const map = new Map<string, { code: string; name: string }>();
    for (const group of groupsQuery.data ?? []) {
      map.set(group.id, { code: group.code, name: group.name });
    }
    return map;
  }, [groupsQuery.data]);

  const menuById = useMemo(() => {
    const map = new Map<string, Menu>();
    for (const menu of allMenusQuery.data ?? []) {
      map.set(menu.id, menu);
    }
    return map;
  }, [allMenusQuery.data]);

  const openCreate = () => {
    setEditingMenu(null);
    setFormError(null);
    setFormState({ open: true, mode: 'create' });
  };

  const openEdit = (menu: Menu) => {
    setEditingMenu(menu);
    setFormError(null);
    setFormState({ open: true, mode: 'edit' });
  };

  const closeForm = () => {
    setFormState({ open: false });
    setEditingMenu(null);
    setFormError(null);
  };

  const handleSubmit = async (values: MenuFormValues) => {
    if (!formState.open) {
      return;
    }

    setFormError(null);

    const parentMenuId =
      values.parentMenuId && values.parentMenuId.length > 0
        ? values.parentMenuId
        : undefined;

    try {
      if (formState.mode === 'create') {
        await createMenu.mutateAsync({
          functionGroupId: values.functionGroupId,
          parentMenuId,
          code: values.code,
          name: values.name,
          path: values.path.trim() ? values.path.trim() : undefined,
          icon: values.icon.trim() ? values.icon.trim() : undefined,
          sortOrder: values.sortOrder,
          isActive: values.isActive,
        });
      } else if (editingMenu) {
        await updateMenu.mutateAsync({
          id: editingMenu.id,
          payload: {
            parentMenuId: parentMenuId ?? null,
            code: values.code,
            name: values.name,
            path: values.path.trim() ? values.path.trim() : undefined,
            icon: values.icon.trim() ? values.icon.trim() : undefined,
            sortOrder: values.sortOrder,
            isActive: values.isActive,
          },
        });
      }

      closeForm();
    } catch (error) {
      setFormError((error as Error).message);
    }
  };

  const handleDelete = async () => {
    if (!deleteTarget) {
      return;
    }

    try {
      await deleteMenu.mutateAsync(deleteTarget.id);
      setDeleteTarget(null);
    } catch (error) {
      setFormError((error as Error).message);
      setDeleteTarget(null);
    }
  };

  const displayMenuName = (menu: Menu) =>
    translateNavLabel(locale, menu.code, menu.name);

  const displayGroupName = (menu: Menu) => {
    const group = groupById.get(menu.functionGroupId);
    if (group) {
      return translateNavLabel(locale, group.code, group.name);
    }
    return menu.functionGroupName;
  };

  return (
    <Stack spacing={2}>
      <Stack
        direction={{ xs: 'column', sm: 'row' }}
        spacing={2}
        sx={{
          justifyContent: 'space-between',
          alignItems: { xs: 'stretch', sm: 'center' },
        }}
      >
        <Typography variant="h4" component="h1">
          {t('menusTitle')}
        </Typography>
        <Button variant="contained" onClick={openCreate}>
          {t('addMenu')}
        </Button>
      </Stack>

      {formError && !formState.open ? (
        <Alert severity="error" onClose={() => setFormError(null)}>
          {formError}
        </Alert>
      ) : null}

      <FormControl sx={{ maxWidth: 360 }}>
        <InputLabel id="menus-function-group-filter-label">
          {t('filterByFunctionGroup')}
        </InputLabel>
        <Select
          labelId="menus-function-group-filter-label"
          label={t('filterByFunctionGroup')}
          value={functionGroupFilter}
          onChange={(event) => setFunctionGroupFilter(event.target.value)}
        >
          <MenuItem value="">{t('allFunctionGroups')}</MenuItem>
          {(groupsQuery.data ?? []).map((group) => (
            <MenuItem key={group.id} value={group.id}>
              {translateNavLabel(locale, group.code, group.name)}
            </MenuItem>
          ))}
        </Select>
      </FormControl>

      <Paper variant="outlined">
        {menusQuery.isLoading ? (
          <Box sx={{ p: 3 }}>
            <Typography color="text.secondary">{t('loadingMenus')}</Typography>
          </Box>
        ) : menusQuery.error ? (
          <Box sx={{ p: 3 }}>
            <Typography color="error">
              {(menusQuery.error as Error).message}
            </Typography>
          </Box>
        ) : (
          <Table size="small">
            <TableHead>
              <TableRow>
                <TableCell>{t('code')}</TableCell>
                <TableCell>{t('name')}</TableCell>
                <TableCell>{t('functionGroup')}</TableCell>
                <TableCell>{t('parent')}</TableCell>
                <TableCell>{t('path')}</TableCell>
                <TableCell>{t('icon')}</TableCell>
                <TableCell>{t('sort')}</TableCell>
                <TableCell>{t('status')}</TableCell>
                <TableCell align="right">{t('actions')}</TableCell>
              </TableRow>
            </TableHead>
            <TableBody>
              {(menusQuery.data ?? []).length === 0 ? (
                <TableRow>
                  <TableCell colSpan={9}>
                    <Typography color="text.secondary" sx={{ py: 2 }}>
                      {t('noMenus')}
                    </Typography>
                  </TableCell>
                </TableRow>
              ) : (
                (menusQuery.data ?? []).map((menu) => {
                  const parent = menu.parentMenuId
                    ? menuById.get(menu.parentMenuId)
                    : undefined;
                  return (
                    <TableRow key={menu.id} hover>
                      <TableCell>{menu.code}</TableCell>
                      <TableCell>{displayMenuName(menu)}</TableCell>
                      <TableCell>{displayGroupName(menu)}</TableCell>
                      <TableCell>
                        {parent
                          ? translateNavLabel(locale, parent.code, parent.name)
                          : t('emptyDash')}
                      </TableCell>
                      <TableCell>{menu.path ?? t('emptyDash')}</TableCell>
                      <TableCell>{menu.icon ?? t('emptyDash')}</TableCell>
                      <TableCell>{menu.sortOrder}</TableCell>
                      <TableCell>
                        <Chip
                          size="small"
                          label={menu.isActive ? t('active') : t('inactive')}
                          color={menu.isActive ? 'success' : 'default'}
                        />
                      </TableCell>
                      <TableCell align="right">
                        <Stack
                          direction="row"
                          spacing={1}
                          sx={{ justifyContent: 'flex-end' }}
                        >
                          <Button
                            size="small"
                            onClick={() => setPermissionsMenu(menu)}
                          >
                            {t('permissionsTitle')}
                          </Button>
                          <Button size="small" onClick={() => openEdit(menu)}>
                            {t('edit')}
                          </Button>
                          <Button
                            size="small"
                            color="error"
                            onClick={() => setDeleteTarget(menu)}
                          >
                            {t('delete')}
                          </Button>
                        </Stack>
                      </TableCell>
                    </TableRow>
                  );
                })
              )}
            </TableBody>
          </Table>
        )}
      </Paper>

      {formState.open ? (
        <MenuFormDialog
          open
          mode={formState.mode}
          menu={editingMenu}
          functionGroups={groupsQuery.data ?? []}
          parentMenus={allMenusQuery.data ?? []}
          defaultFunctionGroupId={functionGroupFilter || undefined}
          isSubmitting={createMenu.isPending || updateMenu.isPending}
          errorMessage={formError}
          onClose={closeForm}
          onSubmit={handleSubmit}
        />
      ) : null}

      <MenuPermissionsDialog
        open={Boolean(permissionsMenu)}
        menu={permissionsMenu}
        onClose={() => setPermissionsMenu(null)}
      />

      <AppDialog
        open={Boolean(deleteTarget)}
        onClose={() => setDeleteTarget(null)}
        title={t('deleteMenuTitle')}
        actions={
          <>
            <Button
              onClick={() => setDeleteTarget(null)}
              disabled={deleteMenu.isPending}
            >
              {t('cancel')}
            </Button>
            <Button
              color="error"
              variant="contained"
              onClick={handleDelete}
              disabled={deleteMenu.isPending}
            >
              {t('delete')}
            </Button>
          </>
        }
      >
        <DialogContentText>
          {t('deleteMenuBody', {
            name: deleteTarget ? displayMenuName(deleteTarget) : '',
          })}
        </DialogContentText>
      </AppDialog>
    </Stack>
  );
}
