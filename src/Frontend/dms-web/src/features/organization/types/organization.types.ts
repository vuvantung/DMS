export type Company = {
  id: string;
  code: string;
  name: string;
  description?: string | null;
  isActive: boolean;
  createdAt: string;
  updatedAt?: string | null;
};

export type CreateCompany = {
  code: string;
  name: string;
  description?: string | null;
  isActive: boolean;
};

export type UpdateCompany = CreateCompany;

export type Branch = {
  id: string;
  companyId: string;
  code: string;
  name: string;
  description?: string | null;
  isActive: boolean;
  sortOrder: number;
  createdAt: string;
  updatedAt?: string | null;
};

export type CreateBranch = {
  companyId: string;
  code: string;
  name: string;
  description?: string | null;
  isActive: boolean;
};

export type UpdateBranch = CreateBranch & {
  sortOrder: number;
};

export type Department = {
  id: string;
  branchId: string;
  code: string;
  name: string;
  description?: string | null;
  isActive: boolean;
  sortOrder: number;
  createdAt: string;
  updatedAt?: string | null;
};

export type CreateDepartment = {
  branchId: string;
  code: string;
  name: string;
  description?: string | null;
  isActive: boolean;
};

export type UpdateDepartment = CreateDepartment & {
  sortOrder: number;
};

export type OrgNodeType = 'company' | 'branch' | 'department';

export type OrgSelection = {
  type: OrgNodeType;
  id: string;
  companyId?: string;
  branchId?: string;
  departmentId?: string;
};
