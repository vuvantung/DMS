import { Stack, Typography } from '@mui/material';
import { useI18n } from '../../i18n/useI18n';

export function HomePage() {
  const { t } = useI18n();

  return (
    <Stack spacing={1}>
      <Typography variant="h4" component="h1">
        {t('homeTitle')}
      </Typography>
      <Typography color="text.secondary">{t('homeDescription')}</Typography>
    </Stack>
  );
}
