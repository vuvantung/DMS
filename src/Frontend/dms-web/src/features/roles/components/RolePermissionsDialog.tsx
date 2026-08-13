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
  useAssignRolePermission,
  useRemoveRolePermission,
  useRolePermissions,
  useUpdateRolePermission,
} from '../hooks/useRolePermissions';
import {
  createAssignRolePermissionSchema,
  type AssignRolePermissionFormValues,
} from '../schemas/role.schemas';
import {
  DATA_SCOPE_LABELS,
  DATA_SCOPE_OPTIONS,
  DataScope,
  type Role,
} from '../types/role.types';

type RolePermissionsDialogProps = {
  open: boolean;
  role: Role | null;
  onClose: () => void;
};

export function RolePermissionsDialog({
  open,
  role,
  onClose,
}: RolePermissionsDialogProps) {
  const { t } = useI18n();
  const roleId = role?.id ?? '';
  const [errorMessage, setErrorMessage] = useState<string | null>(null);
  const schema = useMemo(() => createAssignRolePermissionSchema(t), [t]);

  const permissionsQuery = usePermissions();
  const rolePermissionsQuery = useRolePermissions(open ? role?.id : undefined);
  const assignPermission = useAssignRolePermission(roleId);
  const updatePermission = useUpdateRolePermission(roleId);
  const removePermission = useRemoveRolePermission(roleId);

  const {
    control,
    handleSubmit,
    reset,
    formState: { errors },
  } = useForm<AssignRolePermissionFormValues>({
    resolver: zodResolver(schema),
    defaultValues: {
      permissionId: '',
      dataScope: DataScope.Company,
    },
  });

  const assignedPermissionIds = useMemo(
    () => new Set((rolePermissionsQuery.data ?? []).map((rp) => rp.permissionId)),
    [rolePermissionsQuery.data],
  );

  const availablePermissions = useMemo(
    () =>
      (permissionsQuery.data ?? []).filter(
        (permission) =>
          permission.isActive && !assignedPermissionIds.has(permission.id),
      ),
    [permissionsQuery.data, assignedPermissionIds],
  );

  const handleAssign = async (values: AssignRolePermissionFormValues) => {
    setErrorMessage(null);
    try {
      await assignPermission.mutateAsync({
        permissionId: values.permissionId,
        dataScope: values.dataScope,
      });
      reset({
        permissionId: '',
        dataScope: DataScope.Company,
      });
    } catch (error) {
      setErrorMessage((error as Error).message);
    }
  };

  const handleChangeScope = async (
    rolePermissionId: string,
    dataScope: DataScope,
  ) => {
    setErrorMessage(null);
    try {
      await updatePermission.mutateAsync({
        rolePermissionId,
        payload: { dataScope },
      });
    } catch (error) {
      setErrorMessage((error as Error).message);
    }
  };

  const handleRemove = async (rolePermissionId: string) => {
    setErrorMessage(null);
    try {
      await removePermission.mutateAsync(rolePermissionId);
    } catch (error) {
      setErrorMessage((error as Error).message);
    }
  };

  return (
    <AppDialog
      open={open}
      onClose={onClose}
      title={`Permissions — ${role?.name ?? 'Role'}`}
      maxWidth="md"
      actions={<Button onClick={onClose}>Close</Button>}
    >
      <Stack spacing={2} sx={{ pt: 1 }}>
        {errorMessage ? (
          <Alert severity="error" onClose={() => setErrorMessage(null)}>
            {errorMessage}
          </Alert>
        ) : null}

        <Alert severity="info">
          Custom data scope filter rules are not implemented yet.
        </Alert>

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
                  sx={{ flex: 2 }}
                >
                  <InputLabel id="assign-permission-label">
                    Permission
                  </InputLabel>
                  <Select
                    labelId="assign-permission-label"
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

            <Controller
              name="dataScope"
              control={control}
              render={({ field }) => (
                <FormControl
                  fullWidth
                  error={Boolean(errors.dataScope)}
                  sx={{ flex: 1 }}
                >
                  <InputLabel id="assign-scope-label">Data scope</InputLabel>
                  <Select
                    labelId="assign-scope-label"
                    label="Data scope"
                    value={field.value}
                    onChange={(event) =>
                      field.onChange(Number(event.target.value) as DataScope)
                    }
                  >
                    {DATA_SCOPE_OPTIONS.map((scope) => (
                      <MenuItem key={scope} value={scope}>
                        {DATA_SCOPE_LABELS[scope]}
                      </MenuItem>
                    ))}
                  </Select>
                  {errors.dataScope ? (
                    <FormHelperText>
                      {errors.dataScope.message}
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

        {rolePermissionsQuery.isLoading ? (
          <Typography color="text.secondary">Loading permissions…</Typography>
        ) : rolePermissionsQuery.error ? (
          <Typography color="error">
            {(rolePermissionsQuery.error as Error).message}
          </Typography>
        ) : (
          <Table size="small">
            <TableHead>
              <TableRow>
                <TableCell>Code</TableCell>
                <TableCell>Name</TableCell>
                <TableCell>Data scope</TableCell>
                <TableCell align="right">Actions</TableCell>
              </TableRow>
            </TableHead>
            <TableBody>
              {(rolePermissionsQuery.data ?? []).length === 0 ? (
                <TableRow>
                  <TableCell colSpan={4}>
                    <Typography color="text.secondary" sx={{ py: 2 }}>
                      No permissions assigned.
                    </Typography>
                  </TableCell>
                </TableRow>
              ) : (
                (rolePermissionsQuery.data ?? []).map((rp) => (
                  <TableRow key={rp.id} hover>
                    <TableCell>{rp.permissionCode}</TableCell>
                    <TableCell>{rp.permissionName}</TableCell>
                    <TableCell>
                      <FormControl size="small" sx={{ minWidth: 140 }}>
                        <Select
                          value={rp.dataScope}
                          onChange={(event) =>
                            handleChangeScope(
                              rp.id,
                              Number(event.target.value) as DataScope,
                            )
                          }
                          disabled={updatePermission.isPending}
                        >
                          {DATA_SCOPE_OPTIONS.map((scope) => (
                            <MenuItem key={scope} value={scope}>
                              {DATA_SCOPE_LABELS[scope]}
                            </MenuItem>
                          ))}
                        </Select>
                      </FormControl>
                    </TableCell>
                    <TableCell align="right">
                      <Button
                        size="small"
                        color="error"
                        onClick={() => handleRemove(rp.id)}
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
