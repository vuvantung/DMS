export type NavigationMenuDto = {
  id: string;
  code: string;
  name: string;
  path?: string | null;
  icon?: string | null;
  sortOrder: number;
  children: NavigationMenuDto[];
};

export type NavigationGroupDto = {
  id: string;
  code: string;
  name: string;
  sortOrder: number;
  menus: NavigationMenuDto[];
};

export type FunctionGroup = {
  id: string;
  code: string;
  name: string;
  description?: string | null;
  sortOrder: number;
  isActive: boolean;
  createdAt: string;
  updatedAt?: string | null;
};

export type CreateFunctionGroup = {
  code: string;
  name: string;
  description?: string | null;
  sortOrder: number;
  isActive: boolean;
};

export type UpdateFunctionGroup = CreateFunctionGroup;

export type Menu = {
  id: string;
  functionGroupId: string;
  functionGroupName: string;
  parentMenuId?: string | null;
  code: string;
  name: string;
  path?: string | null;
  icon?: string | null;
  sortOrder: number;
  isActive: boolean;
  permissionIds?: string[] | null;
  permissionCodes?: string[] | null;
  createdAt: string;
  updatedAt?: string | null;
};

export type CreateMenu = {
  functionGroupId: string;
  parentMenuId?: string | null;
  code: string;
  name: string;
  path?: string | null;
  icon?: string | null;
  sortOrder: number;
  isActive: boolean;
};

export type UpdateMenu = {
  parentMenuId?: string | null;
  code: string;
  name: string;
  path?: string | null;
  icon?: string | null;
  sortOrder: number;
  isActive: boolean;
};

export type MenuPermission = {
  id: string;
  menuId: string;
  permissionId: string;
  permissionCode: string;
  permissionName: string;
  createdAt?: string;
  updatedAt?: string | null;
};

export type AssignMenuPermission = {
  permissionId: string;
};
