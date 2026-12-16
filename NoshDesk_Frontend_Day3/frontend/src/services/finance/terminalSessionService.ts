import apiClient from '../../api/apiClient';
import type { TerminalSession, TerminalSessionFormData, TerminalSessionCloseFormData } from '../../types/noshdeskDay3';

const BASE = '/terminalsessions';

export const terminalSessionService = {
  getAll: (params?: { terminalId?: string; currentOnly?: boolean }): Promise<{ data: TerminalSession[] }> =>
    apiClient.get(BASE, { params }),

  open: (data: TerminalSessionFormData): Promise<{ data: TerminalSession }> =>
    apiClient.post(`${BASE}/open`, data),

  close: (data: TerminalSessionCloseFormData): Promise<{ data: TerminalSession }> =>
    apiClient.post(`${BASE}/close`, data),
};
