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
import { useState } from 'react';
import { AppDialog } from '../../../components/dialogs/AppDialog';
import { useCompanyScopeFilter } from '../../../hooks/useCompanyScopeFilter';
import { useI18n } from '../../../i18n/useI18n';
import { RoleFormDialog } from '../components/RoleFormDialog';
import { RolePermissionsDialog } from '../components/RolePermissionsDialog';
import {
  useCreateRole,
  useDeleteRole,
  useRoles,
  useUpdateRole,
} from '../hooks/useRoles';
import type { RoleFormValues } from '../schemas/role.schemas';
import type { Role } from '../types/role.types';

type FormMode = { open: false } | { open: true; mode: 'create' | 'edit' };

export function RolesPage() {
  const { t } = useI18n();
  const {
    isSystemAdmin,
    companyFilter,
    setCompanyFilter,
    companiesQuery,
    apiCompanyId,
  } = useCompanyScopeFilter();
  const [formState, setFormState] = useState<FormMode>({ open: false });
  const [editingRole, setEditingRole] = useState<Role | null>(null);
  const [permissionsRole, setPermissionsRole] = useState<Role | null>(null);
  const [formError, setFormError] = useState<string | null>(null);
  const [deleteTarget, setDeleteTarget] = useState<Role | null>(null);

  const rolesQuery = useRoles(apiCompanyId);
  const createRole = useCreateRole();
  const updateRole = useUpdateRole();
  const deleteRole = useDeleteRole();

  const companyNameById = (companiesQuery.data ?? []).reduce<
    Record<string, string>
  >((acc, company) => {
    acc[company.id] = company.name;
    return acc;
  }, {});

  const openCreate = () => {
    setEditingRole(null);
    setFormError(null);
    setFormState({ open: true, mode: 'create' });
  };

  const openEdit = (role: Role) => {
    setEditingRole(role);
    setFormError(null);
    setFormState({ open: true, mode: 'edit' });
  };

  const closeForm = () => {
    setFormState({ open: false });
    setEditingRole(null);
    setFormError(null);
  };

  const handleSubmit = async (values: RoleFormValues) => {
    if (!formState.open) {
      return;
    }

    setFormError(null);

    try {
      if (formState.mode === 'create') {
        await createRole.mutateAsync({
          companyId: values.companyId,
          code: values.code,
          name: values.name,
          description: values.description.trim()
            ? values.description.trim()
            : undefined,
          isActive: values.isActive,
        });
      } else if (editingRole) {
        await updateRole.mutateAsync({
          id: editingRole.id,
          payload: {
            code: values.code,
            name: values.name,
            description: values.description.trim()
              ? values.description.trim()
              : undefined,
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
      await deleteRole.mutateAsync(deleteTarget.id);
      setDeleteTarget(null);
    } catch (error) {
      setFormError((error as Error).message);
      setDeleteTarget(null);
    }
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
          {t('rolesTitle')}
        </Typography>
        <Button variant="contained" onClick={openCreate}>
          {t('addRole')}
        </Button>
      </Stack>

      {formError && !formState.open ? (
        <Alert severity="error" onClose={() => setFormError(null)}>
          {formError}
        </Alert>
      ) : null}

      <FormControl sx={{ maxWidth: 320 }}>
        <InputLabel id="roles-company-filter-label">
          {t('filterByCompany')}
        </InputLabel>
        <Select
          labelId="roles-company-filter-label"
          label={t('filterByCompany')}
          value={companyFilter}
          disabled={!isSystemAdmin}
          onChange={(event) => setCompanyFilter(event.target.value)}
        >
          {isSystemAdmin ? (
            <MenuItem value="">{t('allCompanies')}</MenuItem>
          ) : null}
          {(companiesQuery.data ?? []).map((company) => (
            <MenuItem key={company.id} value={company.id}>
              {company.name}
            </MenuItem>
          ))}
        </Select>
      </FormControl>

      <Paper variant="outlined">
        {rolesQuery.isLoading ? (
          <Box sx={{ p: 3 }}>
            <Typography color="text.secondary">{t('loadingRoles')}</Typography>
          </Box>
        ) : rolesQuery.error ? (
          <Box sx={{ p: 3 }}>
            <Typography color="error">
              {(rolesQuery.error as Error).message}
            </Typography>
          </Box>
        ) : (
          <Table size="small">
            <TableHead>
              <TableRow>
                <TableCell>{t('code')}</TableCell>
                <TableCell>{t('name')}</TableCell>
                <TableCell>{t('company')}</TableCell>
                <TableCell>{t('description')}</TableCell>
                <TableCell>{t('status')}</TableCell>
                <TableCell align="right">{t('actions')}</TableCell>
              </TableRow>
            </TableHead>
            <TableBody>
              {(rolesQuery.data ?? []).length === 0 ? (
                <TableRow>
                  <TableCell colSpan={6}>
                    <Typography color="text.secondary" sx={{ py: 2 }}>
                      {t('noRoles')}
                    </Typography>
                  </TableCell>
                </TableRow>
              ) : (
                (rolesQuery.data ?? []).map((role) => (
                  <TableRow key={role.id} hover>
                    <TableCell>{role.code}</TableCell>
                    <TableCell>{role.name}</TableCell>
                    <TableCell>
                      {role.companyName ??
                        companyNameById[role.companyId] ??
                        t('emptyDash')}
                    </TableCell>
                    <TableCell>{role.description ?? t('emptyDash')}</TableCell>
                    <TableCell>
                      <Chip
                        size="small"
                        label={role.isActive ? t('active') : t('inactive')}
                        color={role.isActive ? 'success' : 'default'}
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
                          onClick={() => setPermissionsRole(role)}
                        >
                          {t('permissionsTitle')}
                        </Button>
                        <Button size="small" onClick={() => openEdit(role)}>
                          {t('edit')}
                        </Button>
                        <Button
                          size="small"
                          color="error"
                          onClick={() => setDeleteTarget(role)}
                        >
                          {t('delete')}
                        </Button>
                      </Stack>
                    </TableCell>
                  </TableRow>
                ))
              )}
            </TableBody>
          </Table>
        )}
      </Paper>

      {formState.open ? (
        <RoleFormDialog
          open
          mode={formState.mode}
          role={editingRole}
          defaultCompanyId={companyFilter || undefined}
          isSubmitting={createRole.isPending || updateRole.isPending}
          errorMessage={formError}
          onClose={closeForm}
          onSubmit={handleSubmit}
        />
      ) : null}

      <RolePermissionsDialog
        open={Boolean(permissionsRole)}
        role={permissionsRole}
        onClose={() => setPermissionsRole(null)}
      />

      <AppDialog
        open={Boolean(deleteTarget)}
        onClose={() => setDeleteTarget(null)}
        title={t('deleteRoleTitle')}
        actions={
          <>
            <Button
              onClick={() => setDeleteTarget(null)}
              disabled={deleteRole.isPending}
            >
              {t('cancel')}
            </Button>
            <Button
              color="error"
              variant="contained"
              onClick={handleDelete}
              disabled={deleteRole.isPending}
            >
              {t('delete')}
            </Button>
          </>
        }
      >
        <DialogContentText>
          {t('deleteRoleBody', { name: deleteTarget?.name ?? '' })}
        </DialogContentText>
      </AppDialog>
    </Stack>
  );
}
