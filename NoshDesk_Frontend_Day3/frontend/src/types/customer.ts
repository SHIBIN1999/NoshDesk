// ─── Customer (Phase 4) ───────────────────────────────────────────────────────

export interface Customer {
  id: string;
  name: string;
  mobileNumber: string;
  email?: string;
  address?: string;
  isActive: boolean;
  totalPurchases: number;
  totalSpend: number;
  createdAt: string;
  updatedAt?: string;
}

export interface CustomerFormData {
  name: string;
  mobileNumber: string;
  email?: string;
  address?: string;
}

// ─── Purchase History ─────────────────────────────────────────────────────────

export interface CustomerPurchaseHistoryItem {
  saleId: string;
  invoiceNumber: string;
  invoiceDate: string;
  grandTotal: number;
  itemCount: number;
  paymentSummary: string;
}

// ─── Spending Summary ─────────────────────────────────────────────────────────

export interface CustomerSpendingSummary {
  customerId: string;
  customerName: string;
  invoiceCount: number;
  totalSpend: number;
  averageInvoiceValue: number;
  lastPurchaseDate?: string;
}

// ─── Customer search result (lightweight, for POS picker) ────────────────────

export interface CustomerSearchResult {
  id: string;
  name: string;
  mobileNumber: string;
  email?: string;
}
