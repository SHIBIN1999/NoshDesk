// ─── Category ────────────────────────────────────────────────────────────────
export interface Category {
  id: string;
  name: string;
  description?: string;
  isActive: boolean;
  createdAt: string;
  updatedAt?: string;
}

export interface CategoryFormData {
  name: string;
  description?: string;
}

// ─── Brand ───────────────────────────────────────────────────────────────────
export interface Brand {
  id: string;
  name: string;
  description?: string;
  isActive: boolean;
  createdAt: string;
  updatedAt?: string;
}

export interface BrandFormData {
  name: string;
  description?: string;
}

// ─── Product ─────────────────────────────────────────────────────────────────
export type ProductType = 'Standard' | 'FreshlyMade' | 'SupplyItem';
export type SellingUnit = 'Piece' | 'Gram' | 'Ml' | 'Plate';

export interface Product {
  id: string;
  name: string;
  productCode: string;
  categoryId: string;
  categoryName: string;
  brandId?: string;
  brandName?: string;
  description?: string;
  hsnCode?: string;
  gstRate: number;
  isActive: boolean;
  variantCount?: number;
  createdAt: string;
  updatedAt?: string;

  // NoshDesk Day 1 additions
  productType: ProductType;
  sellingUnit: SellingUnit;
  sellingPrice: number;
  manualCost?: number;
  netWeight?: number;
  lowStockThreshold: number;
  hasExpiry: boolean;
  defaultShelfLifeDays?: number;
  imageUrl?: string;
  hasActiveRecipe?: boolean;
}

export interface ProductFormData {
  name: string;
  productCode: string;
  categoryId: string;
  brandId?: string;
  description?: string;
  hsnCode?: string;
  gstRate: number;

  // NoshDesk Day 1 additions
  productType: ProductType;
  sellingUnit: SellingUnit;
  sellingPrice: number;
  manualCost?: number;
  netWeight?: number;
  lowStockThreshold: number;
  hasExpiry: boolean;
  defaultShelfLifeDays?: number;
  imageUrl?: string;
}

// ─── ProductVariant ───────────────────────────────────────────────────────────
export interface ProductVariant {
  id: string;
  productId: string;
  productName?: string;
  sku: string;
  size?: string;
  color?: string;
  costPrice: number;
  sellingPrice: number;
  isActive: boolean;
  createdAt: string;
  updatedAt?: string;
}

export interface VariantFormData {
  sku: string;
  size?: string;
  color?: string;
  costPrice: number;
  sellingPrice: number;
}
