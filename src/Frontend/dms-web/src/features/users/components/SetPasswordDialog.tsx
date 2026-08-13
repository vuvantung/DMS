import { zodResolver } from '@hookform/resolvers/zod';
import {
  Alert,
  Button,
  Stack,
  TextField,
} from '@mui/material';
import { useEffect, useMemo } from 'react';
import { useForm } from 'react-hook-form';
import { AppDialog } from '../../../components/dialogs/AppDialog';
import { useI18n } from '../../../i18n/useI18n';
import {
  createSetPasswordSchema,
  type SetPasswordFormValues,
} from '../schemas/user.schemas';
import type { User } from '../types/user.types';

type SetPasswordDialogProps = {
  open: boolean;
  user: User | null;
  isSubmitting?: boolean;
  errorMessage?: string | null;
  onClose: () => void;
  onSubmit: (values: SetPasswordFormValues) => void;
};

export function SetPasswordDialog({
  open,
  user,
  isSubmitting,
  errorMessage,
  onClose,
  onSubmit,
}: SetPasswordDialogProps) {
  const { t } = useI18n();
  const schema = useMemo(() => createSetPasswordSchema(t), [t]);
  const {
    register,
    handleSubmit,
    reset,
    formState: { errors },
  } = useForm<SetPasswordFormValues>({
    resolver: zodResolver(schema),
    defaultValues: { password: '' },
  });

  useEffect(() => {
    if (open) {
      reset({ password: '' });
    }
  }, [open, user, reset]);

  return (
    <AppDialog
      open={open}
      onClose={onClose}
      title={t('setPassword')}
      maxWidth="xs"
      component="form"
      onSubmit={handleSubmit(onSubmit)}
      noValidate
      actions={
        <>
          <Button onClick={onClose} disabled={isSubmitting}>
            {t('cancel')}
          </Button>
          <Button type="submit" variant="contained" disabled={isSubmitting}>
            {t('save')}
          </Button>
        </>
      }
    >
      <Stack spacing={2} sx={{ pt: 1 }}>
        {errorMessage ? <Alert severity="error">{errorMessage}</Alert> : null}
        <Alert severity="info">
          {t('setPassword')} — {user?.fullName ?? user?.username ?? t('user')}
        </Alert>
        <TextField
          label={t('newPassword')}
          type="password"
          fullWidth
          autoFocus
          autoComplete="new-password"
          error={Boolean(errors.password)}
          helperText={errors.password?.message}
          {...register('password')}
        />
      </Stack>
    </AppDialog>
  );
}
