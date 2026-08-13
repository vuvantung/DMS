export const DataScope = {
  All: 1,
  Company: 2,
  Branch: 3,
  Department: 4,
  Self: 5,
  Custom: 6,
} as const;

export type DataScope = (typeof DataScope)[keyof typeof DataScope];

export const DATA_SCOPE_LABELS: Record<DataScope, string> = {
  [DataScope.All]: 'All',
  [DataScope.Company]: 'Company',
  [DataScope.Branch]: 'Branch',
  [DataScope.Department]: 'Department',
  [DataScope.Self]: 'Self',
  [DataScope.Custom]: 'Custom',
};

export const DATA_SCOPE_OPTIONS: readonly DataScope[] = [
  DataScope.All,
  DataScope.Company,
  DataScope.Branch,
  DataScope.Department,
  DataScope.Self,
  DataScope.Custom,
];

export type Role = {
  id: string;
  companyId: string;
  companyName?: string | null;
  code: string;
  name: string;
  description?: string | null;
  isActive: boolean;
  createdAt: string;
  updatedAt?: string | null;
};

export type CreateRole = {
  companyId: string;
  code: string;
  name: string;
  description?: string | null;
  isActive: boolean;
};

export type UpdateRole = {
  code: string;
  name: string;
  description?: string | null;
  isActive: boolean;
};

export type RolePermission = {
  id: string;
  roleId: string;
  permissionId: string;
  permissionCode: string;
  permissionName: string;
  dataScope: DataScope;
  createdAt: string;
  updatedAt?: string | null;
};

export type AssignRolePermission = {
  permissionId: string;
  dataScope: DataScope;
};

export type UpdateRolePermission = {
  dataScope: DataScope;
};
