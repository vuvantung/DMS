export type LoginRequest = {
  username: string;
  password: string;
  rememberMe?: boolean;
};

export type LoginResponse = {
  userId: string;
  username: string;
  fullName: string;
  companyId: string;
  isSystemAdmin: boolean;
  sessionId: string;
  expiresAtUtc: string;
};

export type CurrentUser = {
  id: string;
  username: string;
  fullName: string;
  email?: string | null;
  avatarUrl?: string | null;
  companyId: string;
  companyName?: string | null;
  branchId: string;
  departmentId?: string | null;
  positionId: string;
  isSystemAdmin: boolean;
  sessionId: string;
  permissions: string[];
};

export type CsrfResponse = {
  token: string;
};
