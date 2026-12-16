import apiClient from '../../api/apiClient';
import type {
  Customer,
  CustomerFormData,
  CustomerPurchaseHistoryItem,
  CustomerSpendingSummary,
} from '../../types/customer';

const BASE = '/customers';

export const customerService = {
  getAll: (searchTerm?: string, isActive = true): Promise<{ data: Customer[] }> =>
    apiClient.get(BASE, { params: { searchTerm, isActive } }),

  getById: (id: string): Promise<{ data: Customer }> =>
    apiClient.get(`${BASE}/${id}`),

  create: (data: CustomerFormData): Promise<{ data: Customer }> =>
    apiClient.post(BASE, data),

  update: (id: string, data: CustomerFormData): Promise<{ data: Customer }> =>
    apiClient.put(`${BASE}/${id}`, data),

  getPurchaseHistory: (id: string): Promise<{ data: CustomerPurchaseHistoryItem[] }> =>
    apiClient.get(`${BASE}/${id}/purchase-history`),

  getSpendingSummary: (id: string): Promise<{ data: CustomerSpendingSummary }> =>
    apiClient.get(`${BASE}/${id}/spending-summary`),
};
