import apiClient from '../../api/apiClient';
import type { CreditReceivable, CreditSummary, CreditCollectFormData } from '../../types/noshdeskDay3';

const BASE = '/creditreceivables';

export const creditReceivableService = {
  getAll: (outstandingOnly = true): Promise<{ data: CreditReceivable[] }> =>
    apiClient.get(BASE, { params: { outstandingOnly } }),

  getSummary: (): Promise<{ data: CreditSummary }> =>
    apiClient.get(`${BASE}/summary`),

  collect: (data: CreditCollectFormData): Promise<{ data: unknown }> =>
    apiClient.post(`${BASE}/collect`, data),
};
