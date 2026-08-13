export type User = {
  id: string;
  username: string;
  email?: string | null;
  fullName: string;
  phoneNumber?: string | null;
  companyId: string;
  companyName?: string | null;
  branchId: string;
  branchName?: string | null;
  departmentId?: string | null;
  departmentName?: string | null;
  positionId: string;
  positionName?: string | null;
  isActive: boolean;
  isLocked: boolean;
  isSystemAdmin: boolean;
  createdAt: string;
  updatedAt?: string | null;
};

export type CreateUser = {
  username: string;
  email?: string | null;
  fullName: string;
  phoneNumber?: string | null;
  companyId: string;
  branchId: string;
  departmentId?: string | null;
  positionId: string;
  isActive: boolean;
  password?: string | null;
};

export type UpdateUser = Omit<CreateUser, 'password'> & {
  isLocked: boolean;
};

export type SetPasswordRequest = {
  password: string;
};
