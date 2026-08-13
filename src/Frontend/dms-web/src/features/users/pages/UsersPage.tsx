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
import { SetPasswordDialog } from '../components/SetPasswordDialog';
import { UserFormDialog } from '../components/UserFormDialog';
import { UserRolesDialog } from '../components/UserRolesDialog';
import {
  useCreateUser,
  useDeleteUser,
  useSetPassword,
  useUpdateUser,
  useUsers,
} from '../hooks/useUsers';
import type {
  SetPasswordFormValues,
  UserFormValues,
} from '../schemas/user.schemas';
import type { User } from '../types/user.types';

type FormMode = { open: false } | { open: true; mode: 'create' | 'edit' };

export function UsersPage() {
  const { t } = useI18n();
  const {
    isSystemAdmin,
    companyFilter,
    setCompanyFilter,
    companiesQuery,
    apiCompanyId,
  } = useCompanyScopeFilter();
  const [formState, setFormState] = useState<FormMode>({ open: false });
  const [editingUser, setEditingUser] = useState<User | null>(null);
  const [rolesUser, setRolesUser] = useState<User | null>(null);
  const [passwordUser, setPasswordUser] = useState<User | null>(null);
  const [formError, setFormError] = useState<string | null>(null);
  const [passwordError, setPasswordError] = useState<string | null>(null);
  const [deleteTarget, setDeleteTarget] = useState<User | null>(null);

  const usersQuery = useUsers(apiCompanyId);
  const createUser = useCreateUser();
  const updateUser = useUpdateUser();
  const deleteUser = useDeleteUser();
  const setPassword = useSetPassword();

  const openCreate = () => {
    setEditingUser(null);
    setFormError(null);
    setFormState({ open: true, mode: 'create' });
  };

  const openEdit = (user: User) => {
    setEditingUser(user);
    setFormError(null);
    setFormState({ open: true, mode: 'edit' });
  };

  const closeForm = () => {
    setFormState({ open: false });
    setEditingUser(null);
    setFormError(null);
  };

  const handleSubmit = async (values: UserFormValues) => {
    if (!formState.open) {
      return;
    }

    setFormError(null);

    try {
      if (formState.mode === 'create') {
        const password = values.password.trim();
        await createUser.mutateAsync({
          username: values.username,
          fullName: values.fullName,
          email: values.email.trim() ? values.email.trim() : undefined,
          phoneNumber: values.phoneNumber.trim()
            ? values.phoneNumber.trim()
            : undefined,
          companyId: values.companyId,
          branchId: values.branchId,
          departmentId: values.departmentId.trim()
            ? values.departmentId.trim()
            : null,
          positionId: values.positionId,
          isActive: values.isActive,
          password: password ? password : undefined,
        });
      } else if (editingUser) {
        await updateUser.mutateAsync({
          id: editingUser.id,
          payload: {
            username: values.username,
            fullName: values.fullName,
            email: values.email.trim() ? values.email.trim() : undefined,
            phoneNumber: values.phoneNumber.trim()
              ? values.phoneNumber.trim()
              : undefined,
            companyId: values.companyId,
            branchId: values.branchId,
            departmentId: values.departmentId.trim()
              ? values.departmentId.trim()
              : null,
            positionId: values.positionId,
            isActive: values.isActive,
            isLocked: values.isLocked,
          },
        });
      }

      closeForm();
    } catch (error) {
      setFormError((error as Error).message);
    }
  };

  const handleSetPassword = async (values: SetPasswordFormValues) => {
    if (!passwordUser) {
      return;
    }

    setPasswordError(null);

    try {
      await setPassword.mutateAsync({
        id: passwordUser.id,
        payload: { password: values.password },
      });
      setPasswordUser(null);
    } catch (error) {
      setPasswordError((error as Error).message);
    }
  };

  const handleDelete = async () => {
    if (!deleteTarget) {
      return;
    }

    try {
      await deleteUser.mutateAsync(deleteTarget.id);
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
          {t('usersTitle')}
        </Typography>
        <Button variant="contained" onClick={openCreate}>
          {t('addUser')}
        </Button>
      </Stack>

      {formError && !formState.open ? (
        <Alert severity="error" onClose={() => setFormError(null)}>
          {formError}
        </Alert>
      ) : null}

      <FormControl sx={{ maxWidth: 320 }}>
        <InputLabel id="users-company-filter-label">
          {t('filterByCompany')}
        </InputLabel>
        <Select
          labelId="users-company-filter-label"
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
        {usersQuery.isLoading ? (
          <Box sx={{ p: 3 }}>
            <Typography color="text.secondary">{t('loadingUsers')}</Typography>
          </Box>
        ) : usersQuery.error ? (
          <Box sx={{ p: 3 }}>
            <Typography color="error">
              {(usersQuery.error as Error).message}
            </Typography>
          </Box>
        ) : (
          <Table size="small">
            <TableHead>
              <TableRow>
                <TableCell>{t('username')}</TableCell>
                <TableCell>{t('fullName')}</TableCell>
                <TableCell>{t('company')}</TableCell>
                <TableCell>{t('branch')}</TableCell>
                <TableCell>{t('department')}</TableCell>
                <TableCell>{t('position')}</TableCell>
                <TableCell>{t('status')}</TableCell>
                <TableCell align="right">{t('actions')}</TableCell>
              </TableRow>
            </TableHead>
            <TableBody>
              {(usersQuery.data ?? []).length === 0 ? (
                <TableRow>
                  <TableCell colSpan={8}>
                    <Typography color="text.secondary" sx={{ py: 2 }}>
                      {t('noUsers')}
                    </Typography>
                  </TableCell>
                </TableRow>
              ) : (
                (usersQuery.data ?? []).map((user) => (
                  <TableRow key={user.id} hover>
                    <TableCell>{user.username}</TableCell>
                    <TableCell>{user.fullName}</TableCell>
                    <TableCell>{user.companyName ?? t('emptyDash')}</TableCell>
                    <TableCell>{user.branchName ?? t('emptyDash')}</TableCell>
                    <TableCell>
                      {user.departmentName ?? t('emptyDash')}
                    </TableCell>
                    <TableCell>{user.positionName ?? t('emptyDash')}</TableCell>
                    <TableCell>
                      <Stack direction="row" spacing={0.5}>
                        <Chip
                          size="small"
                          label={user.isActive ? t('active') : t('inactive')}
                          color={user.isActive ? 'success' : 'default'}
                        />
                        {user.isLocked ? (
                          <Chip
                            size="small"
                            label={t('locked')}
                            color="warning"
                          />
                        ) : null}
                      </Stack>
                    </TableCell>
                    <TableCell align="right">
                      <Stack
                        direction="row"
                        spacing={1}
                        sx={{ justifyContent: 'flex-end', flexWrap: 'wrap' }}
                      >
                        <Button
                          size="small"
                          onClick={() => setRolesUser(user)}
                        >
                          {t('rolesTitle')}
                        </Button>
                        <Button
                          size="small"
                          onClick={() => {
                            setPasswordError(null);
                            setPasswordUser(user);
                          }}
                        >
                          {t('setPassword')}
                        </Button>
                        <Button size="small" onClick={() => openEdit(user)}>
                          {t('edit')}
                        </Button>
                        <Button
                          size="small"
                          color="error"
                          onClick={() => setDeleteTarget(user)}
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
        <UserFormDialog
          open
          mode={formState.mode}
          user={editingUser}
          isSubmitting={createUser.isPending || updateUser.isPending}
          errorMessage={formError}
          onClose={closeForm}
          onSubmit={handleSubmit}
        />
      ) : null}

      <UserRolesDialog
        open={Boolean(rolesUser)}
        user={rolesUser}
        onClose={() => setRolesUser(null)}
      />

      <SetPasswordDialog
        open={Boolean(passwordUser)}
        user={passwordUser}
        isSubmitting={setPassword.isPending}
        errorMessage={passwordError}
        onClose={() => {
          setPasswordUser(null);
          setPasswordError(null);
        }}
        onSubmit={handleSetPassword}
      />

      <AppDialog
        open={Boolean(deleteTarget)}
        onClose={() => setDeleteTarget(null)}
        title={t('deleteUserTitle')}
        actions={
          <>
            <Button
              onClick={() => setDeleteTarget(null)}
              disabled={deleteUser.isPending}
            >
              {t('cancel')}
            </Button>
            <Button
              color="error"
              variant="contained"
              onClick={handleDelete}
              disabled={deleteUser.isPending}
            >
              {t('delete')}
            </Button>
          </>
        }
      >
        <DialogContentText>
          {t('deleteUserBody', { name: deleteTarget?.username ?? '' })}
        </DialogContentText>
      </AppDialog>
    </Stack>
  );
}
