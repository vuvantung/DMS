import { zodResolver } from '@hookform/resolvers/zod';
import AccountTreeIcon from '@mui/icons-material/AccountTree';
import GroupsIcon from '@mui/icons-material/Groups';
import {
  Alert,
  Box,
  Button,
  Checkbox,
  FormControl,
  FormControlLabel,
  FormHelperText,
  InputLabel,
  MenuItem,
  Select,
  Stack,
  Switch,
  TextField,
  Typography,
} from '@mui/material';
import { useEffect, useMemo } from 'react';
import { Controller, useForm, useWatch } from 'react-hook-form';
import { AppDialog } from '../../../components/dialogs/AppDialog';
import { useI18n } from '../../../i18n/useI18n';
import { useCurrentUser } from '../../auth/hooks/useAuth';
import { useBranches } from '../../organization/hooks/useBranches';
import { useCompanies } from '../../organization/hooks/useCompanies';
import { useDepartments } from '../../organization/hooks/useDepartments';
import type { Branch, Department } from '../../organization/types/organization.types';
import {
  createPositionFormSchema,
  type PositionFormValues,
} from '../schemas/position.schemas';
import type { Position } from '../types/position.types';

type PositionFormDialogProps = {
  open: boolean;
  mode: 'create' | 'edit';
  position?: Position | null;
  defaultCompanyId?: string;
  isSubmitting?: boolean;
  errorMessage?: string | null;
  onClose: () => void;
  onSubmit: (values: PositionFormValues) => void;
};

const emptyValues: PositionFormValues = {
  companyId: '',
  code: '',
  name: '',
  description: '',
  isActive: true,
  sortOrder: 1,
  branchIds: [],
  departmentIds: [],
};

export function PositionFormDialog({
  open,
  mode,
  position,
  defaultCompanyId,
  isSubmitting,
  errorMessage,
  onClose,
  onSubmit,
}: PositionFormDialogProps) {
  const { t } = useI18n();
  const currentUser = useCurrentUser();
  const isSystemAdmin = currentUser.data?.isSystemAdmin === true;
  const lockedCompanyId = currentUser.data?.companyId;
  const schema = useMemo(() => createPositionFormSchema(t), [t]);
  const {
    register,
    control,
    handleSubmit,
    reset,
    setValue,
    formState: { errors },
  } = useForm<PositionFormValues>({
    resolver: zodResolver(schema),
    defaultValues: emptyValues,
  });

  const companyId = useWatch({ control, name: 'companyId' });
  const branchIds = useWatch({ control, name: 'branchIds' }) ?? [];
  const departmentIds = useWatch({ control, name: 'departmentIds' }) ?? [];

  const companiesQuery = useCompanies();
  const branchesQuery = useBranches(companyId || undefined);
  const departmentsQuery = useDepartments();

  const companyBranches = useMemo(() => {
    const list = [...(branchesQuery.data ?? [])];
    list.sort(
      (a, b) => a.sortOrder - b.sortOrder || a.code.localeCompare(b.code),
    );
    return list;
  }, [branchesQuery.data]);

  const departmentsByBranch = useMemo(() => {
    const branchIdSet = new Set(companyBranches.map((branch) => branch.id));
    const map = new Map<string, Department[]>();
    for (const department of departmentsQuery.data ?? []) {
      if (!branchIdSet.has(department.branchId)) {
        continue;
      }
      const list = map.get(department.branchId) ?? [];
      list.push(department);
      map.set(department.branchId, list);
    }
    for (const list of map.values()) {
      list.sort(
        (a, b) => a.sortOrder - b.sortOrder || a.code.localeCompare(b.code),
      );
    }
    return map;
  }, [companyBranches, departmentsQuery.data]);

  useEffect(() => {
    if (!open) {
      return;
    }

    if (mode === 'edit' && position) {
      reset({
        companyId: position.companyId,
        code: position.code,
        name: position.name,
        description: position.description ?? '',
        isActive: position.isActive,
        sortOrder: position.sortOrder,
        branchIds: position.branchIds,
        departmentIds: position.departmentIds,
      });
      return;
    }

    const companyIdValue =
      defaultCompanyId ||
      (!isSystemAdmin && lockedCompanyId ? lockedCompanyId : '');

    reset({
      ...emptyValues,
      companyId: companyIdValue,
    });
  }, [
    open,
    mode,
    position,
    defaultCompanyId,
    reset,
    isSystemAdmin,
    lockedCompanyId,
  ]);

  const toggleId = (
    field: 'branchIds' | 'departmentIds',
    id: string,
    checked: boolean,
  ) => {
    const current = field === 'branchIds' ? branchIds : departmentIds;
    const next = checked
      ? [...current, id]
      : current.filter((value) => value !== id);
    setValue(field, next, { shouldDirty: true, shouldValidate: true });
  };

  return (
    <AppDialog
      open={open}
      onClose={onClose}
      title={mode === 'create' ? t('addPosition') : t('editPosition')}
      maxWidth="md"
      component="form"
      onSubmit={handleSubmit(onSubmit)}
      noValidate
      paperSx={{
        height: { xs: '92vh', md: 'min(640px, 90vh)' },
        maxHeight: { xs: '92vh', md: 'min(640px, 90vh)' },
      }}
      actions={
        <>
          <Button onClick={onClose} disabled={isSubmitting}>
            {t('cancel')}
          </Button>
          <Button type="submit" variant="contained" disabled={isSubmitting}>
            {mode === 'create' ? t('create') : t('save')}
          </Button>
        </>
      }
    >
      {errorMessage ? (
        <Alert severity="error" sx={{ mb: 1.5 }}>
          {errorMessage}
        </Alert>
      ) : null}

      <Box
        sx={{
          display: 'grid',
          gap: 2,
          gridTemplateColumns: { xs: '1fr', md: '1fr 1fr' },
          alignItems: 'start',
        }}
      >
        <Box
          sx={{
            display: 'grid',
            gap: 1.5,
            gridTemplateColumns: { xs: '1fr', sm: '1fr 1fr' },
          }}
        >
          <Controller
            name="companyId"
            control={control}
            render={({ field }) => (
              <FormControl
                size="small"
                fullWidth
                error={Boolean(errors.companyId)}
                disabled={mode === 'edit' || !isSystemAdmin}
                sx={{ gridColumn: { sm: '1 / -1' } }}
              >
                <InputLabel id="position-company-label">
                  {t('company')}
                </InputLabel>
                <Select
                  labelId="position-company-label"
                  label={t('company')}
                  value={field.value}
                  onChange={(event) => {
                    field.onChange(event.target.value);
                    setValue('branchIds', []);
                    setValue('departmentIds', []);
                  }}
                >
                  {(companiesQuery.data ?? []).map((company) => (
                    <MenuItem key={company.id} value={company.id}>
                      {company.name}
                    </MenuItem>
                  ))}
                </Select>
                {errors.companyId ? (
                  <FormHelperText>{errors.companyId.message}</FormHelperText>
                ) : null}
              </FormControl>
            )}
          />

          <TextField
            label={t('code')}
            size="small"
            fullWidth
            autoFocus={mode === 'create'}
            error={Boolean(errors.code)}
            helperText={errors.code?.message}
            {...register('code')}
          />
          <TextField
            label={t('name')}
            size="small"
            fullWidth
            error={Boolean(errors.name)}
            helperText={errors.name?.message}
            {...register('name')}
          />

          {mode === 'edit' ? (
            <TextField
              label={t('sortOrder')}
              type="number"
              size="small"
              fullWidth
              error={Boolean(errors.sortOrder)}
              helperText={errors.sortOrder?.message ?? t('sortOrderHint')}
              {...register('sortOrder', { valueAsNumber: true })}
            />
          ) : null}

          <Box
            sx={{
              display: 'flex',
              alignItems: 'center',
              minHeight: 40,
              ...(mode === 'edit' ? {} : { gridColumn: { sm: '1 / -1' } }),
            }}
          >
            <Controller
              name="isActive"
              control={control}
              render={({ field }) => (
                <FormControlLabel
                  control={
                    <Switch
                      size="small"
                      checked={field.value}
                      onChange={(_, checked) => field.onChange(checked)}
                    />
                  }
                  label={t('active')}
                />
              )}
            />
          </Box>

          <TextField
            label={t('description')}
            size="small"
            fullWidth
            multiline
            minRows={2}
            maxRows={3}
            sx={{ gridColumn: { sm: '1 / -1' } }}
            error={Boolean(errors.description)}
            helperText={errors.description?.message}
            {...register('description')}
          />
        </Box>

        <Box
          sx={{
            minWidth: 0,
            display: 'flex',
            flexDirection: 'column',
            // Keep org tree within a fixed panel so only this area scrolls.
            maxHeight: { xs: 280, md: 360 },
            height: { xs: 280, md: 360 },
          }}
        >
          <Typography variant="subtitle2" sx={{ mb: 0.25, flexShrink: 0 }}>
            {t('positionOrgMappings')}
          </Typography>
          <Typography
            variant="caption"
            color="text.secondary"
            sx={{ mb: 1, display: 'block', lineHeight: 1.35, flexShrink: 0 }}
          >
            {t('positionOrgMappingsHint')}
          </Typography>

          <Box
            sx={{
              border: 1,
              borderColor: 'divider',
              borderRadius: 1,
              px: 1,
              py: 0.5,
              flex: 1,
              minHeight: 0,
              overflowY: 'auto',
              overflowX: 'hidden',
            }}
          >
            {!companyId ? (
              <Typography variant="body2" color="text.secondary" sx={{ p: 1 }}>
                {t('requiredCompany')}
              </Typography>
            ) : companyBranches.length === 0 ? (
              <Typography variant="body2" color="text.secondary" sx={{ p: 1 }}>
                {t('emptyDash')}
              </Typography>
            ) : (
              <Stack spacing={0.15}>
                {companyBranches.map((branch) => (
                  <OrgTreeBranchNode
                    key={branch.id}
                    branch={branch}
                    departments={departmentsByBranch.get(branch.id) ?? []}
                    branchChecked={branchIds.includes(branch.id)}
                    departmentIds={departmentIds}
                    disabled={!companyId}
                    onToggleBranch={(checked) =>
                      toggleId('branchIds', branch.id, checked)
                    }
                    onToggleDepartment={(departmentId, checked) =>
                      toggleId('departmentIds', departmentId, checked)
                    }
                  />
                ))}
              </Stack>
            )}
          </Box>
        </Box>
      </Box>
    </AppDialog>
  );
}

function OrgTreeBranchNode({
  branch,
  departments,
  branchChecked,
  departmentIds,
  disabled,
  onToggleBranch,
  onToggleDepartment,
}: {
  branch: Branch;
  departments: Department[];
  branchChecked: boolean;
  departmentIds: string[];
  disabled: boolean;
  onToggleBranch: (checked: boolean) => void;
  onToggleDepartment: (departmentId: string, checked: boolean) => void;
}) {
  return (
    <Box>
      <FormControlLabel
        sx={{
          mx: 0,
          my: 0,
          width: '100%',
          alignItems: 'center',
          gap: 0.25,
          '& .MuiCheckbox-root': { py: 0.35 },
          '& .MuiFormControlLabel-label': {
            display: 'inline-flex',
            alignItems: 'center',
            gap: 0.75,
            minWidth: 0,
          },
        }}
        control={
          <Checkbox
            size="small"
            checked={branchChecked}
            onChange={(_, checked) => onToggleBranch(checked)}
            disabled={disabled}
          />
        }
        label={
          <>
            <AccountTreeIcon sx={{ fontSize: 15, color: 'text.secondary' }} />
            <Typography variant="body2" noWrap>
              {branch.name}
            </Typography>
          </>
        }
      />
      {departments.length > 0 ? (
        <Stack sx={{ pl: 3 }} spacing={0}>
          {departments.map((department) => (
            <FormControlLabel
              key={department.id}
              sx={{
                mx: 0,
                my: 0,
                width: '100%',
                alignItems: 'center',
                gap: 0.25,
                '& .MuiCheckbox-root': { py: 0.25 },
                '& .MuiFormControlLabel-label': {
                  display: 'inline-flex',
                  alignItems: 'center',
                  gap: 0.75,
                  minWidth: 0,
                },
              }}
              control={
                <Checkbox
                  size="small"
                  checked={departmentIds.includes(department.id)}
                  onChange={(_, checked) =>
                    onToggleDepartment(department.id, checked)
                  }
                  disabled={disabled}
                />
              }
              label={
                <>
                  <GroupsIcon sx={{ fontSize: 15, color: 'text.secondary' }} />
                  <Typography variant="body2" noWrap>
                    {department.name}
                  </Typography>
                </>
              }
            />
          ))}
        </Stack>
      ) : null}
    </Box>
  );
}
