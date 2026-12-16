import apiClient from '../../api/apiClient';
import type { Terminal, TerminalFormData } from '../../types/noshdesk';

const BASE = '/terminals';

export const terminalService = {
  getAll: (isActive = true): Promise<{ data: Terminal[] }> =>
    apiClient.get(BASE, { params: { isActive } }),

  create: (data: TerminalFormData): Promise<{ data: Terminal }> =>
    apiClient.post(BASE, data),
};
