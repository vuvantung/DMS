import {
  Alert,
  Box,
  Button,
  FormControl,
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
import { AppDialog } from '../../../components/dialogs/AppDialog';
import { useRoles } from '../../roles/hooks/useRoles';
import {
  useAssignUserRole,
  useRemoveUserRole,
  useUserRoles,
} from '../hooks/useUserRoles';
import type { User } from '../types/user.types';

type UserRolesDialogProps = {
  open: boolean;
  user: User | null;
  onClose: () => void;
};

export function UserRolesDialog({
  open,
  user,
  onClose,
}: UserRolesDialogProps) {
  const userId = user?.id ?? '';
  const [selectedRoleId, setSelectedRoleId] = useState('');
  const [errorMessage, setErrorMessage] = useState<string | null>(null);

  const userRolesQuery = useUserRoles(open ? user?.id : undefined);
  const rolesQuery = useRoles(user?.companyId);
  const assignRole = useAssignUserRole(userId);
  const removeRole = useRemoveUserRole(userId);

  const assignedRoleIds = useMemo(
    () => new Set((userRolesQuery.data ?? []).map((ur) => ur.roleId)),
    [userRolesQuery.data],
  );

  const availableRoles = useMemo(
    () =>
      (rolesQuery.data ?? []).filter(
        (role) =>
          role.isActive &&
          role.companyId === user?.companyId &&
          !assignedRoleIds.has(role.id),
      ),
    [rolesQuery.data, assignedRoleIds, user?.companyId],
  );

  const handleAssign = async () => {
    if (!selectedRoleId) {
      return;
    }

    setErrorMessage(null);
    try {
      await assignRole.mutateAsync({ roleId: selectedRoleId });
      setSelectedRoleId('');
    } catch (error) {
      setErrorMessage((error as Error).message);
    }
  };

  const handleRemove = async (userRoleId: string) => {
    setErrorMessage(null);
    try {
      await removeRole.mutateAsync(userRoleId);
    } catch (error) {
      setErrorMessage((error as Error).message);
    }
  };

  const handleClose = () => {
    setSelectedRoleId('');
    setErrorMessage(null);
    onClose();
  };

  return (
    <AppDialog
      open={open}
      onClose={handleClose}
      title={`Roles — ${user?.fullName ?? user?.username ?? 'User'}`}
      maxWidth="sm"
      actions={<Button onClick={handleClose}>Close</Button>}
    >
      <Stack spacing={2} sx={{ pt: 1 }}>
        {errorMessage ? (
          <Alert severity="error" onClose={() => setErrorMessage(null)}>
            {errorMessage}
          </Alert>
        ) : null}

        <Stack
          direction={{ xs: 'column', sm: 'row' }}
          spacing={2}
          sx={{ alignItems: { sm: 'center' } }}
        >
          <FormControl fullWidth>
            <InputLabel id="assign-user-role-label">Role</InputLabel>
            <Select
              labelId="assign-user-role-label"
              label="Role"
              value={selectedRoleId}
              onChange={(event) => setSelectedRoleId(event.target.value)}
            >
              {availableRoles.map((role) => (
                <MenuItem key={role.id} value={role.id}>
                  {role.code} — {role.name}
                </MenuItem>
              ))}
            </Select>
          </FormControl>
          <Button
            variant="contained"
            onClick={handleAssign}
            disabled={!selectedRoleId || assignRole.isPending}
            sx={{ whiteSpace: 'nowrap' }}
          >
            Assign
          </Button>
        </Stack>

        {userRolesQuery.isLoading ? (
          <Box>
            <Typography color="text.secondary">Loading roles…</Typography>
          </Box>
        ) : userRolesQuery.error ? (
          <Typography color="error">
            {(userRolesQuery.error as Error).message}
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
              {(userRolesQuery.data ?? []).length === 0 ? (
                <TableRow>
                  <TableCell colSpan={3}>
                    <Typography color="text.secondary" sx={{ py: 2 }}>
                      No roles assigned.
                    </Typography>
                  </TableCell>
                </TableRow>
              ) : (
                (userRolesQuery.data ?? []).map((userRole) => (
                  <TableRow key={userRole.id} hover>
                    <TableCell>{userRole.roleCode}</TableCell>
                    <TableCell>{userRole.roleName}</TableCell>
                    <TableCell align="right">
                      <Button
                        size="small"
                        color="error"
                        onClick={() => handleRemove(userRole.id)}
                        disabled={removeRole.isPending}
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
