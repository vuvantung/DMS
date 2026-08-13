import { z } from 'zod';
import type { MessageKey } from '../../../i18n/messages';

type Translate = (key: MessageKey) => string;

export function createFunctionGroupFormSchema(t: Translate) {
  return z.object({
    code: z.string().trim().min(1, t('requiredCode')).max(100),
    name: z.string().trim().min(1, t('requiredName')).max(200),
    description: z.string().max(500),
    sortOrder: z.number().int(),
    isActive: z.boolean(),
  });
}

export type FunctionGroupFormValues = z.infer<
  ReturnType<typeof createFunctionGroupFormSchema>
>;

/** @deprecated Prefer createFunctionGroupFormSchema(t) for localized messages. */
export const functionGroupFormSchema = createFunctionGroupFormSchema((key) => key);

export function createMenuFormSchema(t: Translate) {
  return z.object({
    // Use guid() (not uuid()): seed .NET Guids are not always RFC UUID variant.
    functionGroupId: z.string().guid(t('requiredFunctionGroup')),
    parentMenuId: z.union([z.string().guid(), z.literal('')]),
    code: z.string().trim().min(1, t('requiredCode')).max(100),
    name: z.string().trim().min(1, t('requiredName')).max(200),
    path: z.string().max(500),
    icon: z.string().max(100),
    sortOrder: z.number().int(),
    isActive: z.boolean(),
  });
}

export type MenuFormValues = z.infer<ReturnType<typeof createMenuFormSchema>>;

/** @deprecated Prefer createMenuFormSchema(t) for localized messages. */
export const menuFormSchema = createMenuFormSchema((key) => key);

export function createAssignMenuPermissionSchema(t: Translate) {
  return z.object({
    permissionId: z.string().guid(t('requiredPermission')),
  });
}

export type AssignMenuPermissionFormValues = z.infer<
  ReturnType<typeof createAssignMenuPermissionSchema>
>;

export const assignMenuPermissionSchema = createAssignMenuPermissionSchema(
  (key) => key,
);
