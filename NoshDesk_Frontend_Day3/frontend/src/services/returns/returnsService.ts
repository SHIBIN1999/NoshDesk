// src/services/returns/returnsService.ts
// Phase 5 — Returns, Exchanges & Refunds

import apiClient from '../../api/apiClient';
import type {
  ReturnableItemsResponse,
  ProcessReturnRequest,
  ProcessReturnResponse,
  ProcessExchangeRequest,
  ProcessExchangeResponse,
  RecordRefundRequest,
  RecordRefundResponse,
  ReturnDetail,
  ReturnHistoryResponse,
  ReturnHistoryParams,
} from '../../types/returns';

export const returnsService = {
  // GET /api/returns/invoice/{saleId}/items
  getReturnableItems: async (saleId: string): Promise<ReturnableItemsResponse> => {
    const { data } = await apiClient.get<ReturnableItemsResponse>(
      `/returns/invoice/${saleId}/items`
    );
    return data;
  },

  // POST /api/returns
  processReturn: async (request: ProcessReturnRequest): Promise<ProcessReturnResponse> => {
    const { data } = await apiClient.post<ProcessReturnResponse>('/returns', request);
    return data;
  },

  // POST /api/returns/exchange
  processExchange: async (request: ProcessExchangeRequest): Promise<ProcessExchangeResponse> => {
    const { data } = await apiClient.post<ProcessExchangeResponse>('/returns/exchange', request);
    return data;
  },

  // POST /api/returns/{returnId}/refund
  recordRefund: async (
    returnId: string,
    request: RecordRefundRequest
  ): Promise<RecordRefundResponse> => {
    const { data } = await apiClient.post<RecordRefundResponse>(
      `/returns/${returnId}/refund`,
      request
    );
    return data;
  },

  // GET /api/returns/{id}
  getReturnById: async (id: string): Promise<ReturnDetail> => {
    const { data } = await apiClient.get<ReturnDetail>(`/returns/${id}`);
    return data;
  },

  // GET /api/returns
  getReturnHistory: async (params?: ReturnHistoryParams): Promise<ReturnHistoryResponse> => {
    const { data } = await apiClient.get<ReturnHistoryResponse>('/returns', { params });
    return data;
  },
};
