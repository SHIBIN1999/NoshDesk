import apiClient from '../../api/apiClient';
import type { ProductionBatchFormData, ProductionBatchResult, ProductionBatchListItem } from '../../types/noshdesk';

const BASE = '/productionbatches';

export const productionBatchService = {
  getAll: (productId?: string): Promise<{ data: ProductionBatchListItem[] }> =>
    apiClient.get(BASE, { params: { productId } }),

  create: (data: ProductionBatchFormData): Promise<{ data: ProductionBatchResult }> =>
    apiClient.post(BASE, data),
};
