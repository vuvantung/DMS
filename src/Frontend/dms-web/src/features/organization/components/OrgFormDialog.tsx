import { zodResolver } from '@hookform/resolvers/zod';
import {
  Alert,
  Button,
  FormControlLabel,
  Stack,
  Switch,
  TextField,
} from '@mui/material';
import { useEffect, useMemo } from 'react';
import { Controller, useForm } from 'react-hook-form';
import { AppDialog } from '../../../components/dialogs/AppDialog';
import type { MessageKey } from '../../../i18n/messages';
import { useI18n } from '../../../i18n/useI18n';
import {
  createOrgEntitySchema,
  type OrgEntityFormValues,
} from '../schemas/organization.schemas';
import type { OrgNodeType } from '../types/organization.types';

type OrgFormDialogProps = {
  open: boolean;
  mode: 'create' | 'edit';
  entityType: OrgNodeType;
  initialValues?: Partial<OrgEntityFormValues>;
  isSubmitting?: boolean;
  errorMessage?: string | null;
  onClose: () => void;
  onSubmit: (values: OrgEntityFormValues) => void;
};

const typeKey: Record<OrgNodeType, MessageKey> = {
  company: 'company',
  branch: 'branch',
  department: 'department',
};

export function OrgFormDialog({
  open,
  mode,
  entityType,
  initialValues,
  isSubmitting,
  errorMessage,
  onClose,
  onSubmit,
}: OrgFormDialogProps) {
  const { t } = useI18n();
  const showSortOrder = entityType !== 'company';
  const schema = useMemo(() => createOrgEntitySchema(t), [t]);

  const {
    register,
    control,
    handleSubmit,
    reset,
    formState: { errors },
  } = useForm<OrgEntityFormValues>({
    resolver: zodResolver(schema),
    defaultValues: {
      code: '',
      name: '',
      description: '',
      isActive: true,
      sortOrder: 1,
    },
  });

  useEffect(() => {
    if (!open) {
      return;
    }

    reset({
      code: initialValues?.code ?? '',
      name: initialValues?.name ?? '',
      description: initialValues?.description ?? '',
      isActive: initialValues?.isActive ?? true,
      sortOrder: initialValues?.sortOrder ?? 1,
    });
  }, [open, initialValues, reset]);

  const title = `${mode === 'create' ? t('add') : t('edit')} ${t(typeKey[entityType])}`;

  return (
    <AppDialog
      open={open}
      onClose={onClose}
      title={title}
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
          label={t('code')}
          fullWidth
          autoFocus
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
        {showSortOrder && mode === 'edit' ? (
          <TextField
            label={t('sortOrder')}
            type="number"
            fullWidth
            slotProps={{ htmlInput: { min: 1, step: 1 } }}
            error={Boolean(errors.sortOrder)}
            helperText={errors.sortOrder?.message ?? t('sortOrderHint')}
            {...register('sortOrder', { valueAsNumber: true })}
          />
        ) : null}
        {showSortOrder && mode === 'create' ? (
          <Alert severity="info">{t('sortOrderHint')}</Alert>
        ) : null}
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
