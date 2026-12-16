import apiClient from '../../api/apiClient';
import type { CompleteSaleRequest, CompleteSaleResponse } from '../../types/billing';

export const salesService = {
  completeSale: (request: CompleteSaleRequest): Promise<{ data: CompleteSaleResponse }> =>
    apiClient.post('/sales', request),

  getById: (saleId: string): Promise<{ data: CompleteSaleResponse }> =>
    apiClient.get(`/sales/${saleId}`),
};
