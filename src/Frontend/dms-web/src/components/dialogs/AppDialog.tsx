import {
  Box,
  Dialog,
  DialogActions,
  DialogContent,
  DialogTitle,
  type DialogProps,
  type SxProps,
  type Theme,
} from '@mui/material';
import type { FormEventHandler, ReactNode } from 'react';

export type AppDialogProps = {
  open: boolean;
  onClose: () => void;
  title: ReactNode;
  children: ReactNode;
  actions?: ReactNode;
  maxWidth?: DialogProps['maxWidth'];
  fullWidth?: boolean;
  /** Wrap the dialog shell in a form (for submit buttons in the footer). */
  component?: 'div' | 'form';
  onSubmit?: FormEventHandler<HTMLFormElement>;
  noValidate?: boolean;
  /** Extra styles for the dialog paper (e.g. taller forms). */
  paperSx?: SxProps<Theme>;
};

/**
 * Project-wide dialog shell:
 * - sticky header (title)
 * - sticky footer (actions)
 * - only the body scrolls
 */
export function AppDialog({
  open,
  onClose,
  title,
  children,
  actions,
  maxWidth = 'sm',
  fullWidth = true,
  component = 'div',
  onSubmit,
  noValidate,
  paperSx,
}: AppDialogProps) {
  const isForm = component === 'form';

  return (
    <Dialog
      open={open}
      onClose={onClose}
      fullWidth={fullWidth}
      maxWidth={maxWidth}
      scroll="paper"
      slotProps={{
        paper: {
          sx: [
            {
              maxHeight: '90vh',
              display: 'flex',
              flexDirection: 'column',
              overflow: 'hidden',
            },
            ...(Array.isArray(paperSx) ? paperSx : paperSx ? [paperSx] : []),
          ],
        },
      }}
    >
      <Box
        component={isForm ? 'form' : 'div'}
        onSubmit={isForm ? onSubmit : undefined}
        noValidate={isForm ? noValidate : undefined}
        sx={{
          display: 'flex',
          flexDirection: 'column',
          flex: 1,
          minHeight: 0,
          overflow: 'hidden',
        }}
      >
        <DialogTitle
          sx={{
            flexShrink: 0,
            pb: 1.25,
            borderBottom: 1,
            borderColor: 'divider',
          }}
        >
          {title}
        </DialogTitle>

        <DialogContent
          sx={{
            flex: '1 1 auto',
            minHeight: 0,
            overflowY: 'auto',
            overflowX: 'hidden',
            px: 3,
            // MUI zeros padding-top when DialogContent follows DialogTitle.
            pt: (theme) => `${theme.spacing(2.5)} !important`,
            pb: 2.5,
          }}
        >
          {children}
        </DialogContent>

        {actions ? (
          <DialogActions
            sx={{
              flexShrink: 0,
              px: 3,
              py: 1.5,
              borderTop: 1,
              borderColor: 'divider',
              bgcolor: 'background.paper',
            }}
          >
            {actions}
          </DialogActions>
        ) : null}
      </Box>
    </Dialog>
  );
}
