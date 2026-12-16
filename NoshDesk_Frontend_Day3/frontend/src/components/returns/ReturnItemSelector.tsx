// src/components/returns/ReturnItemSelector.tsx
// Phase 5 — Displays returnable items with quantity spinners.
// Enforces returnableQuantity ceiling. Passes selected items up to parent.

import type { ReturnableItem, ReturnItemInput } from '../../types/returns';

interface Props {
  items: ReturnableItem[];
  selected: ReturnItemInput[];
  onChange: (updated: ReturnItemInput[]) => void;
}

function formatMoney(amount: number) {
  return `₹${amount.toLocaleString('en-IN', { minimumFractionDigits: 2 })}`;
}

export default function ReturnItemSelector({ items, selected, onChange }: Props) {
  const getSelected = (saleItemId: string) =>
    selected.find(s => s.saleItemId === saleItemId);

  const handleQtyChange = (item: ReturnableItem, qty: number) => {
    const clamped = Math.min(Math.max(0, qty), item.returnableQuantity);
    const rest    = selected.filter(s => s.saleItemId !== item.saleItemId);
    if (clamped === 0) {
      onChange(rest);
    } else {
      onChange([...rest, { saleItemId: item.saleItemId, returnQuantity: clamped }]);
    }
  };

  const totalRefund = selected.reduce((sum, s) => {
    const item = items.find(i => i.saleItemId === s.saleItemId);
    return sum + (item ? s.returnQuantity * item.unitPrice : 0);
  }, 0);

  const qtyBtnStyle: React.CSSProperties = {
    width: '28px', height: '28px', borderRadius: '6px', border: '1px solid var(--rs-neutral-300)',
    background: 'var(--rs-white)', color: 'var(--rs-neutral-600)', fontSize: '15px',
    lineHeight: 1, cursor: 'pointer',
  };

  return (
    <div style={{ background: 'var(--rs-white)', borderRadius: 'var(--rs-radius)', border: '1px solid var(--rs-neutral-300)', overflow: 'hidden' }}>
      <div style={{ padding: '16px 20px', borderBottom: '1px solid var(--rs-neutral-300)' }}>
        <h2 style={{ margin: 0, fontSize: '15px', fontWeight: 700, color: 'var(--rs-neutral-900)' }}>
          Select Items to Return
        </h2>
        <p style={{ margin: '4px 0 0', fontSize: '12px', color: 'var(--rs-neutral-600)' }}>
          Only items with remaining returnable quantity are shown.
        </p>
      </div>

      {items.length === 0 ? (
        <div style={{ padding: '40px 20px', textAlign: 'center', fontSize: '13px', color: 'var(--rs-neutral-600)' }}>
          All items on this invoice have already been returned.
        </div>
      ) : (
        <>
          <div>
            {items.map((item, index) => {
              const sel = getSelected(item.saleItemId);
              const qty = sel?.returnQuantity ?? 0;

              return (
                <div
                  key={item.saleItemId}
                  style={{
                    padding: '16px 20px', display: 'flex', alignItems: 'center', gap: '16px',
                    borderBottom: index < items.length - 1 ? '1px solid var(--rs-neutral-300)' : 'none',
                  }}
                >
                  {/* Checkbox toggle */}
                  <input
                    type="checkbox"
                    checked={qty > 0}
                    onChange={e => handleQtyChange(item, e.target.checked ? 1 : 0)}
                    style={{ width: '16px', height: '16px', accentColor: 'var(--rs-primary)', flexShrink: 0 }}
                  />

                  {/* Product info */}
                  <div style={{ flex: 1, minWidth: 0 }}>
                    <p style={{ margin: 0, fontSize: '13px', fontWeight: 600, color: 'var(--rs-neutral-900)', whiteSpace: 'nowrap', overflow: 'hidden', textOverflow: 'ellipsis' }}>
                      {item.productName}
                    </p>
                    <p style={{ margin: '2px 0 0', fontSize: '11px', color: 'var(--rs-neutral-600)' }}>
                      SKU: {item.sku}
                      {item.size  && <span style={{ marginLeft: '8px' }}>Size: {item.size}</span>}
                      {item.color && <span style={{ marginLeft: '8px' }}>Color: {item.color}</span>}
                    </p>
                  </div>

                  {/* Qty info */}
                  <div style={{ fontSize: '11px', color: 'var(--rs-neutral-600)', textAlign: 'right', flexShrink: 0, width: '112px' }}>
                    <p style={{ margin: 0 }}>Sold: <span style={{ fontWeight: 600, color: 'var(--rs-neutral-900)' }}>{item.soldQuantity}</span></p>
                    <p style={{ margin: 0 }}>Returned: <span style={{ fontWeight: 600, color: 'var(--rs-neutral-900)' }}>{item.alreadyReturnedQuantity}</span></p>
                    <p style={{ margin: 0 }}>Returnable: <span style={{ fontWeight: 600, color: 'var(--rs-primary)' }}>{item.returnableQuantity}</span></p>
                  </div>

                  {/* Unit price */}
                  <div style={{ fontSize: '13px', color: 'var(--rs-neutral-900)', flexShrink: 0, width: '90px', textAlign: 'right' }}>
                    {formatMoney(item.unitPrice)}
                  </div>

                  {/* Quantity spinner */}
                  <div style={{ display: 'flex', alignItems: 'center', gap: '4px', flexShrink: 0 }}>
                    <button
                      onClick={() => handleQtyChange(item, qty - 1)}
                      disabled={qty === 0}
                      style={{ ...qtyBtnStyle, opacity: qty === 0 ? 0.3 : 1, cursor: qty === 0 ? 'not-allowed' : 'pointer' }}
                    >−</button>
                    <input
                      type="number"
                      value={qty}
                      min={0}
                      max={item.returnableQuantity}
                      onChange={e => handleQtyChange(item, Number(e.target.value))}
                      style={{
                        width: '48px', textAlign: 'center', border: '1px solid var(--rs-neutral-300)',
                        borderRadius: '6px', fontSize: '13px', padding: '4px', outline: 'none',
                      }}
                    />
                    <button
                      onClick={() => handleQtyChange(item, qty + 1)}
                      disabled={qty >= item.returnableQuantity}
                      style={{ ...qtyBtnStyle, opacity: qty >= item.returnableQuantity ? 0.3 : 1, cursor: qty >= item.returnableQuantity ? 'not-allowed' : 'pointer' }}
                    >+</button>
                  </div>

                  {/* Line refund */}
                  <div style={{ fontSize: '13px', fontWeight: 700, color: 'var(--rs-neutral-900)', flexShrink: 0, width: '90px', textAlign: 'right' }}>
                    {qty > 0 ? formatMoney(qty * item.unitPrice) : '—'}
                  </div>
                </div>
              );
            })}
          </div>

          {/* Footer total */}
          <div style={{
            padding: '14px 20px', background: 'var(--rs-neutral-100)', borderTop: '1px solid var(--rs-neutral-300)',
            display: 'flex', justifyContent: 'space-between', alignItems: 'center',
          }}>
            <span style={{ fontSize: '13px', color: 'var(--rs-neutral-600)' }}>
              {selected.length} item type{selected.length !== 1 ? 's' : ''} selected
            </span>
            <div style={{ textAlign: 'right' }}>
              <p style={{ margin: 0, fontSize: '11px', color: 'var(--rs-neutral-600)' }}>Total Refundable</p>
              <p style={{ margin: 0, fontSize: '18px', fontWeight: 700, color: 'var(--rs-primary)' }}>{formatMoney(totalRefund)}</p>
            </div>
          </div>
        </>
      )}
    </div>
  );
}
