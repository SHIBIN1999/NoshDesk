import apiClient from '../../api/apiClient';
import type {
  SupplierListItem,
  SupplierDetail,
  SupplierFormData,
  SupplierPurchaseHistoryItem,
  SupplierSearchParams,
} from '../../types/supplier';

export const supplierService = {

  getAll: async (params?: SupplierSearchParams): Promise<SupplierListItem[]> => {
    const response = await apiClient.get('/suppliers', { params });
    return response.data;
  },

  getById: async (supplierId: string): Promise<SupplierDetail> => {
    const response = await apiClient.get(`/suppliers/${supplierId}`);
    return response.data;
  },

  create: async (data: SupplierFormData): Promise<SupplierListItem> => {
    const response = await apiClient.post('/suppliers', data);
    return response.data;
  },

  update: async (supplierId: string, data: SupplierFormData): Promise<SupplierListItem> => {
    const response = await apiClient.put(`/suppliers/${supplierId}`, data);
    return response.data;
  },

  deactivate: async (supplierId: string): Promise<void> => {
    await apiClient.put(`/suppliers/${supplierId}/deactivate`);
  },

  getPurchaseHistory: async (supplierId: string): Promise<SupplierPurchaseHistoryItem[]> => {
    const response = await apiClient.get(`/suppliers/${supplierId}/purchase-history`);
    return response.data;
  },
};
