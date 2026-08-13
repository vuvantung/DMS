export type MyProfile = {
  id: string;
  username: string;
  email?: string | null;
  fullName: string;
  phoneNumber?: string | null;
  address?: string | null;
  citizenId?: string | null;
  avatarUrl?: string | null;
  companyId: string;
  companyName?: string | null;
  branchId: string;
  branchName?: string | null;
  departmentId?: string | null;
  departmentName?: string | null;
  positionId: string;
  positionName?: string | null;
};

export type UpdateMyProfileRequest = {
  fullName: string;
  email?: string | null;
  phoneNumber?: string | null;
  address?: string | null;
  citizenId?: string | null;
};

export type UpdateMyAvatarRequest = {
  avatarUrl?: string | null;
};

export type ChangeMyPasswordRequest = {
  currentPassword: string;
  newPassword: string;
};

export type ProfileTab = 'info' | 'password';
