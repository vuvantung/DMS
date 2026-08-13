import { z } from 'zod';
import type { MessageKey } from '../../../i18n/messages';

type Translate = (key: MessageKey) => string;

export function createPositionFormSchema(t: Translate) {
  return z.object({
    companyId: z.string().guid(t('requiredCompany')),
    code: z.string().trim().min(1, t('requiredCode')).max(50),
    name: z.string().trim().min(1, t('requiredName')).max(200),
    description: z.string().max(1000),
    isActive: z.boolean(),
    sortOrder: z.number().int().min(1).optional(),
    branchIds: z.array(z.string().guid()),
    departmentIds: z.array(z.string().guid()),
  });
}

export type PositionFormValues = z.infer<
  ReturnType<typeof createPositionFormSchema>
>;
