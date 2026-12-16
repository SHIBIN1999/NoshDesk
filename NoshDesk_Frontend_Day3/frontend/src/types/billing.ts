// ─── Product Search (Module 3.1) ──────────────────────────────────────────────
export interface SellableProductSearchResult {
  productVariantId: string;
  productId: string;
  productName: string;
  productCode: string;
  sku: string;
  size?: string;
  color?: string;
  categoryName: string;
  sellingPrice: number;
  gstRate: number;
  quantityAvailable: number;
}

// ─── Billing Cart (3.2) + Discount Engine (3.3) + GST (3.4) ───────────────────
export type DiscountType = 'Percentage' | 'Fixed';

// Client-side only — not persisted to the backend until checkout (Module 3.7).
export interface CartItem {
  productVariantId: string;
  productName: string;
  sku: string;
  size?: string;
  color?: string;
  sellingPrice: number;
  gstRate: number;
  quantityAvailable: number;
  quantity: number;
  lineDiscountType?: DiscountType;
  lineDiscountValue?: number;
}

export interface InvoiceDiscount {
  type?: DiscountType;
  value?: number;
}

// ─── Payment Processing (Module 3.5) ───────────────────────────────────────────
export type PaymentMode = 'Cash' | 'UPI' | 'Card';

export interface PaymentSplitEntry {
  id: string; // client-side only, for React keys
  paymentMode: PaymentMode;
  amount: number;
  referenceNumber?: string;
}

// ─── Invoice display shape (used by InvoiceView) ───────────────────────────────
export interface InvoicePreview {
  saleId: string;
  invoiceNumber: string;
  invoiceDate: string;
  customerName?: string;  // Phase 4 — optional linked customer name
  items: {
    productName: string;
    sku: string;
    quantity: number;
    unitPrice: number;
    lineDiscountAmount: number;
    taxableAmount: number;
    gstRate: number;
    gstAmount: number;
    lineTotal: number;
  }[];
  subTotal: number;
  itemDiscountTotal: number;
  invoiceDiscountAmount: number;
  taxableTotal: number;
  gstTotal: number;
  grandTotal: number;
  payments: PaymentSplitEntry[];
}

// ─── Complete Sale (Module 3.7) — the real backend request/response ───────────
export interface CompleteSaleLineRequest {
  productVariantId: string;
  quantity: number;
  lineDiscountType?: DiscountType;
  lineDiscountValue?: number;
}

export interface CompleteSalePaymentRequest {
  paymentMode: PaymentMode;
  amount: number;
  referenceNumber?: string;
}

export interface CompleteSaleRequest {
  // Phase 4 — optional customer link. Undefined = walk-in.
  customerId?: string;
  customerReference?: string;
  items: CompleteSaleLineRequest[];
  invoiceDiscountType?: DiscountType;
  invoiceDiscountValue?: number;
  payments: CompleteSalePaymentRequest[];
}

export interface CompleteSaleItemResponse {
  productName: string;
  sku: string;
  quantity: number;
  unitPrice: number;
  lineDiscountAmount: number;
  taxableAmount: number;
  gstRate: number;
  gstAmount: number;
  lineTotal: number;
}

export interface CompleteSaleResponse {
  saleId: string;
  invoiceNumber: string;
  invoiceDate: string;
  customerId?: string;      // Phase 4
  customerName?: string;    // Phase 4
  items: CompleteSaleItemResponse[];
  subTotal: number;
  itemDiscountTotal: number;
  invoiceDiscountAmount: number;
  taxableTotal: number;
  gstTotal: number;
  grandTotal: number;
}
