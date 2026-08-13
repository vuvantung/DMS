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
import { translateNavLabel } from '../../../i18n/navLabels';
import { useI18n } from '../../../i18n/useI18n';
import {
  createMenuFormSchema,
  type MenuFormValues,
} from '../schemas/navigation.schemas';
import type { FunctionGroup, Menu } from '../types/navigation.types';

type MenuFormDialogProps = {
  open: boolean;
  mode: 'create' | 'edit';
  menu?: Menu | null;
  functionGroups: FunctionGroup[];
  parentMenus: Menu[];
  defaultFunctionGroupId?: string;
  isSubmitting?: boolean;
  errorMessage?: string | null;
  onClose: () => void;
  onSubmit: (values: MenuFormValues) => void;
};

const emptyValues: MenuFormValues = {
  functionGroupId: '',
  parentMenuId: '',
  code: '',
  name: '',
  path: '',
  icon: '',
  sortOrder: 0,
  isActive: true,
};

export function MenuFormDialog({
  open,
  mode,
  menu,
  functionGroups,
  parentMenus,
  defaultFunctionGroupId,
  isSubmitting,
  errorMessage,
  onClose,
  onSubmit,
}: MenuFormDialogProps) {
  const { t, locale } = useI18n();
  const schema = useMemo(() => createMenuFormSchema(t), [t]);
  const {
    register,
    control,
    handleSubmit,
    reset,
    watch,
    formState: { errors },
  } = useForm<MenuFormValues>({
    resolver: zodResolver(schema),
    defaultValues: emptyValues,
  });

  const selectedFunctionGroupId = watch('functionGroupId');

  const availableParents = parentMenus.filter(
    (item) =>
      item.functionGroupId === selectedFunctionGroupId &&
      item.id !== menu?.id,
  );

  useEffect(() => {
    if (!open) {
      return;
    }

    if (mode === 'edit' && menu) {
      reset({
        functionGroupId: menu.functionGroupId,
        parentMenuId: menu.parentMenuId ?? '',
        code: menu.code,
        name: menu.name,
        path: menu.path ?? '',
        icon: menu.icon ?? '',
        sortOrder: menu.sortOrder,
        isActive: menu.isActive,
      });
      return;
    }

    reset({
      ...emptyValues,
      functionGroupId: defaultFunctionGroupId ?? '',
    });
  }, [open, mode, menu, defaultFunctionGroupId, reset]);

  return (
    <AppDialog
      open={open}
      onClose={onClose}
      title={mode === 'create' ? t('addMenu') : t('editMenu')}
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
          name="functionGroupId"
          control={control}
          render={({ field }) => (
            <FormControl
              fullWidth
              error={Boolean(errors.functionGroupId)}
              disabled={mode === 'edit'}
            >
              <InputLabel id="menu-function-group-label">
                {t('functionGroup')}
              </InputLabel>
              <Select
                labelId="menu-function-group-label"
                label={t('functionGroup')}
                value={field.value}
                onChange={field.onChange}
              >
                {functionGroups.map((group) => (
                  <MenuItem key={group.id} value={group.id}>
                    {translateNavLabel(locale, group.code, group.name)}
                  </MenuItem>
                ))}
              </Select>
              {errors.functionGroupId ? (
                <FormHelperText>
                  {errors.functionGroupId.message}
                </FormHelperText>
              ) : null}
            </FormControl>
          )}
        />

        <Controller
          name="parentMenuId"
          control={control}
          render={({ field }) => (
            <FormControl
              fullWidth
              error={Boolean(errors.parentMenuId)}
            >
              <InputLabel id="menu-parent-label">{t('parentMenu')}</InputLabel>
              <Select
                labelId="menu-parent-label"
                label={t('parentMenu')}
                value={field.value ?? ''}
                onChange={field.onChange}
              >
                <MenuItem value="">{t('noneRoot')}</MenuItem>
                {availableParents.map((parent) => (
                  <MenuItem key={parent.id} value={parent.id}>
                    {translateNavLabel(locale, parent.code, parent.name)}
                  </MenuItem>
                ))}
              </Select>
              {errors.parentMenuId ? (
                <FormHelperText>
                  {errors.parentMenuId.message}
                </FormHelperText>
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
          label={t('path')}
          fullWidth
          placeholder="/users"
          error={Boolean(errors.path)}
          helperText={errors.path?.message}
          {...register('path')}
        />
        <TextField
          label={t('icon')}
          fullWidth
          placeholder="Home, People, Security…"
          error={Boolean(errors.icon)}
          helperText={errors.icon?.message}
          {...register('icon')}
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
