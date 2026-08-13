import {
  Box,
  Button,
  Chip,
  Stack,
  Typography,
} from '@mui/material';
import { useI18n } from '../../../i18n/useI18n';
import type { MessageKey } from '../../../i18n/messages';
import type {
  Branch,
  Company,
  Department,
  OrgNodeType,
  OrgSelection,
} from '../types/organization.types';

type OrgEntity = Company | Branch | Department;

type OrgDetailPanelProps = {
  selection: OrgSelection | null;
  entity: OrgEntity | null;
  onEdit: () => void;
  onDelete: () => void;
  isDeleting?: boolean;
};

function formatDate(value?: string | null) {
  if (!value) {
    return '—';
  }

  return new Date(value).toLocaleString();
}

const typeKey: Record<OrgNodeType, MessageKey> = {
  company: 'company',
  branch: 'branch',
  department: 'department',
};

export function OrgDetailPanel({
  selection,
  entity,
  onEdit,
  onDelete,
  isDeleting,
}: OrgDetailPanelProps) {
  const { t } = useI18n();

  if (!selection || !entity) {
    return (
      <Box sx={{ p: 3 }}>
        <Typography color="text.secondary">{t('selectOrgHint')}</Typography>
      </Box>
    );
  }

  return (
    <Stack spacing={2} sx={{ p: 3 }}>
      <Stack direction="row" spacing={1} sx={{ alignItems: 'center' }}>
        <Typography variant="h6">{t(typeKey[selection.type])}</Typography>
        <Chip
          size="small"
          label={entity.isActive ? t('active') : t('inactive')}
          color={entity.isActive ? 'success' : 'default'}
        />
      </Stack>

      <DetailRow label={t('code')} value={entity.code} />
      <DetailRow label={t('name')} value={entity.name} />
      {'sortOrder' in entity ? (
        <DetailRow label={t('sortOrder')} value={String(entity.sortOrder)} />
      ) : null}
      <DetailRow
        label={t('description')}
        value={entity.description?.trim() ? entity.description : '—'}
      />
      <DetailRow label={t('created')} value={formatDate(entity.createdAt)} />
      <DetailRow label={t('updated')} value={formatDate(entity.updatedAt)} />

      <Stack direction="row" spacing={1} sx={{ pt: 1 }}>
        <Button variant="outlined" onClick={onEdit}>
          {t('edit')}
        </Button>
        <Button
          variant="outlined"
          color="error"
          onClick={onDelete}
          disabled={isDeleting}
        >
          {t('delete')}
        </Button>
      </Stack>
    </Stack>
  );
}

function DetailRow({ label, value }: { label: string; value: string }) {
  return (
    <Box>
      <Typography variant="caption" color="text.secondary">
        {label}
      </Typography>
      <Typography>{value}</Typography>
    </Box>
  );
}
