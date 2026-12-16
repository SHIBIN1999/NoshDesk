import type { PaymentSplitEntry } from '../../types/billing';

export function getReconciliationError(grandTotal: number, splits: PaymentSplitEntry[]): string | null {
  if (splits.length === 0) return 'At least one payment is required.';
  if (splits.some((s) => s.amount <= 0)) return 'Each payment split must be a positive amount.';

  const sum = splits.reduce((acc, s) => acc + s.amount, 0);
  const diff = sum - grandTotal;

  if (diff > 0.01) return `Payment total (₹${sum.toFixed(2)}) exceeds the grand total (₹${grandTotal.toFixed(2)}) by ₹${diff.toFixed(2)}.`;
  if (diff < -0.01) return `Payment total (₹${sum.toFixed(2)}) is short of the grand total (₹${grandTotal.toFixed(2)}) by ₹${Math.abs(diff).toFixed(2)}.`;

  return null;
}

export function isReconciled(grandTotal: number, splits: PaymentSplitEntry[]): boolean {
  return getReconciliationError(grandTotal, splits) === null;
}
