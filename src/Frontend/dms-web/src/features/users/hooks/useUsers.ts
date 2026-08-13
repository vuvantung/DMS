import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { userApi } from '../api/userApi';
import type {
  CreateUser,
  SetPasswordRequest,
  UpdateUser,
} from '../types/user.types';

export const userKeys = {
  all: ['users'] as const,
  byCompany: (companyId?: string) =>
    ['users', { companyId: companyId ?? null }] as const,
};

export function useUsers(companyId?: string) {
  return useQuery({
    queryKey: userKeys.byCompany(companyId),
    queryFn: () => userApi.getAll(companyId),
  });
}

export function useCreateUser() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (payload: CreateUser) => userApi.create(payload),
    onSuccess: async () => {
      await queryClient.invalidateQueries({ queryKey: userKeys.all });
    },
  });
}

export function useUpdateUser() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({ id, payload }: { id: string; payload: UpdateUser }) =>
      userApi.update(id, payload),
    onSuccess: async () => {
      await queryClient.invalidateQueries({ queryKey: userKeys.all });
    },
  });
}

export function useDeleteUser() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (id: string) => userApi.remove(id),
    onSuccess: async () => {
      await queryClient.invalidateQueries({ queryKey: userKeys.all });
    },
  });
}

export function useSetPassword() {
  return useMutation({
    mutationFn: ({
      id,
      payload,
    }: {
      id: string;
      payload: SetPasswordRequest;
    }) => userApi.setPassword(id, payload),
  });
}
