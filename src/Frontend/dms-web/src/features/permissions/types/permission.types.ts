export type Action = {
  id: string;
  code: string;
  name: string;
  description?: string | null;
  sortOrder: number;
  isActive: boolean;
  createdAt: string;
  updatedAt?: string | null;
};

export type Permission = {
  id: string;
  code: string;
  name: string;
  module: string;
  actionId: string;
  actionCode: string;
  actionName: string;
  description?: string | null;
  isActive: boolean;
  createdAt: string;
  updatedAt?: string | null;
};
