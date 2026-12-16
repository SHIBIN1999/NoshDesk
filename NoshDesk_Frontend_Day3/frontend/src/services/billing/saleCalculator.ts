export type DiscountType = 'Percentage' | 'Fixed';

export interface SaleLineCalcInput {
  productVariantId: string;
  quantity: number;
  unitPrice: number;
  gstRate: number;
  lineDiscountType?: DiscountType;
  lineDiscountValue?: number;
}

export interface SaleLineCalcResult {
  productVariantId: string;
  lineSubtotal: number;
  lineDiscountAmount: number;
  taxableAmount: number;
  gstRate: number;
  gstAmount: number;
  lineTotal: number;
}

export interface SaleCalculationResult {
  lines: SaleLineCalcResult[];
  subTotal: number;
  itemDiscountTotal: number;
  invoiceDiscountAmount: number;
  taxableTotal: number;
  gstTotal: number;
  grandTotal: number;
}

const round2 = (n: number) => Math.round(n * 100) / 100;
const clamp = (n: number, min: number, max: number) => Math.min(Math.max(n, min), max);

export function calculateLineDiscountAmount(
  lineSubtotal: number,
  discountType?: DiscountType,
  discountValue?: number
): number {
  if (!discountType || !discountValue || discountValue <= 0) return 0;

  const amount =
    discountType === 'Percentage'
      ? lineSubtotal * (clamp(discountValue, 0, 100) / 100)
      : discountValue;

  return clamp(amount, 0, lineSubtotal);
}

/**
 * Mirrors the backend SaleCalculator.CalculateSale exactly (same proportional
 * invoice-discount allocation, same per-line GST-after-discount math). This is a
 * PREVIEW ONLY — the server recalculates authoritatively at checkout (Module 3.7)
 * and is never overridden by this output.
 */
export function calculateSale(
  lines: SaleLineCalcInput[],
  invoiceDiscountType?: DiscountType,
  invoiceDiscountValue?: number
): SaleCalculationResult {
  const lineSubtotals = new Map<string, number>();
  const lineDiscounts = new Map<string, number>();
  const lineTaxableBefore = new Map<string, number>();

  for (const line of lines) {
    const subtotal = line.quantity * line.unitPrice;
    const discount = calculateLineDiscountAmount(subtotal, line.lineDiscountType, line.lineDiscountValue);
    lineSubtotals.set(line.productVariantId, subtotal);
    lineDiscounts.set(line.productVariantId, discount);
    lineTaxableBefore.set(line.productVariantId, subtotal - discount);
  }

  const subTotal = [...lineSubtotals.values()].reduce((a, b) => a + b, 0);
  const itemDiscountTotal = [...lineDiscounts.values()].reduce((a, b) => a + b, 0);
  const preInvoiceDiscountTaxable = [...lineTaxableBefore.values()].reduce((a, b) => a + b, 0);

  const invoiceDiscountAmount = calculateLineDiscountAmount(
    preInvoiceDiscountTaxable,
    invoiceDiscountType,
    invoiceDiscountValue
  );

  const resultLines: SaleLineCalcResult[] = lines.map((line) => {
    const before = lineTaxableBefore.get(line.productVariantId)!;
    const share = preInvoiceDiscountTaxable > 0 ? before / preInvoiceDiscountTaxable : 0;
    const allocated = invoiceDiscountAmount * share;
    const finalTaxable = round2(before - allocated);
    const gstAmount = round2(finalTaxable * (line.gstRate / 100));

    return {
      productVariantId: line.productVariantId,
      lineSubtotal: lineSubtotals.get(line.productVariantId)!,
      lineDiscountAmount: lineDiscounts.get(line.productVariantId)!,
      taxableAmount: finalTaxable,
      gstRate: line.gstRate,
      gstAmount,
      lineTotal: round2(finalTaxable + gstAmount),
    };
  });

  const taxableTotal = round2(subTotal - itemDiscountTotal - invoiceDiscountAmount);
  const gstTotal = round2(resultLines.reduce((sum, l) => sum + l.gstAmount, 0));
  const grandTotal = round2(taxableTotal + gstTotal);

  return {
    lines: resultLines,
    subTotal: round2(subTotal),
    itemDiscountTotal: round2(itemDiscountTotal),
    invoiceDiscountAmount: round2(invoiceDiscountAmount),
    taxableTotal,
    gstTotal,
    grandTotal,
  };
}
