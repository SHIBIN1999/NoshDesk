import type { CartItem, DiscountType } from '../../types/billing';
import { calculateLineDiscountAmount } from '../../services/billing/saleCalculator';

interface BillingCartPanelProps {
  items: CartItem[];
  onUpdateQuantity: (productVariantId: string, quantity: number) => void;
  onRemove: (productVariantId: string) => void;
  onUpdateLineDiscount: (productVariantId: string, type?: DiscountType, value?: number) => void;
}

export default function BillingCartPanel({
  items,
  onUpdateQuantity,
  onRemove,
  onUpdateLineDiscount,
}: BillingCartPanelProps) {
  const subtotal = items.reduce((sum, item) => sum + item.sellingPrice * item.quantity, 0);

  const handleQuantityChange = (item: CartItem, rawValue: string) => {
    const parsed = parseInt(rawValue, 10);
    if (isNaN(parsed)) return;
    const clamped = Math.max(1, Math.min(parsed, item.quantityAvailable));
    onUpdateQuantity(item.productVariantId, clamped);
  };

  return (
    <div style={{ display: 'flex', flexDirection: 'column', height: '100%' }}>
      <h3 style={{ fontSize: '16px', fontWeight: 600, margin: '0 0 12px 0', color: 'var(--rs-neutral-900)' }}>
        Cart
      </h3>

      <div style={{ flex: 1, overflowY: 'auto' }}>
        {items.length === 0 && (
          <p style={{ color: 'var(--rs-neutral-600)', fontSize: '13px' }}>No items added yet.</p>
        )}

        {items.map((item) => {
          const lineSubtotal = item.sellingPrice * item.quantity;
          const lineDiscount = calculateLineDiscountAmount(
            lineSubtotal,
            item.lineDiscountType,
            item.lineDiscountValue
          );

          return (
            <div key={item.productVariantId} style={{ padding: '10px 0', borderBottom: '1px solid var(--rs-neutral-300)' }}>
              <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
                <div style={{ flex: 1 }}>
                  <div style={{ fontSize: '14px', fontWeight: 500, color: 'var(--rs-neutral-900)' }}>
                    {item.productName} — {item.sku}
                    {item.size ? ` (${item.size}${item.color ? `, ${item.color}` : ''})` : ''}
                  </div>
                  <div style={{ fontSize: '12px', color: 'var(--rs-neutral-600)' }}>
                    ₹{item.sellingPrice.toFixed(2)} each
                  </div>
                </div>

                <input
                  type="number"
                  min={1}
                  max={item.quantityAvailable}
                  value={item.quantity}
                  onChange={(e) => handleQuantityChange(item, e.target.value)}
                  style={{
                    width: '56px',
                    padding: '4px 6px',
                    borderRadius: 'var(--rs-radius)',
                    border: '1px solid var(--rs-neutral-300)',
                    textAlign: 'center',
                    marginRight: '12px',
                  }}
                />

                <div style={{ width: '80px', textAlign: 'right', fontSize: '14px', fontWeight: 500, color: 'var(--rs-neutral-900)' }}>
                  ₹{lineSubtotal.toFixed(2)}
                </div>

                <button
                  onClick={() => onRemove(item.productVariantId)}
                  style={{
                    marginLeft: '12px',
                    background: 'none',
                    border: 'none',
                    color: 'var(--rs-danger)',
                    cursor: 'pointer',
                    fontSize: '13px',
                  }}
                >
                  Remove
                </button>
              </div>

              {/* Line-level discount controls (Module 3.3) */}
              <div style={{ display: 'flex', alignItems: 'center', gap: '8px', marginTop: '6px' }}>
                <span style={{ fontSize: '12px', color: 'var(--rs-neutral-600)' }}>Discount:</span>
                <select
                  value={item.lineDiscountType ?? ''}
                  onChange={(e) =>
                    onUpdateLineDiscount(
                      item.productVariantId,
                      (e.target.value || undefined) as DiscountType | undefined,
                      item.lineDiscountValue
                    )
                  }
                  style={{ fontSize: '12px', padding: '2px 4px', borderRadius: '4px', border: '1px solid var(--rs-neutral-300)' }}
                >
                  <option value="">None</option>
                  <option value="Percentage">%</option>
                  <option value="Fixed">₹ Fixed</option>
                </select>
                <input
                  type="number"
                  min={0}
                  disabled={!item.lineDiscountType}
                  value={item.lineDiscountValue ?? ''}
                  onChange={(e) =>
                    onUpdateLineDiscount(item.productVariantId, item.lineDiscountType, Number(e.target.value) || undefined)
                  }
                  style={{ width: '64px', fontSize: '12px', padding: '2px 4px', borderRadius: '4px', border: '1px solid var(--rs-neutral-300)' }}
                />
                {lineDiscount > 0 && (
                  <span style={{ fontSize: '12px', color: 'var(--rs-success)' }}>
                    −₹{lineDiscount.toFixed(2)} → ₹{(lineSubtotal - lineDiscount).toFixed(2)}
                  </span>
                )}
              </div>
            </div>
          );
        })}
      </div>

      <div
        style={{
          borderTop: '1px solid var(--rs-neutral-300)',
          paddingTop: '12px',
          marginTop: '12px',
          display: 'flex',
          justifyContent: 'space-between',
          fontSize: '15px',
          fontWeight: 600,
          color: 'var(--rs-neutral-900)',
        }}
      >
        <span>Subtotal (before discounts)</span>
        <span>₹{subtotal.toFixed(2)}</span>
      </div>
    </div>
  );
}
