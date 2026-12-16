import apiClient from '../../api/apiClient';
import type { CentralProductStock } from '../../types/noshdesk';

export const centralStockService = {
  getAll: (): Promise<{ data: CentralProductStock[] }> =>
    apiClient.get('/inventory/central-products'),
};
