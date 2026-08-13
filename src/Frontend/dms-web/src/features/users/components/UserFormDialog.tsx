import { zodResolver } from '@hookform/resolvers/zod';
import {
  Alert,
  Button,
  FormControl,
  FormControlLabel,
  FormHelperText,
  InputLabel,
  MenuItem,
  Select,
  Stack,
  Switch,
  TextField,
} from '@mui/material';
import { useEffect, useMemo } from 'react';
import { Controller, useForm, useWatch } from 'react-hook-form';
import { AppDialog } from '../../../components/dialogs/AppDialog';
import { useI18n } from '../../../i18n/useI18n';
import { useCurrentUser } from '../../auth/hooks/useAuth';
import { useBranches } from '../../organization/hooks/useBranches';
import { useCompanies } from '../../organization/hooks/useCompanies';
import { useDepartments } from '../../organization/hooks/useDepartments';
import { usePositions } from '../../positions/hooks/usePositions';
import {
  createUserFormSchema,
  type UserFormValues,
} from '../schemas/user.schemas';
import type { User } from '../types/user.types';

type UserFormDialogProps = {
  open: boolean;
  mode: 'create' | 'edit';
  user?: User | null;
  isSubmitting?: boolean;
  errorMessage?: string | null;
  onClose: () => void;
  onSubmit: (values: UserFormValues) => void;
};

const emptyValues: UserFormValues = {
  username: '',
  fullName: '',
  email: '',
  phoneNumber: '',
  companyId: '',
  branchId: '',
  departmentId: '',
  positionId: '',
  isActive: true,
  isLocked: false,
  password: '',
};

export function UserFormDialog({
  open,
  mode,
  user,
  isSubmitting,
  errorMessage,
  onClose,
  onSubmit,
}: UserFormDialogProps) {
  const { t } = useI18n();
  const currentUser = useCurrentUser();
  const isSystemAdmin = currentUser.data?.isSystemAdmin === true;
  const lockedCompanyId = currentUser.data?.companyId;
  const schema = useMemo(() => createUserFormSchema(t), [t]);
  const {
    register,
    control,
    handleSubmit,
    reset,
    setValue,
    formState: { errors },
  } = useForm<UserFormValues>({
    resolver: zodResolver(schema),
    defaultValues: emptyValues,
  });

  const companyId = useWatch({ control, name: 'companyId' });
  const branchId = useWatch({ control, name: 'branchId' });
  const departmentId = useWatch({ control, name: 'departmentId' });

  const companiesQuery = useCompanies();
  const branchesQuery = useBranches(companyId || undefined);
  const departmentsQuery = useDepartments(branchId || undefined);
  const positionsQuery = usePositions(
    branchId
      ? {
          companyId: companyId || undefined,
          branchId,
          departmentId: departmentId || undefined,
          forAssignment: true,
        }
      : undefined,
    Boolean(branchId),
  );

  const availablePositions = positionsQuery.data ?? [];

  useEffect(() => {
    if (!open) {
      return;
    }

    if (mode === 'edit' && user) {
      reset({
        username: user.username,
        fullName: user.fullName,
        email: user.email ?? '',
        phoneNumber: user.phoneNumber ?? '',
        companyId: user.companyId,
        branchId: user.branchId,
        departmentId: user.departmentId ?? '',
        positionId: user.positionId,
        isActive: user.isActive,
        isLocked: user.isLocked,
        password: '',
      });
      return;
    }

    reset({
      ...emptyValues,
      companyId: !isSystemAdmin && lockedCompanyId ? lockedCompanyId : '',
    });
  }, [open, mode, user, reset, isSystemAdmin, lockedCompanyId]);

  return (
    <AppDialog
      open={open}
      onClose={onClose}
      title={mode === 'create' ? t('addUser') : t('editUser')}
      maxWidth="sm"
      component="form"
      onSubmit={handleSubmit(onSubmit)}
      noValidate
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
      <Stack spacing={2} sx={{ pt: 1 }}>
        {errorMessage ? <Alert severity="error">{errorMessage}</Alert> : null}

        <TextField
          label={t('username')}
          fullWidth
          autoFocus={mode === 'create'}
          disabled={mode === 'edit'}
          error={Boolean(errors.username)}
          helperText={errors.username?.message}
          {...register('username')}
        />
        <TextField
          label={t('fullName')}
          fullWidth
          error={Boolean(errors.fullName)}
          helperText={errors.fullName?.message}
          {...register('fullName')}
        />
        <TextField
          label={t('email')}
          fullWidth
          error={Boolean(errors.email)}
          helperText={errors.email?.message}
          {...register('email')}
        />
        <TextField
          label={t('phoneNumber')}
          fullWidth
          error={Boolean(errors.phoneNumber)}
          helperText={errors.phoneNumber?.message}
          {...register('phoneNumber')}
        />

        {mode === 'create' ? (
          <TextField
            label={t('password')}
            type="password"
            fullWidth
            autoComplete="new-password"
            error={Boolean(errors.password)}
            helperText={
              errors.password?.message ??
              'Optional. Leave blank to set later.'
            }
            {...register('password')}
          />
        ) : null}

        <Controller
          name="companyId"
          control={control}
          render={({ field }) => (
            <FormControl fullWidth error={Boolean(errors.companyId)}>
              <InputLabel id="user-company-label">{t('company')}</InputLabel>
              <Select
                labelId="user-company-label"
                label={t('company')}
                value={field.value}
                disabled={!isSystemAdmin}
                onChange={(event) => {
                  field.onChange(event.target.value);
                  setValue('branchId', '');
                  setValue('departmentId', '');
                  setValue('positionId', '');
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

        <Controller
          name="branchId"
          control={control}
          render={({ field }) => (
            <FormControl
              fullWidth
              error={Boolean(errors.branchId)}
              disabled={!companyId}
            >
              <InputLabel id="user-branch-label">{t('branch')}</InputLabel>
              <Select
                labelId="user-branch-label"
                label={t('branch')}
                value={field.value}
                onChange={(event) => {
                  field.onChange(event.target.value);
                  setValue('departmentId', '');
                  setValue('positionId', '');
                }}
              >
                {(branchesQuery.data ?? []).map((branch) => (
                  <MenuItem key={branch.id} value={branch.id}>
                    {branch.name}
                  </MenuItem>
                ))}
              </Select>
              {errors.branchId ? (
                <FormHelperText>{errors.branchId.message}</FormHelperText>
              ) : null}
            </FormControl>
          )}
        />

        <Controller
          name="departmentId"
          control={control}
          render={({ field }) => (
            <FormControl
              fullWidth
              error={Boolean(errors.departmentId)}
              disabled={!branchId}
            >
              <InputLabel id="user-department-label">{t('department')}</InputLabel>
              <Select
                labelId="user-department-label"
                label={t('department')}
                value={field.value}
                onChange={(event) => {
                  field.onChange(event.target.value);
                  setValue('positionId', '');
                }}
              >
                <MenuItem value="">{t('emptyDash')}</MenuItem>
                {(departmentsQuery.data ?? []).map((department) => (
                  <MenuItem key={department.id} value={department.id}>
                    {department.name}
                  </MenuItem>
                ))}
              </Select>
              {errors.departmentId ? (
                <FormHelperText>
                  {errors.departmentId.message}
                </FormHelperText>
              ) : null}
            </FormControl>
          )}
        />

        <Controller
          name="positionId"
          control={control}
          render={({ field }) => (
            <FormControl
              fullWidth
              error={Boolean(errors.positionId)}
              disabled={!branchId}
            >
              <InputLabel id="user-position-label">{t('position')}</InputLabel>
              <Select
                labelId="user-position-label"
                label={t('position')}
                value={field.value}
                onChange={field.onChange}
              >
                {availablePositions.map((position) => (
                  <MenuItem key={position.id} value={position.id}>
                    {position.name}
                  </MenuItem>
                ))}
              </Select>
              {errors.positionId ? (
                <FormHelperText>{errors.positionId.message}</FormHelperText>
              ) : null}
            </FormControl>
          )}
        />

        <Controller
          name="isActive"
          control={control}
          render={({ field }) => (
            <FormControlLabel
              control={
                <Switch
                  checked={field.value}
                  onChange={(_, checked) => field.onChange(checked)}
                />
              }
              label={t('active')}
            />
          )}
        />

        {mode === 'edit' ? (
          <Controller
            name="isLocked"
            control={control}
            render={({ field }) => (
              <FormControlLabel
                control={
                  <Switch
                    checked={field.value}
                    onChange={(_, checked) => field.onChange(checked)}
                  />
                }
                label={t('locked')}
              />
            )}
          />
        ) : null}
      </Stack>
    </AppDialog>
  );
}
