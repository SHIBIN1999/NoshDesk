// NoshDesk Day 3 — Terminal Sessions, POS Sale, Credit, Expenses, Dashboard, Daily Report.

// ─── Terminal Sessions ────────────────────────────────────────────────────────
export interface TerminalSessionFormData {
  terminalId: string;
  openingFloat: number;
}

export interface TerminalSessionCloseFormData {
  terminalSessionId: string;
  countedCash: number;
  closingNote?: string;
}

export interface TerminalSession {
  id: string;
  terminalId: string;
  terminalName: string;
  businessDate: string;
  openedByName?: string;
  openingFloat: number;
  openedAt: string;
  cashIn: number;
  cashOut: number;
  withdrawals: number;
  expectedCash: number;
  countedCash?: number;
  difference?: number;
  closedAt?: string;
  status: string;
}

// ─── POS Sale ────────────────────────────────────────────────────────────────
export interface NoshDeskSaleLine {
  productId: string;
  quantity: number;
  lineDiscountAmount: number;
  isGift: boolean;
  isSample: boolean;
}

export interface NoshDeskSalePayment {
  paymentMode: 'Cash' | 'EWallet' | 'BankTransfer';
  amount: number;
  referenceNumber?: string;
}

export interface NoshDeskSaleFormData {
  terminalId: string;
  items: NoshDeskSaleLine[];
  saleMode: 'PaidNow' | 'Credit';
  customerReference?: string;
  creditDays?: number;
  deliveryCharge: number;
  extraCharge: number;
  payments: NoshDeskSalePayment[];
}

export interface NoshDeskSaleItemResult {
  productName: string;
  quantity: number;
  unitPrice: number;
  lineDiscountAmount: number;
  lineTotal: number;
  isGift: boolean;
  isSample: boolean;
  costSnapshot?: number;
}

export interface NoshDeskSaleResult {
  saleId: string;
  invoiceNumber: string;
  invoiceDate: string;
  terminalName: string;
  saleMode: string;
  items: NoshDeskSaleItemResult[];
  subTotal: number;
  itemDiscountTotal: number;
  deliveryCharge: number;
  extraCharge: number;
  grandTotal: number;
  amountPaid: number;
  amountOutstanding: number;
  creditDueDate?: string;
}

// ─── Credit ──────────────────────────────────────────────────────────────────
export interface CreditReceivable {
  id: string;
  saleId: string;
  invoiceNumber: string;
  customerReference?: string;
  terminalName: string;
  saleDate: string;
  originalAmount: number;
  collectedAmount: number;
  balance: number;
  dueDate?: string;
  isOverdue: boolean;
  status: string;
}

export interface CreditSummary {
  totalInvoiced: number;
  totalCollected: number;
  totalOutstanding: number;
  overdue: number;
  dueThisWeek: number;
}

export interface CreditCollectFormData {
  creditReceivableId: string;
  amount: number;
  notes?: string;
}

// ─── Expenses ────────────────────────────────────────────────────────────────
export interface ExpenseFormData {
  expenseDate: string;
  scope: 'Terminal' | 'Common';
  terminalId?: string;
  category: string;
  amount: number;
  paidBy?: string;
  notes?: string;
  classification: 'Cogs' | 'Opex';
}

export interface Expense {
  id: string;
  expenseDate: string;
  scope: string;
  terminalName?: string;
  category: string;
  amount: number;
  paidBy?: string;
  notes?: string;
  classification: string;
}

// ─── Dashboard ───────────────────────────────────────────────────────────────
export interface DashboardAlert {
  type: string;
  message: string;
  count: number;
}

export interface NoshDeskDashboard {
  todayRevenue: number;
  yesterdayRevenue: number;
  thisWeekRevenue: number;
  transactionsToday: number;
  cashToday: number;
  eWalletToday: number;
  bankToday: number;
  grossProfitEstimateToday?: number;
  alerts: DashboardAlert[];
}

// ─── Daily Report ────────────────────────────────────────────────────────────
export interface DailyReportSaleRow {
  saleId: string;
  invoiceNumber: string;
  time: string;
  terminalName: string;
  sellerName: string;
  saleMode: string;
  grandTotal: number;
  customerReference?: string;
}

export interface DailyReport {
  date: string;
  revenue: number;
  transactions: number;
  averageInvoice: number;
  discounts: number;
  cashTotal: number;
  eWalletTotal: number;
  bankTotal: number;
  creditTotal: number;
  grossProfitEstimate?: number;
  salesLog: DailyReportSaleRow[];
}
