// src/services/reports/reportsService.ts
// Phase 6 — All reporting API calls. Uses the shared apiClient (tenant header auto-attached).

import apiClient from '../../api/apiClient';
import type {
  DashboardSummary,
  SalesReport,
  StockMovementSummaryResponse,
  ProductAnalyticsResponse,
  CustomerAnalyticsResponse,
} from '../../types/reports';

// ── 6.1 Dashboard ─────────────────────────────────────────────────────────────

export const dashboardService = {
  getSummary: async (): Promise<DashboardSummary> => {
    const { data } = await apiClient.get<DashboardSummary>('/dashboard/summary');
    return data;
  },
};

// ── 6.2 Sales Report ──────────────────────────────────────────────────────────

export interface SalesReportParams {
  fromDate: string;   // yyyy-MM-dd
  toDate:   string;
  groupBy?: 'Daily' | 'Weekly' | 'Monthly';
}

export const salesReportService = {
  getReport: async (params: SalesReportParams): Promise<SalesReport> => {
    const { data } = await apiClient.get<SalesReport>('/reports/sales', { params });
    return data;
  },
};

// ── 6.3 Inventory — Stock Movement ───────────────────────────────────────────

export interface StockMovementParams {
  fromDate?: string;
  toDate?:   string;
}

export const inventoryReportService = {
  getStockMovement: async (params?: StockMovementParams): Promise<StockMovementSummaryResponse> => {
    const { data } = await apiClient.get<StockMovementSummaryResponse>(
      '/reports/stock-movement',
      { params }
    );
    return data;
  },
};

// ── 6.4 Product Analytics ─────────────────────────────────────────────────────

export interface ProductAnalyticsParams {
  fromDate: string;
  toDate:   string;
  topN?:    number;
}

export const productAnalyticsService = {
  getAnalytics: async (params: ProductAnalyticsParams): Promise<ProductAnalyticsResponse> => {
    const { data } = await apiClient.get<ProductAnalyticsResponse>(
      '/reports/products',
      { params }
    );
    return data;
  },
};

// ── 6.5 Customer Analytics ───────────────────────────────────────────────────

export interface CustomerAnalyticsParams {
  fromDate: string;
  toDate:   string;
  topN?:    number;
}

export const customerAnalyticsService = {
  getAnalytics: async (params: CustomerAnalyticsParams): Promise<CustomerAnalyticsResponse> => {
    const { data } = await apiClient.get<CustomerAnalyticsResponse>(
      '/reports/customers',
      { params }
    );
    return data;
  },
};
