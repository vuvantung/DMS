import {
  Box,
  Chip,
  FormControl,
  InputLabel,
  MenuItem,
  Paper,
  Select,
  Stack,
  Tab,
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableRow,
  Tabs,
  Typography,
} from '@mui/material';
import { useMemo, useState } from 'react';
import { useI18n } from '../../../i18n/useI18n';
import { useActions } from '../hooks/useActions';
import { usePermissions } from '../hooks/usePermissions';

export function PermissionsPage() {
  const { t } = useI18n();
  const [tab, setTab] = useState(0);
  const [moduleFilter, setModuleFilter] = useState('');

  const permissionsQuery = usePermissions(moduleFilter || undefined);
  const actionsQuery = useActions();
  const allPermissionsQuery = usePermissions();

  const moduleOptions = useMemo(() => {
    const all = allPermissionsQuery.data ?? [];
    const unique = new Set(all.map((p) => p.module).filter(Boolean));
    return Array.from(unique).sort();
  }, [allPermissionsQuery.data]);

  return (
    <Stack spacing={2}>
      <Typography variant="h4" component="h1">
        {t('permissionsTitle')}
      </Typography>

      <Tabs
        value={tab}
        onChange={(_, value: number) => setTab(value)}
        sx={{ borderBottom: 1, borderColor: 'divider' }}
      >
        <Tab label={t('permissionsTitle')} />
        <Tab label={t('actionsTab')} />
      </Tabs>

      {tab === 0 ? (
        <Stack spacing={2}>
          <FormControl sx={{ maxWidth: 320 }}>
            <InputLabel id="permissions-module-filter-label">
              {t('filterByModule')}
            </InputLabel>
            <Select
              labelId="permissions-module-filter-label"
              label={t('filterByModule')}
              value={moduleFilter}
              onChange={(event) => setModuleFilter(event.target.value)}
            >
              <MenuItem value="">{t('allModules')}</MenuItem>
              {moduleOptions.map((module) => (
                <MenuItem key={module} value={module}>
                  {module}
                </MenuItem>
              ))}
            </Select>
          </FormControl>

          <Paper variant="outlined">
            {permissionsQuery.isLoading ? (
              <Box sx={{ p: 3 }}>
                <Typography color="text.secondary">
                  {t('loadingPermissions')}
                </Typography>
              </Box>
            ) : permissionsQuery.error ? (
              <Box sx={{ p: 3 }}>
                <Typography color="error">
                  {(permissionsQuery.error as Error).message}
                </Typography>
              </Box>
            ) : (
              <Table size="small">
                <TableHead>
                  <TableRow>
                    <TableCell>{t('code')}</TableCell>
                    <TableCell>{t('name')}</TableCell>
                    <TableCell>{t('module')}</TableCell>
                    <TableCell>{t('action')}</TableCell>
                    <TableCell>{t('description')}</TableCell>
                    <TableCell>{t('status')}</TableCell>
                  </TableRow>
                </TableHead>
                <TableBody>
                  {(permissionsQuery.data ?? []).length === 0 ? (
                    <TableRow>
                      <TableCell colSpan={6}>
                        <Typography color="text.secondary" sx={{ py: 2 }}>
                          {t('noPermissions')}
                        </Typography>
                      </TableCell>
                    </TableRow>
                  ) : (
                    (permissionsQuery.data ?? []).map((permission) => (
                      <TableRow key={permission.id} hover>
                        <TableCell>{permission.code}</TableCell>
                        <TableCell>{permission.name}</TableCell>
                        <TableCell>{permission.module}</TableCell>
                        <TableCell>
                          {permission.actionCode ?? permission.actionName}
                        </TableCell>
                        <TableCell>
                          {permission.description ?? t('emptyDash')}
                        </TableCell>
                        <TableCell>
                          <Chip
                            size="small"
                            label={
                              permission.isActive ? t('active') : t('inactive')
                            }
                            color={
                              permission.isActive ? 'success' : 'default'
                            }
                          />
                        </TableCell>
                      </TableRow>
                    ))
                  )}
                </TableBody>
              </Table>
            )}
          </Paper>
        </Stack>
      ) : (
        <Paper variant="outlined">
          {actionsQuery.isLoading ? (
            <Box sx={{ p: 3 }}>
              <Typography color="text.secondary">
                {t('loadingActions')}
              </Typography>
            </Box>
          ) : actionsQuery.error ? (
            <Box sx={{ p: 3 }}>
              <Typography color="error">
                {(actionsQuery.error as Error).message}
              </Typography>
            </Box>
          ) : (
            <Table size="small">
              <TableHead>
                <TableRow>
                  <TableCell>{t('code')}</TableCell>
                  <TableCell>{t('name')}</TableCell>
                  <TableCell>{t('description')}</TableCell>
                  <TableCell>{t('sortOrder')}</TableCell>
                  <TableCell>{t('status')}</TableCell>
                </TableRow>
              </TableHead>
              <TableBody>
                {(actionsQuery.data ?? []).length === 0 ? (
                  <TableRow>
                    <TableCell colSpan={5}>
                      <Typography color="text.secondary" sx={{ py: 2 }}>
                        {t('noActions')}
                      </Typography>
                    </TableCell>
                  </TableRow>
                ) : (
                  (actionsQuery.data ?? []).map((action) => (
                    <TableRow key={action.id} hover>
                      <TableCell>{action.code}</TableCell>
                      <TableCell>{action.name}</TableCell>
                      <TableCell>
                        {action.description ?? t('emptyDash')}
                      </TableCell>
                      <TableCell>{action.sortOrder}</TableCell>
                      <TableCell>
                        <Chip
                          size="small"
                          label={action.isActive ? t('active') : t('inactive')}
                          color={action.isActive ? 'success' : 'default'}
                        />
                      </TableCell>
                    </TableRow>
                  ))
                )}
              </TableBody>
            </Table>
          )}
        </Paper>
      )}
    </Stack>
  );
}
