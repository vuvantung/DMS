export type Position = {
  id: string;
  companyId: string;
  code: string;
  name: string;
  description?: string | null;
  isActive: boolean;
  sortOrder: number;
  branchIds: string[];
  departmentIds: string[];
  createdAt: string;
  updatedAt?: string | null;
};

export type CreatePosition = {
  companyId: string;
  code: string;
  name: string;
  description?: string | null;
  isActive: boolean;
  branchIds: string[];
  departmentIds: string[];
};

export type UpdatePosition = CreatePosition & {
  sortOrder: number;
};

export type PositionListParams = {
  companyId?: string;
  branchId?: string;
  departmentId?: string;
  forAssignment?: boolean;
};
