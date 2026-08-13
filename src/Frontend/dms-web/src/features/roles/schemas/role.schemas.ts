import { z } from 'zod';
import type { MessageKey } from '../../../i18n/messages';
import { DataScope } from '../types/role.types';

type Translate = (key: MessageKey) => string;

export function createRoleFormSchema(t: Translate) {
  return z.object({
    companyId: z.string().guid(t('requiredCompany')),
    code: z.string().trim().min(1, t('requiredCode')).max(100),
    name: z.string().trim().min(1, t('requiredName')).max(200),
    description: z.string().max(500),
    isActive: z.boolean(),
  });
}

export type RoleFormValues = z.infer<ReturnType<typeof createRoleFormSchema>>;

export const roleFormSchema = createRoleFormSchema((key) => key);

export const dataScopeSchema = z.union([
  z.literal(DataScope.All),
  z.literal(DataScope.Company),
  z.literal(DataScope.Branch),
  z.literal(DataScope.Department),
  z.literal(DataScope.Self),
  z.literal(DataScope.Custom),
]);

export function createAssignRolePermissionSchema(t: Translate) {
  return z.object({
    permissionId: z.string().guid(t('requiredPermission')),
    dataScope: dataScopeSchema,
  });
}

export type AssignRolePermissionFormValues = z.infer<
  ReturnType<typeof createAssignRolePermissionSchema>
>;

export const assignRolePermissionSchema = createAssignRolePermissionSchema(
  (key) => key,
);
