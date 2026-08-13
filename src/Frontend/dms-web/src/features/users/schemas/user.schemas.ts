import { z } from 'zod';
import type { MessageKey } from '../../../i18n/messages';

type Translate = (key: MessageKey) => string;

export function createUserFormSchema(t: Translate) {
  return z.object({
    username: z.string().trim().min(1, t('requiredUsername')).max(100),
    fullName: z.string().trim().min(1, t('requiredFullName')).max(200),
    email: z
      .string()
      .trim()
      .refine((value) => value === '' || z.email().safeParse(value).success, {
        message: t('invalidEmail'),
      }),
    phoneNumber: z.string().max(50),
    companyId: z.string().guid(t('requiredCompany')),
    branchId: z.string().guid(t('requiredBranch')),
    departmentId: z.union([z.string().guid(), z.literal('')]),
    positionId: z.string().guid(t('requiredPosition')),
    isActive: z.boolean(),
    isLocked: z.boolean(),
    password: z
      .string()
      .max(200)
      .refine((value) => value === '' || value.length >= 8, {
        message: t('passwordMinLength'),
      }),
  });
}

export type UserFormValues = z.infer<ReturnType<typeof createUserFormSchema>>;

export const userFormSchema = createUserFormSchema((key) => key);

export function createSetPasswordSchema(t: Translate) {
  return z.object({
    password: z.string().min(8, t('passwordMinLength')).max(200),
  });
}

export type SetPasswordFormValues = z.infer<
  ReturnType<typeof createSetPasswordSchema>
>;

export const setPasswordSchema = createSetPasswordSchema((key) => key);
