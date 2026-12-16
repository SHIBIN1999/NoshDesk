// NoshDesk Day 1 — types for Raw Materials, Sales Terminals, Team, and Recipe.

// ─── Raw Material ────────────────────────────────────────────────────────────
export interface RawMaterial {
  id: string;
  name: string;
  category: string;
  unit: string;
  reorderLevel: number;
  currentStock: number;
  isLowStock: boolean;
  isActive: boolean;
  createdAt: string;

  // NoshDesk Day 2 additions
  latestLandedCost?: number;
  lastPurchaseDate?: string;
}

export interface RawMaterialFormData {
  name: string;
  category: string;
  unit: string;
  reorderLevel: number;
  isActive?: boolean;
}

// ─── Terminal ────────────────────────────────────────────────────────────────
export type TerminalType = 'CentralWarehouse' | 'Online' | 'PopUp' | 'OwnStore' | 'Partner' | 'Aggregator';

export interface Terminal {
  id: string;
  name: string;
  type: TerminalType;
  location?: string;
  partnerName?: string;
  eventStartDate?: string;
  eventEndDate?: string;
  isActive: boolean;
  createdAt: string;
}

export interface TerminalFormData {
  name: string;
  type: TerminalType;
  location?: string;
  partnerName?: string;
  eventStartDate?: string;
  eventEndDate?: string;
}

// ─── Team (Users) ────────────────────────────────────────────────────────────
export type NoshDeskRole = 'SuperAdmin' | 'Board' | 'Owner' | 'Manager' | 'Salesperson';

export interface TeamUser {
  id: string;
  fullName: string;
  email: string;
  role: NoshDeskRole;
  isActive: boolean;
  primaryTerminalId?: string;
  primaryTerminalName?: string;
  hasPin: boolean;
  createdAt: string;
}

export interface TeamUserFormData {
  fullName: string;
  email: string;
  password: string;
  role: NoshDeskRole;
  primaryTerminalId?: string;
}

// ─── Recipe ──────────────────────────────────────────────────────────────────
export interface RecipeItemData {
  id?: string;
  rawMaterialId: string;
  rawMaterialName?: string;
  quantityRequired: number;
  unit: string;
}

export interface Recipe {
  id: string;
  productId: string;
  version: number;
  standardYield: number;
  packagingCost: number;
  labourHours: number;
  labourRate: number;
  electricityHours: number;
  electricityRate: number;
  overheadPercent: number;
  salesExpensePercent: number;
  marketingExpensePercent: number;
  makingProcess?: string;
  notes?: string;
  calculatedBatchCost: number;
  calculatedUnitCost: number;
  grossMarginPercent: number;
  items: RecipeItemData[];
}

export interface RecipeFormData {
  standardYield: number;
  packagingCost: number;
  labourHours: number;
  labourRate: number;
  electricityHours: number;
  electricityRate: number;
  overheadPercent: number;
  salesExpensePercent: number;
  marketingExpensePercent: number;
  makingProcess?: string;
  notes?: string;
  items: RecipeItemData[];
}

// ═══════════════════════════════════════════════════════════════════════════
// NoshDesk Day 2 — Purchasing, Production Batches, Central Stock, Allocation
// ═══════════════════════════════════════════════════════════════════════════

// ─── Raw Material Waste ──────────────────────────────────────────────────────
export interface RawMaterialWasteFormData {
  quantity: number;
  reason: string;
  wasteDate?: string;
}

export interface RawMaterialWasteResult {
  rawMaterialId: string;
  quantityWasted: number;
  stockBefore: number;
  stockAfter: number;
  lotsAffected: number;
}

// ─── Purchase Lot (Record Purchase) ──────────────────────────────────────────
export interface PurchaseLotItemFormData {
  rawMaterialId: string;
  quantity: number;
  unit: string;
  lineAmount: number;
  expiryDate?: string;
}

export interface PurchaseLotFormData {
  supplierId: string;
  purchaseDate: string;
  invoiceNumber?: string;
  taxAmount: number;
  deliveryCharge: number;
  paidBy?: string;
  notes?: string;
  items: PurchaseLotItemFormData[];
}

export interface PurchaseLotItemResult {
  rawMaterialId: string;
  rawMaterialName: string;
  quantity: number;
  unit: string;
  lineAmount: number;
  baseUnitCost: number;
  allocatedTax: number;
  allocatedDelivery: number;
  landedUnitCost: number;
  stockBefore: number;
  stockAfter: number;
}

export interface PurchaseLotResult {
  id: string;
  supplierName: string;
  purchaseDate: string;
  invoiceNumber?: string;
  subtotal: number;
  taxAmount: number;
  deliveryCharge: number;
  totalAmount: number;
  items: PurchaseLotItemResult[];
}

export interface PurchaseLotListItem {
  id: string;
  supplierName: string;
  purchaseDate: string;
  invoiceNumber?: string;
  taxAmount: number;
  deliveryCharge: number;
  totalAmount: number;
  paidBy?: string;
  lineCount: number;
}

// ─── Production Batch ────────────────────────────────────────────────────────
export interface ProductionBatchFormData {
  productId: string;
  useRecipe: boolean;
  manualUnitCost?: number;
  actualYield: number;
  manufactureDate: string;
  notes?: string;
}

export interface ProductionBatchConsumption {
  rawMaterialId: string;
  rawMaterialName: string;
  quantityConsumed: number;
  unit: string;
  stockBefore: number;
  stockAfter: number;
}

export interface ProductionBatchResult {
  id: string;
  batchCode: string;
  productId: string;
  productName: string;
  actualYield: number;
  manufactureDate: string;
  expiryDate?: string;
  unitCostSnapshot: number;
  totalBatchCost: number;
  centralStockBefore: number;
  centralStockAfter: number;
  consumption: ProductionBatchConsumption[];
}

export interface ProductionBatchListItem {
  id: string;
  batchCode: string;
  productId: string;
  productName: string;
  actualYield: number;
  quantityAvailable: number;
  manufactureDate: string;
  expiryDate?: string;
  unitCostSnapshot: number;
  totalBatchCost: number;
  status: string;
}

// ─── Central Finished Stock ──────────────────────────────────────────────────
export interface CentralProductStock {
  productId: string;
  productName: string;
  sellingUnit: string;
  centralStock: number;
  allocatedStock: number;
  totalAvailable: number;
  isLowStock: boolean;
  batchCount: number;
  nearestExpiry?: string;
}

// ─── Stock Allocation ────────────────────────────────────────────────────────
export interface StockAllocationLineItem {
  stockAllocationLineId: string;
  terminalId: string;
  terminalName: string;
  productId: string;
  productName: string;
  productionBatchId: string;
  batchCode: string;
  allocatedAt: string;
  quantityAllocated: number;
  quantitySold: number;
  quantityReturned: number;
  quantityWasted: number;
  quantityAtTerminal: number;
  isReconciled: boolean;
}

export interface AllocateFormData {
  terminalId: string;
  productionBatchId: string;
  quantity: number;
  notes?: string;
}

export interface ReturnOrWasteFormData {
  stockAllocationLineId: string;
  quantity: number;
  notes?: string;
  reason?: string;
}
