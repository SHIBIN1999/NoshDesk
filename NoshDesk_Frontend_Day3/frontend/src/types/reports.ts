// src/types/reports.ts
// Phase 6 — TypeScript types for all reporting endpoints.
// Matches the C# response DTOs exactly.

// ── 6.1 Dashboard ─────────────────────────────────────────────────────────────

export interface DashboardSummary {
  totalActiveProducts:  number;
  totalActiveCustomers: number;

  todaySales:        number;
  todayInvoiceCount: number;

  weekSales:        number;
  weekInvoiceCount: number;

  monthSales:        number;
  monthInvoiceCount: number;

  lowStockAlertCount: number;

  monthReturnCount: number;
  monthReturnValue: number;
  monthNetSales:    number;
}

// ── 6.2 Sales Report ──────────────────────────────────────────────────────────

export interface PaymentModeSplit {
  paymentMode: string;
  count:       number;
  amount:      number;
}

export interface SalesReportPeriodRow {
  periodLabel:   string;
  invoiceCount:  number;
  grossRevenue:  number;
  totalDiscount: number;
  totalTax:      number;
  returnValue:   number;
  netSales:      number;
}

export interface SalesReport {
  fromDate:        string;
  toDate:          string;
  groupBy:         string;
  invoiceCount:    number;
  grossRevenue:    number;
  totalDiscount:   number;
  totalTax:        number;
  returnValue:     number;
  returnCount:     number;
  netSales:        number;
  paymentSplit:    PaymentModeSplit[];
  periodBreakdown: SalesReportPeriodRow[];
}

// ── 6.3 Inventory — Stock Movement ───────────────────────────────────────────

export interface StockMovementSummaryItem {
  productVariantId: string;
  productName:      string;
  sku:              string;
  size?:            string;
  color?:           string;
  categoryName:     string;
  currentStockOnHand: number;
  unitsStockIn:     number;
  unitsAdjusted:    number;
  unitsSoldOut:     number;
  unitsReturnedIn:  number;
  netMovement:      number;
}

export interface StockMovementSummaryResponse {
  fromDate?: string;
  toDate?:   string;
  items:     StockMovementSummaryItem[];
}

// ── 6.4 Product Analytics ─────────────────────────────────────────────────────

export interface ProductPerformanceItem {
  productId:       string;
  productName:     string;
  productCode:     string;
  categoryName:    string;
  unitsSold:       number;
  unitsReturned:   number;
  netUnitsSold:    number;
  grossRevenue:    number;
  returnValue:     number;
  netRevenue:      number;
  revenueSharePct: number;
}

export interface CategoryPerformanceItem {
  categoryId:      string;
  categoryName:    string;
  productCount:    number;
  unitsSold:       number;
  grossRevenue:    number;
  netRevenue:      number;
  revenueSharePct: number;
}

export interface VariantPerformanceItem {
  productVariantId: string;
  productName:      string;
  sku:              string;
  size?:            string;
  color?:           string;
  unitsSold:        number;
  netUnitsSold:     number;
  netRevenue:       number;
}

export interface ProductAnalyticsResponse {
  fromDate:            string;
  toDate:              string;
  topProducts:         ProductPerformanceItem[];
  slowProducts:        ProductPerformanceItem[];
  categoryPerformance: CategoryPerformanceItem[];
  variantPerformance:  VariantPerformanceItem[];
}

// ── 6.5 Customer Analytics ───────────────────────────────────────────────────

export interface CustomerAnalyticsItem {
  customerId:          string;
  customerName:        string;
  mobileNumber:        string;
  invoiceCount:        number;
  totalSpend:          number;
  averageInvoiceValue: number;
  lastPurchaseDate:    string;
  isRepeat:            boolean;
}

export interface CustomerAnalyticsResponse {
  fromDate:                    string;
  toDate:                      string;
  totalCustomersWithPurchases: number;
  repeatCustomerCount:         number;
  topCustomers:                CustomerAnalyticsItem[];
  repeatCustomers:             CustomerAnalyticsItem[];
}
