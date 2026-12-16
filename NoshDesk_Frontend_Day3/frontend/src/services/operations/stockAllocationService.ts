import apiClient from '../../api/apiClient';
import type { StockAllocationLineItem, AllocateFormData, ReturnOrWasteFormData } from '../../types/noshdesk';

const BASE = '/stockallocations';

export const stockAllocationService = {
  getAll: (params?: { terminalId?: string; currentOnly?: boolean }): Promise<{ data: StockAllocationLineItem[] }> =>
    apiClient.get(BASE, { params }),

  allocate: (data: AllocateFormData): Promise<{ data: unknown }> =>
    apiClient.post(`${BASE}/allocate`, data),

  returnStock: (data: ReturnOrWasteFormData): Promise<{ data: unknown }> =>
    apiClient.post(`${BASE}/return`, data),

  wasteStock: (data: ReturnOrWasteFormData): Promise<{ data: unknown }> =>
    apiClient.post(`${BASE}/waste`, data),
};
