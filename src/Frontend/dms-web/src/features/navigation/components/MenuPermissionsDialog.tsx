import { zodResolver } from '@hookform/resolvers/zod';
import {
  Alert,
  Box,
  Button,
  FormControl,
  FormHelperText,
  InputLabel,
  MenuItem,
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
import { Controller, useForm } from 'react-hook-form';
import { AppDialog } from '../../../components/dialogs/AppDialog';
import { useI18n } from '../../../i18n/useI18n';
import { usePermissions } from '../../permissions/hooks/usePermissions';
import {
  useAssignMenuPermission,
  useMenuPermissions,
  useRemoveMenuPermission,
} from '../hooks/useMenuPermissions';
import {
  createAssignMenuPermissionSchema,
  type AssignMenuPermissionFormValues,
} from '../schemas/navigation.schemas';
import type { Menu } from '../types/navigation.types';

type MenuPermissionsDialogProps = {
  open: boolean;
  menu: Menu | null;
  onClose: () => void;
};

export function MenuPermissionsDialog({
  open,
  menu,
  onClose,
}: MenuPermissionsDialogProps) {
  const { t } = useI18n();
  const menuId = menu?.id ?? '';
  const [errorMessage, setErrorMessage] = useState<string | null>(null);
  const schema = useMemo(() => createAssignMenuPermissionSchema(t), [t]);

  const permissionsQuery = usePermissions();
  const menuPermissionsQuery = useMenuPermissions(open ? menu?.id : undefined);
  const assignPermission = useAssignMenuPermission(menuId);
  const removePermission = useRemoveMenuPermission(menuId);

  const {
    control,
    handleSubmit,
    reset,
    formState: { errors },
  } = useForm<AssignMenuPermissionFormValues>({
    resolver: zodResolver(schema),
    defaultValues: {
      permissionId: '',
    },
  });

  const assignedPermissionIds = useMemo(
    () =>
      new Set(
        (menuPermissionsQuery.data ?? []).map((mp) => mp.permissionId),
      ),
    [menuPermissionsQuery.data],
  );

  const availablePermissions = useMemo(
    () =>
      (permissionsQuery.data ?? []).filter(
        (permission) =>
          permission.isActive && !assignedPermissionIds.has(permission.id),
      ),
    [permissionsQuery.data, assignedPermissionIds],
  );

  const handleAssign = async (values: AssignMenuPermissionFormValues) => {
    setErrorMessage(null);
    try {
      await assignPermission.mutateAsync({
        permissionId: values.permissionId,
      });
      reset({ permissionId: '' });
    } catch (error) {
      setErrorMessage((error as Error).message);
    }
  };

  const handleRemove = async (menuPermissionId: string) => {
    setErrorMessage(null);
    try {
      await removePermission.mutateAsync(menuPermissionId);
    } catch (error) {
      setErrorMessage((error as Error).message);
    }
  };

  return (
    <AppDialog
      open={open}
      onClose={onClose}
      title={`Permissions — ${menu?.name ?? 'Menu'}`}
      maxWidth="md"
      actions={<Button onClick={onClose}>Close</Button>}
    >
      <Stack spacing={2} sx={{ pt: 1 }}>
        {errorMessage ? (
          <Alert severity="error" onClose={() => setErrorMessage(null)}>
            {errorMessage}
          </Alert>
        ) : null}

        <Box
          component="form"
          onSubmit={handleSubmit(handleAssign)}
          noValidate
        >
          <Stack
            direction={{ xs: 'column', sm: 'row' }}
            spacing={2}
            sx={{ alignItems: { sm: 'flex-start' } }}
          >
            <Controller
              name="permissionId"
              control={control}
              render={({ field }) => (
                <FormControl
                  fullWidth
                  error={Boolean(errors.permissionId)}
                  sx={{ flex: 1 }}
                >
                  <InputLabel id="assign-menu-permission-label">
                    Permission
                  </InputLabel>
                  <Select
                    labelId="assign-menu-permission-label"
                    label="Permission"
                    value={field.value}
                    onChange={field.onChange}
                  >
                    {availablePermissions.map((permission) => (
                      <MenuItem key={permission.id} value={permission.id}>
                        {permission.code} — {permission.name}
                      </MenuItem>
                    ))}
                  </Select>
                  {errors.permissionId ? (
                    <FormHelperText>
                      {errors.permissionId.message}
                    </FormHelperText>
                  ) : null}
                </FormControl>
              )}
            />

            <Button
              type="submit"
              variant="contained"
              disabled={assignPermission.isPending}
              sx={{ whiteSpace: 'nowrap', mt: { sm: 0.5 } }}
            >
              Add
            </Button>
          </Stack>
        </Box>

        {menuPermissionsQuery.isLoading ? (
          <Typography color="text.secondary">Loading permissions…</Typography>
        ) : menuPermissionsQuery.error ? (
          <Typography color="error">
            {(menuPermissionsQuery.error as Error).message}
          </Typography>
        ) : (
          <Table size="small">
            <TableHead>
              <TableRow>
                <TableCell>Code</TableCell>
                <TableCell>Name</TableCell>
                <TableCell align="right">Actions</TableCell>
              </TableRow>
            </TableHead>
            <TableBody>
              {(menuPermissionsQuery.data ?? []).length === 0 ? (
                <TableRow>
                  <TableCell colSpan={3}>
                    <Typography color="text.secondary" sx={{ py: 2 }}>
                      No permissions assigned.
                    </Typography>
                  </TableCell>
                </TableRow>
              ) : (
                (menuPermissionsQuery.data ?? []).map((mp) => (
                  <TableRow key={mp.id} hover>
                    <TableCell>{mp.permissionCode}</TableCell>
                    <TableCell>{mp.permissionName}</TableCell>
                    <TableCell align="right">
                      <Button
                        size="small"
                        color="error"
                        onClick={() => handleRemove(mp.id)}
                        disabled={removePermission.isPending}
                      >
                        Remove
                      </Button>
                    </TableCell>
                  </TableRow>
                ))
              )}
            </TableBody>
          </Table>
        )}
      </Stack>
    </AppDialog>
  );
}
