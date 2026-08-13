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
import { Controller, useForm } from 'react-hook-form';
import { AppDialog } from '../../../components/dialogs/AppDialog';
import { useI18n } from '../../../i18n/useI18n';
import { useCurrentUser } from '../../auth/hooks/useAuth';
import { useCompanies } from '../../organization/hooks/useCompanies';
import {
  createRoleFormSchema,
  type RoleFormValues,
} from '../schemas/role.schemas';
import type { Role } from '../types/role.types';

type RoleFormDialogProps = {
  open: boolean;
  mode: 'create' | 'edit';
  role?: Role | null;
  defaultCompanyId?: string;
  isSubmitting?: boolean;
  errorMessage?: string | null;
  onClose: () => void;
  onSubmit: (values: RoleFormValues) => void;
};

const emptyValues: RoleFormValues = {
  companyId: '',
  code: '',
  name: '',
  description: '',
  isActive: true,
};

export function RoleFormDialog({
  open,
  mode,
  role,
  defaultCompanyId,
  isSubmitting,
  errorMessage,
  onClose,
  onSubmit,
}: RoleFormDialogProps) {
  const { t } = useI18n();
  const currentUser = useCurrentUser();
  const isSystemAdmin = currentUser.data?.isSystemAdmin === true;
  const lockedCompanyId = currentUser.data?.companyId;
  const schema = useMemo(() => createRoleFormSchema(t), [t]);
  const {
    register,
    control,
    handleSubmit,
    reset,
    formState: { errors },
  } = useForm<RoleFormValues>({
    resolver: zodResolver(schema),
    defaultValues: emptyValues,
  });

  const companiesQuery = useCompanies();

  useEffect(() => {
    if (!open) {
      return;
    }

    if (mode === 'edit' && role) {
      reset({
        companyId: role.companyId,
        code: role.code,
        name: role.name,
        description: role.description ?? '',
        isActive: role.isActive,
      });
      return;
    }

    const companyId =
      defaultCompanyId ||
      (!isSystemAdmin && lockedCompanyId ? lockedCompanyId : '');

    reset({
      ...emptyValues,
      companyId,
    });
  }, [open, mode, role, defaultCompanyId, reset, isSystemAdmin, lockedCompanyId]);

  return (
    <AppDialog
      open={open}
      onClose={onClose}
      title={mode === 'create' ? t('addRole') : t('editRole')}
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

        <Controller
          name="companyId"
          control={control}
          render={({ field }) => (
            <FormControl
              fullWidth
              error={Boolean(errors.companyId)}
              disabled={mode === 'edit' || !isSystemAdmin}
            >
              <InputLabel id="role-company-label">{t('company')}</InputLabel>
              <Select
                labelId="role-company-label"
                label={t('company')}
                value={field.value}
                onChange={field.onChange}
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
          fullWidth
          autoFocus={mode === 'create'}
          error={Boolean(errors.code)}
          helperText={errors.code?.message}
          {...register('code')}
        />
        <TextField
          label={t('name')}
          fullWidth
          error={Boolean(errors.name)}
          helperText={errors.name?.message}
          {...register('name')}
        />
        <TextField
          label={t('description')}
          fullWidth
          multiline
          minRows={2}
          error={Boolean(errors.description)}
          helperText={errors.description?.message}
          {...register('description')}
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
      </Stack>
    </AppDialog>
  );
}
