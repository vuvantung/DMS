import {
  Alert,
  Box,
  Button,
  DialogContentText,
  Paper,
  Stack,
  Typography,
} from '@mui/material';
import { useMemo, useState } from 'react';
import { AppDialog } from '../../../components/dialogs/AppDialog';
import { OrgDetailPanel } from '../components/OrgDetailPanel';
import { OrgFormDialog } from '../components/OrgFormDialog';
import { OrgTree } from '../components/OrgTree';
import {
  useCreateBranch,
  useDeleteBranch,
  useUpdateBranch,
  useBranches,
} from '../hooks/useBranches';
import {
  useCompanies,
  useCreateCompany,
  useDeleteCompany,
  useUpdateCompany,
} from '../hooks/useCompanies';
import {
  useCreateDepartment,
  useDeleteDepartment,
  useDepartments,
  useUpdateDepartment,
} from '../hooks/useDepartments';
import type { OrgEntityFormValues } from '../schemas/organization.schemas';
import type {
  OrgNodeType,
  OrgSelection,
} from '../types/organization.types';
import { useI18n } from '../../../i18n/useI18n';
import type { MessageKey } from '../../../i18n/messages';
import { useCurrentUser } from '../../auth/hooks/useAuth';

type FormState =
  | { open: false }
  | {
      open: true;
      mode: 'create' | 'edit';
      entityType: OrgNodeType;
    };

const typeKey: Record<OrgNodeType, MessageKey> = {
  company: 'company',
  branch: 'branch',
  department: 'department',
};

export function OrganizationPage() {
  const { t } = useI18n();
  const currentUser = useCurrentUser();
  const isSystemAdmin = currentUser.data?.isSystemAdmin === true;
  const [selection, setSelection] = useState<OrgSelection | null>(null);
  const [formState, setFormState] = useState<FormState>({ open: false });
  const [formError, setFormError] = useState<string | null>(null);
  const [confirmDelete, setConfirmDelete] = useState(false);

  const companiesQuery = useCompanies();
  const branchesQuery = useBranches();
  const departmentsQuery = useDepartments();

  const createCompany = useCreateCompany();
  const updateCompany = useUpdateCompany();
  const deleteCompany = useDeleteCompany();

  const createBranch = useCreateBranch();
  const updateBranch = useUpdateBranch();
  const deleteBranch = useDeleteBranch();

  const createDepartment = useCreateDepartment();
  const updateDepartment = useUpdateDepartment();
  const deleteDepartment = useDeleteDepartment();

  const selectedEntity = useMemo(() => {
    if (!selection) {
      return null;
    }

    switch (selection.type) {
      case 'company':
        return companiesQuery.data?.find((item) => item.id === selection.id) ?? null;
      case 'branch':
        return branchesQuery.data?.find((item) => item.id === selection.id) ?? null;
      case 'department':
        return (
          departmentsQuery.data?.find((item) => item.id === selection.id) ?? null
        );
      default:
        return null;
    }
  }, [
    selection,
    companiesQuery.data,
    branchesQuery.data,
    departmentsQuery.data,
  ]);

  const canAddBranch = Boolean(
    selection &&
      (selection.type === 'company' ||
        selection.type === 'branch' ||
        selection.type === 'department') &&
      selection.companyId,
  );

  const canAddDepartment = Boolean(
    selection &&
      (selection.type === 'branch' || selection.type === 'department') &&
      selection.branchId,
  );

  const isSubmitting =
    createCompany.isPending ||
    updateCompany.isPending ||
    createBranch.isPending ||
    updateBranch.isPending ||
    createDepartment.isPending ||
    updateDepartment.isPending;

  const isDeleting =
    deleteCompany.isPending ||
    deleteBranch.isPending ||
    deleteDepartment.isPending;

  const openCreate = (entityType: OrgNodeType) => {
    setFormError(null);
    setFormState({ open: true, mode: 'create', entityType });
  };

  const openEdit = () => {
    if (!selection) {
      return;
    }
    setFormError(null);
    setFormState({ open: true, mode: 'edit', entityType: selection.type });
  };

  const closeForm = () => {
    setFormState({ open: false });
    setFormError(null);
  };

  const handleSubmit = async (values: OrgEntityFormValues) => {
    if (!formState.open) {
      return;
    }

    setFormError(null);

    try {
      const payload = {
        code: values.code,
        name: values.name,
        description: values.description.trim()
          ? values.description.trim()
          : undefined,
        isActive: values.isActive,
      };

      if (formState.mode === 'create') {
        switch (formState.entityType) {
          case 'company':
            await createCompany.mutateAsync(payload);
            break;
          case 'branch': {
            if (!selection?.companyId) {
              throw new Error(t('selectCompanyBeforeBranch'));
            }
            await createBranch.mutateAsync({
              ...payload,
              companyId: selection.companyId,
            });
            break;
          }
          case 'department': {
            if (!selection?.branchId) {
              throw new Error(t('selectBranchBeforeDepartment'));
            }
            await createDepartment.mutateAsync({
              ...payload,
              branchId: selection.branchId,
            });
            break;
          }
        }
      } else {
        if (!selection) {
          throw new Error('Nothing selected to edit.');
        }

        switch (formState.entityType) {
          case 'company':
            await updateCompany.mutateAsync({
              id: selection.id,
              payload,
            });
            break;
          case 'branch': {
            const branch = branchesQuery.data?.find(
              (item) => item.id === selection.id,
            );
            if (!branch) {
              throw new Error('Branch not found.');
            }
            await updateBranch.mutateAsync({
              id: selection.id,
              payload: {
                ...payload,
                companyId: branch.companyId,
                sortOrder: values.sortOrder ?? branch.sortOrder,
              },
            });
            break;
          }
          case 'department': {
            const department = departmentsQuery.data?.find(
              (item) => item.id === selection.id,
            );
            if (!department) {
              throw new Error('Department not found.');
            }
            await updateDepartment.mutateAsync({
              id: selection.id,
              payload: {
                ...payload,
                branchId: department.branchId,
                sortOrder: values.sortOrder ?? department.sortOrder,
              },
            });
            break;
          }
        }
      }

      closeForm();
    } catch (error) {
      setFormError((error as Error).message);
    }
  };

  const handleDelete = async () => {
    if (!selection) {
      return;
    }

    try {
      switch (selection.type) {
        case 'company':
          await deleteCompany.mutateAsync(selection.id);
          break;
        case 'branch':
          await deleteBranch.mutateAsync(selection.id);
          break;
        case 'department':
          await deleteDepartment.mutateAsync(selection.id);
          break;
      }

      setSelection(null);
      setConfirmDelete(false);
    } catch (error) {
      setFormError((error as Error).message);
      setConfirmDelete(false);
    }
  };

  return (
    <Stack spacing={2}>
      <Typography variant="h4" component="h1">
        {t('organization')}
      </Typography>

      {formError && !formState.open ? (
        <Alert severity="error" onClose={() => setFormError(null)}>
          {formError}
        </Alert>
      ) : null}

      <Stack
        direction="row"
        spacing={1}
        useFlexGap
        sx={{ flexWrap: 'wrap' }}
      >
        {isSystemAdmin ? (
          <Button variant="contained" onClick={() => openCreate('company')}>
            {t('addCompany')}
          </Button>
        ) : null}
        <Button
          variant={isSystemAdmin ? 'outlined' : 'contained'}
          disabled={!canAddBranch}
          onClick={() => openCreate('branch')}
        >
          {t('addBranch')}
        </Button>
        <Button
          variant="outlined"
          disabled={!canAddDepartment}
          onClick={() => openCreate('department')}
        >
          {t('addDepartment')}
        </Button>
      </Stack>

      <Box
        sx={{
          display: 'grid',
          gridTemplateColumns: { xs: '1fr', md: '1fr 1fr' },
          gap: 2,
          minHeight: 420,
        }}
      >
        <Paper variant="outlined" sx={{ overflow: 'auto' }}>
          <Box sx={{ px: 2, py: 1.5, borderBottom: 1, borderColor: 'divider' }}>
            <Typography variant="subtitle1">{t('hierarchy')}</Typography>
          </Box>
          <OrgTree selection={selection} onSelect={setSelection} />
        </Paper>

        <Paper variant="outlined">
          <Box sx={{ px: 2, py: 1.5, borderBottom: 1, borderColor: 'divider' }}>
            <Typography variant="subtitle1">{t('details')}</Typography>
          </Box>
          <OrgDetailPanel
            selection={selection}
            entity={selectedEntity}
            onEdit={openEdit}
            onDelete={() => setConfirmDelete(true)}
            isDeleting={isDeleting}
          />
        </Paper>
      </Box>

      {formState.open ? (
        <OrgFormDialog
          open
          mode={formState.mode}
          entityType={formState.entityType}
          initialValues={
            formState.mode === 'edit' && selectedEntity
              ? {
                  code: selectedEntity.code,
                  name: selectedEntity.name,
                  description: selectedEntity.description ?? '',
                  isActive: selectedEntity.isActive,
                  sortOrder:
                    'sortOrder' in selectedEntity
                      ? Number(selectedEntity.sortOrder)
                      : undefined,
                }
              : undefined
          }
          isSubmitting={isSubmitting}
          errorMessage={formError}
          onClose={closeForm}
          onSubmit={handleSubmit}
        />
      ) : null}

      <AppDialog
        open={confirmDelete}
        onClose={() => setConfirmDelete(false)}
        title={t('deleteConfirmTitle', {
          type: selection ? t(typeKey[selection.type]) : '',
        })}
        actions={
          <>
            <Button onClick={() => setConfirmDelete(false)} disabled={isDeleting}>
              {t('cancel')}
            </Button>
            <Button
              color="error"
              variant="contained"
              onClick={handleDelete}
              disabled={isDeleting}
            >
              {t('delete')}
            </Button>
          </>
        }
      >
        <DialogContentText>{t('deleteConfirmBody')}</DialogContentText>
      </AppDialog>
    </Stack>
  );
}
