import { zodResolver } from '@hookform/resolvers/zod';
import {
  Alert,
  Box,
  Button,
  Checkbox,
  CircularProgress,
  FormControlLabel,
  Paper,
  Stack,
  TextField,
  Typography,
} from '@mui/material';
import { useMemo } from 'react';
import { useForm, Controller } from 'react-hook-form';
import { Navigate } from 'react-router-dom';
import loginBackground from '../../../assets/login-dms-bg.png';
import { AppHeaderActions } from '../../../components/preferences/AppHeaderActions';
import { useI18n } from '../../../i18n/useI18n';
import { useCurrentUser, useLogin } from '../hooks/useAuth';
import {
  createLoginSchema,
  loadRememberedUsername,
  persistRememberedUsername,
  type LoginFormValues,
} from '../schemas/login.schema';

export function LoginPage() {
  const currentUser = useCurrentUser();
  const login = useLogin();
  const { t } = useI18n();
  const rememberedUsername = loadRememberedUsername();
  const loginSchema = useMemo(() => createLoginSchema(t), [t]);

  const {
    register,
    control,
    handleSubmit,
    formState: { errors },
  } = useForm<LoginFormValues>({
    resolver: zodResolver(loginSchema),
    defaultValues: {
      username: rememberedUsername ?? '',
      password: '',
      rememberMe: Boolean(rememberedUsername),
    },
  });

  if (currentUser.isLoading) {
    return (
      <Box
        sx={{
          minHeight: '100vh',
          display: 'flex',
          alignItems: 'center',
          justifyContent: 'center',
          backgroundImage: `linear-gradient(120deg, rgba(21, 45, 72, 0.55), rgba(21, 101, 192, 0.35)), url(${loginBackground})`,
          backgroundSize: 'cover',
          backgroundPosition: 'center',
        }}
      >
        <CircularProgress sx={{ color: 'common.white' }} />
      </Box>
    );
  }

  if (currentUser.data) {
    return <Navigate to="/" replace />;
  }

  const onSubmit = (values: LoginFormValues) => {
    persistRememberedUsername(values.username, values.rememberMe);
    login.mutate({
      username: values.username,
      password: values.password,
      rememberMe: values.rememberMe,
    });
  };

  return (
    <Box
      sx={{
        minHeight: '100vh',
        display: 'flex',
        flexDirection: 'column',
        backgroundImage: `linear-gradient(120deg, rgba(15, 35, 58, 0.62), rgba(21, 101, 192, 0.38)), url(${loginBackground})`,
        backgroundSize: 'cover',
        backgroundPosition: 'center',
        backgroundRepeat: 'no-repeat',
      }}
    >
      <Box
        sx={{
          display: 'flex',
          justifyContent: 'flex-end',
          p: 2,
        }}
      >
        <AppHeaderActions variant="login" />
      </Box>

      <Box
        sx={{
          flex: 1,
          display: 'flex',
          alignItems: 'center',
          justifyContent: 'center',
          px: 2,
          pb: 4,
        }}
      >
        <Paper
          elevation={8}
          sx={{
            p: 4,
            width: '100%',
            maxWidth: 420,
            bgcolor: (theme) =>
              theme.palette.mode === 'dark'
                ? 'rgba(26, 35, 50, 0.94)'
                : 'rgba(255, 255, 255, 0.94)',
            backdropFilter: 'blur(6px)',
            border: '1px solid',
            borderColor: 'divider',
          }}
        >
          <Stack spacing={3} component="form" onSubmit={handleSubmit(onSubmit)} noValidate>
            <Stack spacing={0.5}>
              <Typography variant="h4" component="h1" color="primary" sx={{ fontWeight: 700 }}>
                {t('appName')}
              </Typography>
              <Typography color="text.secondary">
                {t('appSubtitle')} — {t('signInToContinue')}
              </Typography>
            </Stack>

            {login.isError ? (
              <Alert severity="error">{(login.error as Error).message}</Alert>
            ) : null}

            <TextField
              label={t('username')}
              fullWidth
              autoFocus={!rememberedUsername}
              autoComplete="username"
              error={Boolean(errors.username)}
              helperText={errors.username?.message}
              {...register('username')}
            />

            <TextField
              label={t('password')}
              type="password"
              fullWidth
              autoFocus={Boolean(rememberedUsername)}
              autoComplete="current-password"
              error={Boolean(errors.password)}
              helperText={errors.password?.message}
              {...register('password')}
            />

            <Controller
              name="rememberMe"
              control={control}
              render={({ field }) => (
                <FormControlLabel
                  control={
                    <Checkbox
                      checked={field.value}
                      onChange={(_, checked) => field.onChange(checked)}
                      onBlur={field.onBlur}
                      name={field.name}
                    />
                  }
                  label={t('rememberPassword')}
                />
              )}
            />

            <Button
              type="submit"
              variant="contained"
              size="large"
              disabled={login.isPending}
            >
              {login.isPending ? t('signingIn') : t('signIn')}
            </Button>
          </Stack>
        </Paper>
      </Box>
    </Box>
  );
}
