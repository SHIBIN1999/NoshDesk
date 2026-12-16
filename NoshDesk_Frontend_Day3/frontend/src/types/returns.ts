// ─────────────────────────────────────────────────────────────────────────────
// BoutiquePOS Phase 5 — Returns, Exchanges & Refunds
// src/types/returns.ts
// ─────────────────────────────────────────────────────────────────────────────

export type ReturnStatus = 'Pending' | 'Approved' | 'Refunded';
export type RefundMode   = 'Cash' | 'UPI' | 'StoreCredit';
export type MovementType = 'StockEntry' | 'Adjustment' | 'Sale' | 'SaleReturn' | 'Exchange';

// ── Returnable items (GET /returns/invoice/{saleId}/items) ────────────────────

export interface ReturnableItem {
  saleItemId: string;
  productVariantId: string;
  productName: string;
  sku: string;
  size?: string;
  color?: string;
  soldQuantity: number;
  alreadyReturnedQuantity: number;
  returnableQuantity: number;
  unitPrice: number;
  maxRefundableAmount: number;
}

export interface ReturnableItemsResponse {
  saleId: string;
  invoiceNumber: string;
  saleDate: string;
  customerName?: string;
  originalTotal: number;
  items: ReturnableItem[];
  maxTotalRefundable: number;
}

// ── Process Return (POST /returns) ────────────────────────────────────────────

export interface ReturnItemInput {
  saleItemId: string;
  returnQuantity: number;
}

export interface ProcessReturnRequest {
  originalSaleId: string;
  items: ReturnItemInput[];
  returnReason: string;
  notes?: string;
}

export interface ProcessReturnItemResponse {
  saleReturnItemId: string;
  productVariantId: string;
  productName: string;
  sku: string;
  returnQuantity: number;
  unitPrice: number;
  lineTotal: number;
}

export interface ProcessReturnResponse {
  saleReturnId: string;
  originalSaleId: string;
  invoiceNumber: string;
  returnDate: string;
  status: ReturnStatus;
  totalRefundableAmount: number;
  returnReason: string;
  items: ProcessReturnItemResponse[];
}

// ── Process Exchange (POST /returns/exchange) ─────────────────────────────────

export interface ProcessExchangeRequest {
  originalSaleId: string;
  returnItems: ReturnItemInput[];
  replacementProductVariantId: string;
  replacementQuantity: number;
  returnReason: string;
  notes?: string;
}

export interface ProcessExchangeResponse {
  saleReturnId: string;
  exchangeTransactionId: string;
  originalSaleId: string;
  invoiceNumber: string;
  returnDate: string;
  status: ReturnStatus;
  returnedItemsValue: number;
  replacementItemValue: number;
  differenceAmount: number;       // positive = customer pays more, negative = store owes
  replacementSku: string;
  replacementProductName: string;
  replacementQuantity: number;
  replacementUnitPrice: number;
  returnedItems: ProcessReturnItemResponse[];
}

// ── Record Refund (POST /returns/{id}/refund) ─────────────────────────────────

export interface RecordRefundRequest {
  refundMode: RefundMode;
  refundAmount: number;
  referenceNumber?: string;
}

export interface RecordRefundResponse {
  refundTransactionId: string;
  saleReturnId: string;
  refundMode: RefundMode;
  refundAmount: number;
  referenceNumber?: string;
  refundedAt: string;
  updatedStatus: ReturnStatus;
}

// ── Return detail (GET /returns/{id}) ────────────────────────────────────────

export interface ReturnItemDetail {
  saleReturnItemId: string;
  productVariantId: string;
  productName: string;
  sku: string;
  size?: string;
  color?: string;
  returnQuantity: number;
  unitPrice: number;
  lineTotal: number;
}

export interface ExchangeDetail {
  exchangeTransactionId: string;
  replacementProductVariantId: string;
  replacementSku: string;
  replacementProductName: string;
  replacementQuantity: number;
  replacementUnitPrice: number;
  differenceAmount: number;
}

export interface RefundDetail {
  refundTransactionId: string;
  refundMode: RefundMode;
  refundAmount: number;
  referenceNumber?: string;
  refundedAt: string;
}

export interface ReturnLedgerEntry {
  returnLedgerId: string;
  productVariantId: string;
  sku: string;
  quantity: number;
  unitPrice: number;
  lineRefundAmount: number;
  movementType: MovementType;
  inventoryLedgerId: string;
  occurredAt: string;
}

export interface ReturnDetail {
  saleReturnId: string;
  originalSaleId: string;
  invoiceNumber: string;
  returnDate: string;
  status: ReturnStatus;
  returnReason: string;
  notes?: string;
  totalRefundableAmount: number;
  isExchange: boolean;
  items: ReturnItemDetail[];
  exchange?: ExchangeDetail;
  refund?: RefundDetail;
  ledgerEntries: ReturnLedgerEntry[];
}

// ── Return history (GET /returns) ─────────────────────────────────────────────

export interface ReturnSummary {
  saleReturnId: string;
  originalSaleId: string;
  invoiceNumber: string;
  returnDate: string;
  status: ReturnStatus;
  isExchange: boolean;
  totalRefundableAmount: number;
  refundedAmount?: number;
  refundMode?: string;
  returnReason: string;
  itemCount: number;
}

export interface ReturnHistoryResponse {
  returns: ReturnSummary[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
}

export interface ReturnHistoryParams {
  fromDate?: string;
  toDate?: string;
  invoiceNumber?: string;
  status?: ReturnStatus;
  page?: number;
  pageSize?: number;
}
