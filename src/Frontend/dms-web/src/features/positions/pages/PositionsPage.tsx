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
import { useCompanyScopeFilter } from '../../../hooks/useCompanyScopeFilter';
import { useI18n } from '../../../i18n/useI18n';
import { useBranches } from '../../organization/hooks/useBranches';
import { useDepartments } from '../../organization/hooks/useDepartments';
import { PositionFormDialog } from '../components/PositionFormDialog';
import {
  useCreatePosition,
  useDeletePosition,
  usePositions,
  useUpdatePosition,
} from '../hooks/usePositions';
import type { PositionFormValues } from '../schemas/position.schemas';
import type { Position } from '../types/position.types';

type FormMode = { open: false } | { open: true; mode: 'create' | 'edit' };

export function PositionsPage() {
  const { t } = useI18n();
  const {
    isSystemAdmin,
    companyFilter,
    setCompanyFilter,
    companiesQuery,
    apiCompanyId,
  } = useCompanyScopeFilter();
  const [formState, setFormState] = useState<FormMode>({ open: false });
  const [editingPosition, setEditingPosition] = useState<Position | null>(null);
  const [formError, setFormError] = useState<string | null>(null);
  const [deleteTarget, setDeleteTarget] = useState<Position | null>(null);

  const branchesQuery = useBranches();
  const departmentsQuery = useDepartments();
  const positionsQuery = usePositions(
    apiCompanyId ? { companyId: apiCompanyId } : undefined,
  );
  const createPosition = useCreatePosition();
  const updatePosition = useUpdatePosition();
  const deletePosition = useDeletePosition();

  const companyNameById = useMemo(() => {
    const map: Record<string, string> = {};
    for (const company of companiesQuery.data ?? []) {
      map[company.id] = company.name;
    }
    return map;
  }, [companiesQuery.data]);

  const branchNameById = useMemo(() => {
    const map: Record<string, string> = {};
    for (const branch of branchesQuery.data ?? []) {
      map[branch.id] = branch.name;
    }
    return map;
  }, [branchesQuery.data]);

  const departmentNameById = useMemo(() => {
    const map: Record<string, string> = {};
    for (const department of departmentsQuery.data ?? []) {
      map[department.id] = department.name;
    }
    return map;
  }, [departmentsQuery.data]);

  const openCreate = () => {
    setEditingPosition(null);
    setFormError(null);
    setFormState({ open: true, mode: 'create' });
  };

  const openEdit = (position: Position) => {
    setEditingPosition(position);
    setFormError(null);
    setFormState({ open: true, mode: 'edit' });
  };

  const closeForm = () => {
    setFormState({ open: false });
    setEditingPosition(null);
    setFormError(null);
  };

  const handleSubmit = async (values: PositionFormValues) => {
    if (!formState.open) {
      return;
    }

    setFormError(null);

    try {
      const payload = {
        companyId: values.companyId,
        code: values.code,
        name: values.name,
        description: values.description.trim()
          ? values.description.trim()
          : undefined,
        isActive: values.isActive,
        branchIds: values.branchIds,
        departmentIds: values.departmentIds,
      };

      if (formState.mode === 'create') {
        await createPosition.mutateAsync(payload);
      } else if (editingPosition) {
        await updatePosition.mutateAsync({
          id: editingPosition.id,
          payload: {
            ...payload,
            sortOrder: values.sortOrder ?? editingPosition.sortOrder,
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
      await deletePosition.mutateAsync(deleteTarget.id);
      setDeleteTarget(null);
    } catch (error) {
      setFormError((error as Error).message);
      setDeleteTarget(null);
    }
  };

  const formatMappings = (ids: string[], names: Record<string, string>) => {
    if (ids.length === 0) {
      return t('emptyDash');
    }
    return ids.map((id) => names[id] ?? id).join(', ');
  };

  return (
    <Stack spacing={2}>
      <Typography variant="h4" component="h1">
        {t('positionsTitle')}
      </Typography>

      {formError && !formState.open ? (
        <Alert severity="error" onClose={() => setFormError(null)}>
          {formError}
        </Alert>
      ) : null}

      <Stack
        direction={{ xs: 'column', sm: 'row' }}
        spacing={1}
        sx={{ alignItems: { sm: 'center' } }}
      >
        <FormControl sx={{ minWidth: 220 }} size="small">
          <InputLabel id="position-company-filter-label">
            {t('filterByCompany')}
          </InputLabel>
          <Select
            labelId="position-company-filter-label"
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
        <Box sx={{ flex: 1 }} />
        <Button variant="contained" onClick={openCreate}>
          {t('addPosition')}
        </Button>
      </Stack>

      <Paper variant="outlined">
        {positionsQuery.isLoading ? (
          <Box sx={{ p: 3 }}>
            <Typography color="text.secondary">{t('loadingPositions')}</Typography>
          </Box>
        ) : positionsQuery.error ? (
          <Box sx={{ p: 3 }}>
            <Alert severity="error">{(positionsQuery.error as Error).message}</Alert>
          </Box>
        ) : (positionsQuery.data ?? []).length === 0 ? (
          <Box sx={{ p: 3 }}>
            <Typography color="text.secondary">{t('noPositions')}</Typography>
          </Box>
        ) : (
          <Table size="small">
            <TableHead>
              <TableRow>
                <TableCell>{t('code')}</TableCell>
                <TableCell>{t('name')}</TableCell>
                <TableCell>{t('company')}</TableCell>
                <TableCell>{t('branch')}</TableCell>
                <TableCell>{t('department')}</TableCell>
                <TableCell>{t('status')}</TableCell>
                <TableCell align="right">{t('actions')}</TableCell>
              </TableRow>
            </TableHead>
            <TableBody>
              {(positionsQuery.data ?? []).map((position) => (
                <TableRow key={position.id} hover>
                  <TableCell>{position.code}</TableCell>
                  <TableCell>{position.name}</TableCell>
                  <TableCell>
                    {companyNameById[position.companyId] ?? t('emptyDash')}
                  </TableCell>
                  <TableCell>
                    {formatMappings(position.branchIds, branchNameById)}
                  </TableCell>
                  <TableCell>
                    {formatMappings(position.departmentIds, departmentNameById)}
                  </TableCell>
                  <TableCell>
                    <Chip
                      size="small"
                      label={position.isActive ? t('active') : t('inactive')}
                      color={position.isActive ? 'success' : 'default'}
                    />
                  </TableCell>
                  <TableCell align="right">
                    <Stack
                      direction="row"
                      spacing={1}
                      sx={{ justifyContent: 'flex-end' }}
                    >
                      <Button size="small" onClick={() => openEdit(position)}>
                        {t('edit')}
                      </Button>
                      <Button
                        size="small"
                        color="error"
                        onClick={() => setDeleteTarget(position)}
                      >
                        {t('delete')}
                      </Button>
                    </Stack>
                  </TableCell>
                </TableRow>
              ))}
            </TableBody>
          </Table>
        )}
      </Paper>

      {formState.open ? (
        <PositionFormDialog
          open
          mode={formState.mode}
          position={editingPosition}
          defaultCompanyId={companyFilter || undefined}
          isSubmitting={createPosition.isPending || updatePosition.isPending}
          errorMessage={formError}
          onClose={closeForm}
          onSubmit={handleSubmit}
        />
      ) : null}

      <AppDialog
        open={Boolean(deleteTarget)}
        onClose={() => setDeleteTarget(null)}
        title={t('deletePositionTitle')}
        actions={
          <>
            <Button
              onClick={() => setDeleteTarget(null)}
              disabled={deletePosition.isPending}
            >
              {t('cancel')}
            </Button>
            <Button
              color="error"
              variant="contained"
              onClick={handleDelete}
              disabled={deletePosition.isPending}
            >
              {t('delete')}
            </Button>
          </>
        }
      >
        <DialogContentText>
          {t('deletePositionBody', { name: deleteTarget?.name ?? '' })}
        </DialogContentText>
      </AppDialog>
    </Stack>
  );
}
