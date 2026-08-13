import {
  Alert,
  Box,
  Button,
  Chip,
  DialogContentText,
  Paper,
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
import {
  translateNavDescription,
  translateNavLabel,
} from '../../../i18n/navLabels';
import { useI18n } from '../../../i18n/useI18n';
import { FunctionGroupFormDialog } from '../components/FunctionGroupFormDialog';
import {
  useCreateFunctionGroup,
  useDeleteFunctionGroup,
  useFunctionGroups,
  useUpdateFunctionGroup,
} from '../hooks/useFunctionGroups';
import type { FunctionGroupFormValues } from '../schemas/navigation.schemas';
import type { FunctionGroup } from '../types/navigation.types';

type FormMode = { open: false } | { open: true; mode: 'create' | 'edit' };

export function FunctionGroupsPage() {
  const { t, locale } = useI18n();
  const [formState, setFormState] = useState<FormMode>({ open: false });
  const [editingGroup, setEditingGroup] = useState<FunctionGroup | null>(null);
  const [formError, setFormError] = useState<string | null>(null);
  const [deleteTarget, setDeleteTarget] = useState<FunctionGroup | null>(null);

  const groupsQuery = useFunctionGroups();
  const createGroup = useCreateFunctionGroup();
  const updateGroup = useUpdateFunctionGroup();
  const deleteGroup = useDeleteFunctionGroup();

  const openCreate = () => {
    setEditingGroup(null);
    setFormError(null);
    setFormState({ open: true, mode: 'create' });
  };

  const openEdit = (group: FunctionGroup) => {
    setEditingGroup(group);
    setFormError(null);
    setFormState({ open: true, mode: 'edit' });
  };

  const closeForm = () => {
    setFormState({ open: false });
    setEditingGroup(null);
    setFormError(null);
  };

  const handleSubmit = async (values: FunctionGroupFormValues) => {
    if (!formState.open) {
      return;
    }

    setFormError(null);

    const payload = {
      code: values.code,
      name: values.name,
      description: values.description.trim()
        ? values.description.trim()
        : undefined,
      sortOrder: values.sortOrder,
      isActive: values.isActive,
    };

    try {
      if (formState.mode === 'create') {
        await createGroup.mutateAsync(payload);
      } else if (editingGroup) {
        await updateGroup.mutateAsync({
          id: editingGroup.id,
          payload,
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
      await deleteGroup.mutateAsync(deleteTarget.id);
      setDeleteTarget(null);
    } catch (error) {
      setFormError((error as Error).message);
      setDeleteTarget(null);
    }
  };

  const displayName = (group: FunctionGroup) =>
    translateNavLabel(locale, group.code, group.name);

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
          {t('functionGroupsTitle')}
        </Typography>
        <Button variant="contained" onClick={openCreate}>
          {t('addFunctionGroup')}
        </Button>
      </Stack>

      {formError && !formState.open ? (
        <Alert severity="error" onClose={() => setFormError(null)}>
          {formError}
        </Alert>
      ) : null}

      <Paper variant="outlined">
        {groupsQuery.isLoading ? (
          <Box sx={{ p: 3 }}>
            <Typography color="text.secondary">
              {t('loadingFunctionGroups')}
            </Typography>
          </Box>
        ) : groupsQuery.error ? (
          <Box sx={{ p: 3 }}>
            <Typography color="error">
              {(groupsQuery.error as Error).message}
            </Typography>
          </Box>
        ) : (
          <Table size="small">
            <TableHead>
              <TableRow>
                <TableCell>{t('code')}</TableCell>
                <TableCell>{t('name')}</TableCell>
                <TableCell>{t('description')}</TableCell>
                <TableCell>{t('sort')}</TableCell>
                <TableCell>{t('status')}</TableCell>
                <TableCell align="right">{t('actions')}</TableCell>
              </TableRow>
            </TableHead>
            <TableBody>
              {(groupsQuery.data ?? []).length === 0 ? (
                <TableRow>
                  <TableCell colSpan={6}>
                    <Typography color="text.secondary" sx={{ py: 2 }}>
                      {t('noFunctionGroups')}
                    </Typography>
                  </TableCell>
                </TableRow>
              ) : (
                (groupsQuery.data ?? []).map((group) => (
                  <TableRow key={group.id} hover>
                    <TableCell>{group.code}</TableCell>
                    <TableCell>{displayName(group)}</TableCell>
                    <TableCell>
                      {translateNavDescription(
                        locale,
                        group.code,
                        group.description,
                      )}
                    </TableCell>
                    <TableCell>{group.sortOrder}</TableCell>
                    <TableCell>
                      <Chip
                        size="small"
                        label={group.isActive ? t('active') : t('inactive')}
                        color={group.isActive ? 'success' : 'default'}
                      />
                    </TableCell>
                    <TableCell align="right">
                      <Stack
                        direction="row"
                        spacing={1}
                        sx={{ justifyContent: 'flex-end' }}
                      >
                        <Button size="small" onClick={() => openEdit(group)}>
                          {t('edit')}
                        </Button>
                        <Button
                          size="small"
                          color="error"
                          onClick={() => setDeleteTarget(group)}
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
        <FunctionGroupFormDialog
          open
          mode={formState.mode}
          functionGroup={editingGroup}
          isSubmitting={createGroup.isPending || updateGroup.isPending}
          errorMessage={formError}
          onClose={closeForm}
          onSubmit={handleSubmit}
        />
      ) : null}

      <AppDialog
        open={Boolean(deleteTarget)}
        onClose={() => setDeleteTarget(null)}
        title={t('deleteFunctionGroupTitle')}
        actions={
          <>
            <Button
              onClick={() => setDeleteTarget(null)}
              disabled={deleteGroup.isPending}
            >
              {t('cancel')}
            </Button>
            <Button
              color="error"
              variant="contained"
              onClick={handleDelete}
              disabled={deleteGroup.isPending}
            >
              {t('delete')}
            </Button>
          </>
        }
      >
        <DialogContentText>
          {t('deleteFunctionGroupBody', {
            name: deleteTarget ? displayName(deleteTarget) : '',
          })}
        </DialogContentText>
      </AppDialog>
    </Stack>
  );
}
