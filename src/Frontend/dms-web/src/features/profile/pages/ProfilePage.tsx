import CloudUploadOutlinedIcon from '@mui/icons-material/CloudUploadOutlined';
import { zodResolver } from '@hookform/resolvers/zod';
import {
  Alert,
  Avatar,
  Box,
  Button,
  CircularProgress,
  Paper,
  Stack,
  Tab,
  Tabs,
  TextField,
  Typography,
} from '@mui/material';
import { useEffect, useMemo, useState } from 'react';
import { useForm } from 'react-hook-form';
import { useSearchParams } from 'react-router-dom';
import { z } from 'zod';
import { useI18n } from '../../../i18n/useI18n';
import {
  useChangeMyPassword,
  useMyProfile,
  useUpdateMyAvatar,
  useUpdateMyProfile,
} from '../hooks/useProfile';
import type { ProfileTab } from '../types/profile.types';

const profileSchema = z.object({
  fullName: z.string().trim().min(1).max(200),
  email: z.string().trim().email().max(256).or(z.literal('')),
  phoneNumber: z.string().trim().max(30),
  address: z.string().trim().max(500),
  citizenId: z
    .string()
    .trim()
    .max(20)
    .regex(/^[0-9]*$/, 'Digits only'),
});

const passwordSchema = z
  .object({
    currentPassword: z.string().min(1),
    newPassword: z.string().min(8).max(200),
    confirmPassword: z.string().min(1),
  })
  .refine((values) => values.newPassword === values.confirmPassword, {
    message: 'Passwords do not match',
    path: ['confirmPassword'],
  });

type ProfileFormValues = z.infer<typeof profileSchema>;
type PasswordFormValues = z.infer<typeof passwordSchema>;

function parseTab(value: string | null): ProfileTab {
  if (value === 'password') {
    return 'password';
  }
  // Legacy ?tab=avatar redirects into the merged profile view.
  return 'info';
}

export function ProfilePage() {
  const { t } = useI18n();
  const [searchParams, setSearchParams] = useSearchParams();
  const tab = parseTab(searchParams.get('tab'));
  const profileQuery = useMyProfile();
  const updateProfile = useUpdateMyProfile();
  const updateAvatar = useUpdateMyAvatar();
  const changePassword = useChangeMyPassword();

  const [avatarError, setAvatarError] = useState<string | null>(null);

  const profileForm = useForm<ProfileFormValues>({
    resolver: zodResolver(profileSchema),
    defaultValues: {
      fullName: '',
      email: '',
      phoneNumber: '',
      address: '',
      citizenId: '',
    },
  });

  const passwordForm = useForm<PasswordFormValues>({
    resolver: zodResolver(passwordSchema),
    defaultValues: {
      currentPassword: '',
      newPassword: '',
      confirmPassword: '',
    },
  });

  useEffect(() => {
    if (!profileQuery.data) {
      return;
    }

    profileForm.reset({
      fullName: profileQuery.data.fullName,
      email: profileQuery.data.email ?? '',
      phoneNumber: profileQuery.data.phoneNumber ?? '',
      address: profileQuery.data.address ?? '',
      citizenId: profileQuery.data.citizenId ?? '',
    });
  }, [profileQuery.data, profileForm]);

  const orgSummary = useMemo(() => {
    const data = profileQuery.data;
    if (!data) {
      return '';
    }
    return [data.companyName, data.branchName, data.departmentName, data.positionName]
      .filter(Boolean)
      .join(' · ');
  }, [profileQuery.data]);

  const setTab = (next: ProfileTab) => {
    setSearchParams(next === 'info' ? {} : { tab: next });
  };

  const onSaveProfile = profileForm.handleSubmit(async (values) => {
    await updateProfile.mutateAsync({
      fullName: values.fullName,
      email: values.email || null,
      phoneNumber: values.phoneNumber || null,
      address: values.address || null,
      citizenId: values.citizenId || null,
    });
  });

  const onSavePassword = passwordForm.handleSubmit(async (values) => {
    await changePassword.mutateAsync({
      currentPassword: values.currentPassword,
      newPassword: values.newPassword,
    });
  });

  const onPickAvatar = async (file: File | null) => {
    setAvatarError(null);
    if (!file) {
      return;
    }

    if (!file.type.startsWith('image/')) {
      setAvatarError(t('avatarHint'));
      return;
    }

    if (file.size > 200_000) {
      setAvatarError(t('avatarTooLarge'));
      return;
    }

    const dataUrl = await readFileAsDataUrl(file);
    await updateAvatar.mutateAsync({ avatarUrl: dataUrl });
  };

  if (profileQuery.isLoading) {
    return (
      <Box sx={{ display: 'flex', justifyContent: 'center', py: 6 }}>
        <CircularProgress />
      </Box>
    );
  }

  if (profileQuery.isError || !profileQuery.data) {
    return (
      <Alert severity="error">
        {(profileQuery.error as Error | undefined)?.message ?? t('profileLoadError')}
      </Alert>
    );
  }

  const profile = profileQuery.data;

  return (
    <Stack spacing={2}>
      <Typography variant="h4" component="h1">
        {t('personalProfile')}
      </Typography>
      <Typography color="text.secondary">{t('personalProfileHint')}</Typography>

      <Tabs
        value={tab}
        onChange={(_, value: ProfileTab) => setTab(value)}
        sx={{ borderBottom: 1, borderColor: 'divider' }}
      >
        <Tab value="info" label={t('profileInfo')} />
        <Tab value="password" label={t('profilePassword')} />
      </Tabs>

      {tab === 'info' ? (
        <Box
          sx={{
            display: 'grid',
            gap: 2,
            gridTemplateColumns: { xs: '1fr', md: 'minmax(260px, 1fr) 2fr' },
            alignItems: 'stretch',
          }}
        >
          <Paper
            variant="outlined"
            sx={{
              p: 3,
              display: 'flex',
              flexDirection: 'column',
              alignItems: 'center',
              textAlign: 'center',
              gap: 1.5,
            }}
          >
            <Avatar
              src={profile.avatarUrl ?? undefined}
              sx={{
                width: 128,
                height: 128,
                bgcolor: 'primary.main',
                fontSize: 48,
                mb: 1,
              }}
            >
              {profile.fullName.slice(0, 1).toUpperCase()}
            </Avatar>
            <Typography variant="h6">{profile.fullName}</Typography>
            {profile.email ? (
              <Typography variant="body2" color="text.secondary">
                {profile.email}
              </Typography>
            ) : (
              <Typography variant="body2" color="text.secondary">
                {profile.username}
              </Typography>
            )}
            {orgSummary ? (
              <Typography variant="caption" color="text.secondary">
                {orgSummary}
              </Typography>
            ) : null}

            {updateAvatar.isError ? (
              <Alert severity="error" sx={{ width: '100%', textAlign: 'left' }}>
                {(updateAvatar.error as Error).message}
              </Alert>
            ) : null}
            {avatarError ? (
              <Alert severity="error" sx={{ width: '100%', textAlign: 'left' }}>
                {avatarError}
              </Alert>
            ) : null}
            {updateAvatar.isSuccess ? (
              <Alert severity="success" sx={{ width: '100%', textAlign: 'left' }}>
                {t('avatarSaved')}
              </Alert>
            ) : null}

            <Typography variant="caption" color="text.secondary">
              {t('avatarHint')}
            </Typography>

            <Button
              variant="text"
              color="primary"
              component="label"
              startIcon={<CloudUploadOutlinedIcon />}
              disabled={updateAvatar.isPending}
              sx={{ mt: 1 }}
            >
              {t('uploadImage')}
              <input
                hidden
                type="file"
                accept="image/*"
                onChange={async (event) => {
                  await onPickAvatar(event.target.files?.[0] ?? null);
                  event.target.value = '';
                }}
              />
            </Button>

            {profile.avatarUrl ? (
              <Button
                color="error"
                variant="text"
                size="small"
                disabled={updateAvatar.isPending}
                onClick={() => updateAvatar.mutate({ avatarUrl: null })}
              >
                {t('removeAvatar')}
              </Button>
            ) : null}
          </Paper>

          <Paper variant="outlined" sx={{ p: 3 }}>
            <Typography variant="h6" sx={{ mb: 2 }}>
              {t('profileDetails')}
            </Typography>

            <Stack component="form" spacing={2} onSubmit={onSaveProfile} noValidate>
              {updateProfile.isError ? (
                <Alert severity="error">
                  {(updateProfile.error as Error).message}
                </Alert>
              ) : null}
              {updateProfile.isSuccess ? (
                <Alert severity="success">{t('profileSaved')}</Alert>
              ) : null}

              <Box
                sx={{
                  display: 'grid',
                  gap: 2,
                  gridTemplateColumns: { xs: '1fr', sm: '1fr 1fr' },
                }}
              >
                <TextField
                  label={t('username')}
                  value={profile.username}
                  fullWidth
                  disabled
                />
                <TextField
                  label={t('fullName')}
                  fullWidth
                  error={Boolean(profileForm.formState.errors.fullName)}
                  helperText={profileForm.formState.errors.fullName?.message}
                  {...profileForm.register('fullName')}
                />
                <TextField
                  label={t('company')}
                  value={profile.companyName?.trim() || t('emptyDash')}
                  fullWidth
                  disabled
                />
                <TextField
                  label={t('department')}
                  value={profile.departmentName?.trim() || t('emptyDash')}
                  fullWidth
                  disabled
                />
                <TextField
                  label={t('position')}
                  value={profile.positionName?.trim() || t('emptyDash')}
                  fullWidth
                  disabled
                />
                <TextField
                  label={t('phoneNumber')}
                  fullWidth
                  error={Boolean(profileForm.formState.errors.phoneNumber)}
                  helperText={
                    profileForm.formState.errors.phoneNumber?.message
                  }
                  {...profileForm.register('phoneNumber')}
                />
                <TextField
                  label={t('email')}
                  fullWidth
                  error={Boolean(profileForm.formState.errors.email)}
                  helperText={profileForm.formState.errors.email?.message}
                  {...profileForm.register('email')}
                />
                <TextField
                  label={t('citizenId')}
                  fullWidth
                  error={Boolean(profileForm.formState.errors.citizenId)}
                  helperText={profileForm.formState.errors.citizenId?.message}
                  {...profileForm.register('citizenId')}
                />
                <TextField
                  label={t('address')}
                  fullWidth
                  multiline
                  minRows={2}
                  sx={{ gridColumn: { sm: '1 / -1' } }}
                  error={Boolean(profileForm.formState.errors.address)}
                  helperText={profileForm.formState.errors.address?.message}
                  {...profileForm.register('address')}
                />
              </Box>

              <Box sx={{ display: 'flex', justifyContent: 'flex-end', pt: 1 }}>
                <Button
                  type="submit"
                  variant="contained"
                  disabled={updateProfile.isPending}
                >
                  {updateProfile.isPending ? t('saving') : t('saveChanges')}
                </Button>
              </Box>
            </Stack>
          </Paper>
        </Box>
      ) : null}

      {tab === 'password' ? (
        <Paper variant="outlined" sx={{ p: 3, maxWidth: 480 }}>
          <Stack
            component="form"
            spacing={2}
            onSubmit={onSavePassword}
            noValidate
          >
            {changePassword.isError ? (
              <Alert severity="error">
                {(changePassword.error as Error).message}
              </Alert>
            ) : null}
            <Alert severity="info">{t('passwordChangeHint')}</Alert>
            <TextField
              label={t('currentPassword')}
              type="password"
              fullWidth
              autoComplete="current-password"
              error={Boolean(passwordForm.formState.errors.currentPassword)}
              helperText={passwordForm.formState.errors.currentPassword?.message}
              {...passwordForm.register('currentPassword')}
            />
            <TextField
              label={t('newPassword')}
              type="password"
              fullWidth
              autoComplete="new-password"
              error={Boolean(passwordForm.formState.errors.newPassword)}
              helperText={passwordForm.formState.errors.newPassword?.message}
              {...passwordForm.register('newPassword')}
            />
            <TextField
              label={t('confirmPassword')}
              type="password"
              fullWidth
              autoComplete="new-password"
              error={Boolean(passwordForm.formState.errors.confirmPassword)}
              helperText={passwordForm.formState.errors.confirmPassword?.message}
              {...passwordForm.register('confirmPassword')}
            />
            <Button
              type="submit"
              variant="contained"
              disabled={changePassword.isPending}
              sx={{ alignSelf: 'flex-start' }}
            >
              {changePassword.isPending ? t('saving') : t('changePassword')}
            </Button>
          </Stack>
        </Paper>
      ) : null}
    </Stack>
  );
}

function readFileAsDataUrl(file: File): Promise<string> {
  return new Promise((resolve, reject) => {
    const reader = new FileReader();
    reader.onload = () => resolve(String(reader.result));
    reader.onerror = () => reject(new Error('Failed to read file'));
    reader.readAsDataURL(file);
  });
}
