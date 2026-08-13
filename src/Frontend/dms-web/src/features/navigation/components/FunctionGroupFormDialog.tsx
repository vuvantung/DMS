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
import { useI18n } from '../../../i18n/useI18n';
import {
  createFunctionGroupFormSchema,
  type FunctionGroupFormValues,
} from '../schemas/navigation.schemas';
import type { FunctionGroup } from '../types/navigation.types';

type FunctionGroupFormDialogProps = {
  open: boolean;
  mode: 'create' | 'edit';
  functionGroup?: FunctionGroup | null;
  isSubmitting?: boolean;
  errorMessage?: string | null;
  onClose: () => void;
  onSubmit: (values: FunctionGroupFormValues) => void;
};

const emptyValues: FunctionGroupFormValues = {
  code: '',
  name: '',
  description: '',
  sortOrder: 0,
  isActive: true,
};

export function FunctionGroupFormDialog({
  open,
  mode,
  functionGroup,
  isSubmitting,
  errorMessage,
  onClose,
  onSubmit,
}: FunctionGroupFormDialogProps) {
  const { t } = useI18n();
  const schema = useMemo(() => createFunctionGroupFormSchema(t), [t]);
  const {
    register,
    control,
    handleSubmit,
    reset,
    formState: { errors },
  } = useForm<FunctionGroupFormValues>({
    resolver: zodResolver(schema),
    defaultValues: emptyValues,
  });

  useEffect(() => {
    if (!open) {
      return;
    }

    if (mode === 'edit' && functionGroup) {
      reset({
        code: functionGroup.code,
        name: functionGroup.name,
        description: functionGroup.description ?? '',
        sortOrder: functionGroup.sortOrder,
        isActive: functionGroup.isActive,
      });
      return;
    }

    reset(emptyValues);
  }, [open, mode, functionGroup, reset]);

  return (
    <AppDialog
      open={open}
      onClose={onClose}
      title={mode === 'create' ? t('addFunctionGroup') : t('editFunctionGroup')}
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
        <TextField
          label={t('sortOrder')}
          type="number"
          fullWidth
          error={Boolean(errors.sortOrder)}
          helperText={errors.sortOrder?.message}
          {...register('sortOrder', { valueAsNumber: true })}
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
