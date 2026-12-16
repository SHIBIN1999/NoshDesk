import apiClient from '../../api/apiClient';
import type { PurchaseLotFormData, PurchaseLotResult, PurchaseLotListItem } from '../../types/noshdesk';

const BASE = '/purchaselots';

export const purchaseLotService = {
  getAll: (): Promise<{ data: PurchaseLotListItem[] }> => apiClient.get(BASE),

  create: (data: PurchaseLotFormData): Promise<{ data: PurchaseLotResult }> =>
    apiClient.post(BASE, data),
};
