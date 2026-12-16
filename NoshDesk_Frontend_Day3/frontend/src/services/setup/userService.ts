import apiClient from '../../api/apiClient';
import type { TeamUser, TeamUserFormData } from '../../types/noshdesk';

const BASE = '/users';

export const userService = {
  getAll: (isActive?: boolean): Promise<{ data: TeamUser[] }> =>
    apiClient.get(BASE, { params: { isActive } }),

  create: (data: TeamUserFormData): Promise<{ data: TeamUser }> =>
    apiClient.post(BASE, data),
};
