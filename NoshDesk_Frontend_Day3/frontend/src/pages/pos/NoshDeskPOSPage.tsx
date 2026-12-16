// NoshDesk Day 3 — Point of Sale (spec §4-9). Sells from a selected Terminal/channel using
// Terminal-allocated batch stock (physical) or Central batch stock (Central/Online) via the
// NoshDeskSale_Complete_Handler backend, entirely separate from the boutique POS at
// /billing/pos. Large touch targets, mobile-first spirit per spec §2, kept as one page
// component given the tight interdependency between cart state, terminal/session state, and
// the payment modal — splitting further would mean threading a lot of shared state through
// prop drilling for little real benefit at this size.

import { useState, useEffect, useCallback, useMemo } from 'react';
import { Link } from 'react-router-dom';
import { terminalService } from '../../services/setup/terminalService';
import { terminalSessionService } from '../../services/finance/terminalSessionService';
import { productService } from '../../services/catalog/productService';
import { stockAllocationService } from '../../services/operations/stockAllocationService';
import { centralStockService } from '../../services/inventory/centralStockService';
import { noshDeskSaleService } from '../../services/pos/noshDeskSaleService';
import type { Terminal } from '../../types/noshdesk';
import type { Product } from '../../types/catalog';
import type { NoshDeskSaleLine, NoshDeskSalePayment, NoshDeskSaleResult } from '../../types/noshdeskDay3';
import { getErrorMessage } from '../../utils/getErrorMessage';

interface CartLine extends NoshDeskSaleLine {
  productName: string;
  unitPrice: number;
}

const cardStyle: React.CSSProperties = {
  background: 'var(--rs-white)', border: '1px solid var(--rs-neutral-300)', borderRadius: 'var(--rs-radius)',
};
const btnPrimary: React.CSSProperties = {
  background: 'var(--rs-primary)', color: 'var(--rs-white)', border: 'none', borderRadius: 'var(--rs-radius)',
  cursor: 'pointer', fontWeight: 600,
};

export default function NoshDeskPOSPage() {
  const [terminals, setTerminals] = useState<Terminal[]>([]);
  const [terminalId, setTerminalId] = useState('');
  const [sessionOpen, setSessionOpen] = useState<boolean | null>(null); // null = not yet checked
  const [products, setProducts] = useState<Product[]>([]);
  const [stockByProduct, setStockByProduct] = useState<Record<string, number>>({});
  const [search, setSearch] = useState('');
  const [cart, setCart] = useState<CartLine[]>([]);
  const [loading, setLoading] = useState(true);
  const [pageError, setPageError] = useState('');
  const [showPayment, setShowPayment] = useState(false);
  const [receipt, setReceipt] = useState<NoshDeskSaleResult | null>(null);

  const selectedTerminal = terminals.find(t => t.id === terminalId);
  const isCentralLike = selectedTerminal?.type === 'CentralWarehouse' || selectedTerminal?.type === 'Online';

  const loadTerminalsAndProducts = useCallback(async () => {
    setLoading(true);
    setPageError('');
    try {
      const [termRes, prodRes] = await Promise.all([
        terminalService.getAll(true),
        productService.getAll({ isActive: true }),
      ]);
      setTerminals(termRes.data);
      setProducts(prodRes.data);
      if (!terminalId && termRes.data.length > 0) {
        // Default to a physical, non-central terminal if one exists (matches the spec's
        // primary demo channel being Weekend Bazaar), else the first terminal.
        const preferred = termRes.data.find(t => t.type !== 'CentralWarehouse') ?? termRes.data[0];
        setTerminalId(preferred.id);
      }
    } catch {
      setPageError('Failed to load POS data. Please try again.');
    } finally {
      setLoading(false);
    }
  }, [terminalId]);

  // Deliberately mount-only, same reasoning as InventoryLedgerPage: loadTerminalsAndProducts
  // is memoized against [terminalId] only to pick a sensible default terminal once terminals
  // load, not to be re-run every time terminalId itself changes afterward — that's handled by
  // the separate loadStockAndSession effect below.
  // eslint-disable-next-line react-hooks/exhaustive-deps
  useEffect(() => { loadTerminalsAndProducts(); }, []);

  const loadStockAndSession = useCallback(async () => {
    if (!terminalId || !selectedTerminal) return;
    try {
      if (isCentralLike) {
        setSessionOpen(true); // no cash till to open for Central/Online
        const res = await centralStockService.getAll();
        const map: Record<string, number> = {};
        res.data.forEach(s => { map[s.productId] = s.centralStock; });
        setStockByProduct(map);
      } else {
        const sessionRes = await terminalSessionService.getAll({ terminalId, currentOnly: true });
        setSessionOpen(sessionRes.data.length > 0);

        const allocRes = await stockAllocationService.getAll({ terminalId, currentOnly: true });
        const map: Record<string, number> = {};
        allocRes.data.forEach(line => {
          if (line.terminalId !== terminalId) return;
          map[line.productId] = (map[line.productId] ?? 0) + line.quantityAtTerminal;
        });
        setStockByProduct(map);
      }
    } catch {
      setPageError('Failed to load stock for this terminal.');
    }
  }, [terminalId, selectedTerminal, isCentralLike]);

  useEffect(() => { loadStockAndSession(); }, [loadStockAndSession]);

  const filteredProducts = useMemo(() => {
    const q = search.trim().toLowerCase();
    return products.filter(p => !q || p.name.toLowerCase().includes(q));
  }, [products, search]);

  const addToCart = (product: Product) => {
    setCart(prev => {
      const existing = prev.find(l => l.productId === product.id && !l.isGift && !l.isSample);
      if (existing) {
        return prev.map(l => l === existing ? { ...l, quantity: l.quantity + 1 } : l);
      }
      return [...prev, {
        productId: product.id, productName: product.name, unitPrice: product.sellingPrice,
        quantity: 1, lineDiscountAmount: 0, isGift: false, isSample: false,
      }];
    });
  };

  const updateLine = (index: number, patch: Partial<CartLine>) => {
    setCart(prev => prev.map((l, i) => i === index ? { ...l, ...patch } : l));
  };
  const removeLine = (index: number) => setCart(prev => prev.filter((_, i) => i !== index));

  const subTotal = cart.reduce((sum, l) => sum + (l.isGift || l.isSample ? 0 : l.unitPrice * l.quantity), 0);
  const itemDiscountTotal = cart.reduce((sum, l) => sum + (l.isGift || l.isSample ? 0 : Math.min(l.lineDiscountAmount, l.unitPrice * l.quantity)), 0);
  const grandTotalPreCharges = subTotal - itemDiscountTotal;

  const openCharge = () => {
    if (cart.length === 0) return;
    setShowPayment(true);
  };

  const handleSaleComplete = async (result: NoshDeskSaleResult) => {
    setReceipt(result);
    setCart([]);
    setShowPayment(false);
    await loadStockAndSession();
  };

  if (loading) {
    return <div style={{ padding: '64px', textAlign: 'center', color: 'var(--rs-neutral-600)' }}>Loading POS...</div>;
  }

  return (
    <div style={{ display: 'flex', height: '100%', minHeight: 'calc(100vh - 0px)', background: 'var(--rs-neutral-100)' }}>
      {/* ── Left: channel selector + product grid ── */}
      <div style={{ flex: 1, padding: '20px', overflowY: 'auto' }}>
        <div style={{ display: 'flex', gap: '12px', alignItems: 'center', marginBottom: '16px', flexWrap: 'wrap' }}>
          <select value={terminalId} onChange={e => { setTerminalId(e.target.value); setCart([]); }}
            style={{ padding: '10px 14px', fontSize: '15px', fontWeight: 600, border: '1px solid var(--rs-neutral-300)', borderRadius: 'var(--rs-radius)', background: 'var(--rs-white)', color: 'var(--rs-neutral-900)' }}>
            {terminals.map(t => <option key={t.id} value={t.id}>{t.name}</option>)}
          </select>
          <input
            placeholder="Search products..."
            value={search}
            onChange={e => setSearch(e.target.value)}
            style={{ flex: 1, minWidth: '200px', padding: '10px 14px', fontSize: '14px', border: '1px solid var(--rs-neutral-300)', borderRadius: 'var(--rs-radius)', background: 'var(--rs-white)' }}
          />
        </div>

        {pageError && (
          <div style={{ background: 'var(--rs-danger-bg)', border: '1px solid var(--rs-danger)', color: 'var(--rs-danger)', padding: '12px 16px', borderRadius: 'var(--rs-radius)', marginBottom: '16px', fontSize: '13px' }}>
            {pageError}
          </div>
        )}

        {sessionOpen === false && (
          <div style={{ background: 'var(--rs-warning-bg)', border: '1px solid var(--rs-warning)', color: 'var(--rs-warning)', padding: '16px', borderRadius: 'var(--rs-radius)', marginBottom: '16px', fontSize: '14px', display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
            <span>⏸ The selling day has not started at <strong>{selectedTerminal?.name}</strong> — open a terminal session before selling here.</span>
            <Link to="/operations/finance/terminal-sessions" style={{ ...btnPrimary, padding: '8px 16px', fontSize: '13px', textDecoration: 'none', display: 'inline-block' }}>
              Open Session
            </Link>
          </div>
        )}

        <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fill, minmax(160px, 1fr))', gap: '12px' }}>
          {filteredProducts.map(p => {
            const stock = stockByProduct[p.id] ?? 0;
            const disabled = sessionOpen === false || stock <= 0;
            return (
              <button
                key={p.id}
                onClick={() => !disabled && addToCart(p)}
                disabled={disabled}
                style={{
                  ...cardStyle, padding: '16px 12px', textAlign: 'left', cursor: disabled ? 'not-allowed' : 'pointer',
                  opacity: disabled ? 0.5 : 1, minHeight: '96px', display: 'flex', flexDirection: 'column', justifyContent: 'space-between',
                }}
              >
                <div style={{ fontWeight: 600, fontSize: '14px', color: 'var(--rs-neutral-900)' }}>{p.name}</div>
                <div>
                  <div style={{ fontSize: '15px', fontWeight: 700, color: 'var(--rs-primary)' }}>₹{p.sellingPrice.toFixed(2)}</div>
                  <div style={{ fontSize: '12px', color: stock > 0 ? 'var(--rs-neutral-600)' : 'var(--rs-danger)' }}>
                    {stock > 0 ? `${stock} ${p.sellingUnit} available` : 'Out of stock'}
                  </div>
                </div>
              </button>
            );
          })}
        </div>
      </div>

      {/* ── Right: order panel ── */}
      <div style={{ width: '380px', background: 'var(--rs-white)', borderLeft: '1px solid var(--rs-neutral-300)', display: 'flex', flexDirection: 'column' }}>
        <div style={{ padding: '16px 20px', borderBottom: '1px solid var(--rs-neutral-300)' }}>
          <h2 style={{ fontSize: '16px', fontWeight: 700, margin: 0, color: 'var(--rs-neutral-900)' }}>Current Order</h2>
        </div>

        <div style={{ flex: 1, overflowY: 'auto', padding: '12px 20px' }}>
          {cart.length === 0 ? (
            <p style={{ color: 'var(--rs-neutral-600)', fontSize: '13px', textAlign: 'center', marginTop: '32px' }}>No items yet — tap a product to add it.</p>
          ) : (
            cart.map((line, i) => (
              <div key={i} style={{ borderBottom: '1px solid var(--rs-neutral-300)', padding: '10px 0' }}>
                <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'flex-start' }}>
                  <div>
                    <div style={{ fontWeight: 600, fontSize: '13px', color: 'var(--rs-neutral-900)' }}>{line.productName}</div>
                    <div style={{ fontSize: '12px', color: 'var(--rs-neutral-600)' }}>₹{line.unitPrice.toFixed(2)} each</div>
                  </div>
                  <button onClick={() => removeLine(i)} style={{ background: 'none', border: 'none', color: 'var(--rs-danger)', cursor: 'pointer', fontSize: '13px' }}>✕</button>
                </div>
                <div style={{ display: 'flex', alignItems: 'center', gap: '8px', marginTop: '6px' }}>
                  <button onClick={() => updateLine(i, { quantity: Math.max(1, line.quantity - 1) })}
                    style={{ width: '26px', height: '26px', borderRadius: '6px', border: '1px solid var(--rs-neutral-300)', background: 'var(--rs-white)', cursor: 'pointer' }}>−</button>
                  <span style={{ fontSize: '13px', fontWeight: 600, minWidth: '20px', textAlign: 'center' }}>{line.quantity}</span>
                  <button onClick={() => updateLine(i, { quantity: line.quantity + 1 })}
                    style={{ width: '26px', height: '26px', borderRadius: '6px', border: '1px solid var(--rs-neutral-300)', background: 'var(--rs-white)', cursor: 'pointer' }}>+</button>
                  <span style={{ marginLeft: 'auto', fontWeight: 700, fontSize: '13px', color: 'var(--rs-neutral-900)' }}>
                    ₹{(line.isGift || line.isSample ? 0 : line.unitPrice * line.quantity - line.lineDiscountAmount).toFixed(2)}
                  </span>
                </div>
                <div style={{ display: 'flex', gap: '12px', marginTop: '6px', fontSize: '12px' }}>
                  <label style={{ display: 'flex', alignItems: 'center', gap: '4px', cursor: 'pointer' }}>
                    <input type="checkbox" checked={line.isGift} onChange={e => updateLine(i, { isGift: e.target.checked, isSample: e.target.checked ? false : line.isSample })} />
                    Gift
                  </label>
                  <label style={{ display: 'flex', alignItems: 'center', gap: '4px', cursor: 'pointer' }}>
                    <input type="checkbox" checked={line.isSample} onChange={e => updateLine(i, { isSample: e.target.checked, isGift: e.target.checked ? false : line.isGift })} />
                    Sample
                  </label>
                </div>
              </div>
            ))
          )}
        </div>

        <div style={{ padding: '16px 20px', borderTop: '1px solid var(--rs-neutral-300)' }}>
          <div style={{ display: 'flex', justifyContent: 'space-between', fontSize: '13px', color: 'var(--rs-neutral-600)', marginBottom: '4px' }}>
            <span>Subtotal</span><span>₹{subTotal.toFixed(2)}</span>
          </div>
          {itemDiscountTotal > 0 && (
            <div style={{ display: 'flex', justifyContent: 'space-between', fontSize: '13px', color: 'var(--rs-danger)', marginBottom: '4px' }}>
              <span>Discounts</span><span>−₹{itemDiscountTotal.toFixed(2)}</span>
            </div>
          )}
          <div style={{ display: 'flex', justifyContent: 'space-between', fontSize: '17px', fontWeight: 700, color: 'var(--rs-neutral-900)', margin: '8px 0 16px 0' }}>
            <span>Total</span><span>₹{grandTotalPreCharges.toFixed(2)}</span>
          </div>
          <button
            onClick={openCharge}
            disabled={cart.length === 0 || sessionOpen === false}
            style={{ ...btnPrimary, width: '100%', padding: '14px', fontSize: '16px', opacity: (cart.length === 0 || sessionOpen === false) ? 0.5 : 1, cursor: (cart.length === 0 || sessionOpen === false) ? 'not-allowed' : 'pointer' }}
          >
            Charge ₹{grandTotalPreCharges.toFixed(2)}
          </button>
        </div>
      </div>

      {showPayment && terminalId && (
        <PaymentModal
          terminalId={terminalId}
          cart={cart}
          subTotal={subTotal}
          itemDiscountTotal={itemDiscountTotal}
          onClose={() => setShowPayment(false)}
          onComplete={handleSaleComplete}
        />
      )}

      {receipt && <ReceiptModal receipt={receipt} onClose={() => setReceipt(null)} />}
    </div>
  );
}

// ════════════════════════════════════════════════════════════════════════════
// Payment modal — spec §8 (Paid Now: Cash/E-Wallet/Bank Transfer) + §9 (Credit)
// ════════════════════════════════════════════════════════════════════════════
function PaymentModal({
  terminalId, cart, subTotal, itemDiscountTotal, onClose, onComplete,
}: {
  terminalId: string;
  cart: CartLine[];
  subTotal: number;
  itemDiscountTotal: number;
  onClose: () => void;
  onComplete: (result: NoshDeskSaleResult) => void;
}) {
  const [mode, setMode] = useState<'PaidNow' | 'Credit'>('PaidNow');
  const [deliveryCharge, setDeliveryCharge] = useState(0);
  const [extraCharge, setExtraCharge] = useState(0);
  const [payments, setPayments] = useState<NoshDeskSalePayment[]>([{ paymentMode: 'Cash', amount: 0, referenceNumber: '' }]);
  const [customerReference, setCustomerReference] = useState('');
  const [creditDays, setCreditDays] = useState(7);
  const [submitting, setSubmitting] = useState(false);
  const [error, setError] = useState('');

  const grandTotal = subTotal - itemDiscountTotal + deliveryCharge + extraCharge;
  const paidSoFar = payments.reduce((s, p) => s + (p.amount || 0), 0);
  const remaining = Math.round((grandTotal - paidSoFar) * 100) / 100;

  useEffect(() => {
    // Auto-fill the first (usually only) payment line with the full amount for convenience.
    if (mode === 'PaidNow' && payments.length === 1) {
      setPayments([{ ...payments[0], amount: Math.max(0, grandTotal) }]);
    }
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [grandTotal, mode]);

  const addPaymentSplit = () => setPayments(p => [...p, { paymentMode: 'Cash', amount: 0, referenceNumber: '' }]);
  const updatePayment = (i: number, patch: Partial<NoshDeskSalePayment>) =>
    setPayments(p => p.map((x, idx) => idx === i ? { ...x, ...patch } : x));
  const removePayment = (i: number) => setPayments(p => p.filter((_, idx) => idx !== i));

  const handleSubmit = async () => {
    setSubmitting(true);
    setError('');
    try {
      const res = await noshDeskSaleService.complete({
        terminalId,
        items: cart.map(({ productId, quantity, lineDiscountAmount, isGift, isSample }) => ({ productId, quantity, lineDiscountAmount, isGift, isSample })),
        saleMode: mode,
        customerReference: customerReference || undefined,
        creditDays: mode === 'Credit' ? creditDays : undefined,
        deliveryCharge,
        extraCharge,
        payments: mode === 'PaidNow' ? payments.filter(p => p.amount > 0) : [],
      });
      onComplete(res.data);
    } catch (err: unknown) {
      setError(getErrorMessage(err, 'Failed to complete sale.'));
    } finally {
      setSubmitting(false);
    }
  };

  const canSubmit = mode === 'Credit'
    ? customerReference.trim().length > 0 && creditDays > 0
    : Math.abs(remaining) < 0.01 && payments.some(p => p.amount > 0);

  return (
    <div style={{ position: 'fixed', inset: 0, background: 'rgba(0,0,0,0.4)', display: 'flex', alignItems: 'center', justifyContent: 'center', zIndex: 60, padding: '16px' }}>
      <div style={{ background: 'var(--rs-white)', borderRadius: 'var(--rs-radius)', width: '100%', maxWidth: '460px', padding: '24px', maxHeight: '90vh', overflowY: 'auto' }}>
        <h2 style={{ fontSize: '18px', fontWeight: 700, margin: '0 0 16px 0', color: 'var(--rs-neutral-900)' }}>Payment</h2>

        {error && (
          <div style={{ background: 'var(--rs-danger-bg)', border: '1px solid var(--rs-danger)', color: 'var(--rs-danger)', padding: '10px 14px', borderRadius: 'var(--rs-radius)', fontSize: '13px', marginBottom: '14px' }}>
            {error}
          </div>
        )}

        <div style={{ display: 'flex', gap: '8px', marginBottom: '16px' }}>
          {(['PaidNow', 'Credit'] as const).map(m => (
            <button key={m} onClick={() => setMode(m)}
              style={{
                flex: 1, padding: '10px', borderRadius: 'var(--rs-radius)', border: m === mode ? '2px solid var(--rs-primary)' : '1px solid var(--rs-neutral-300)',
                background: m === mode ? 'var(--rs-primary-tint)' : 'var(--rs-white)', color: m === mode ? 'var(--rs-primary)' : 'var(--rs-neutral-600)',
                fontWeight: 600, cursor: 'pointer',
              }}>
              {m === 'PaidNow' ? 'Paid Now' : 'Credit'}
            </button>
          ))}
        </div>

        <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: '10px', marginBottom: '14px' }}>
          <div>
            <label style={{ fontSize: '12px', color: 'var(--rs-neutral-600)' }}>Delivery Charge</label>
            <input type="number" min={0} value={deliveryCharge} onChange={e => setDeliveryCharge(Number(e.target.value) || 0)}
              style={{ width: '100%', padding: '8px', border: '1px solid var(--rs-neutral-300)', borderRadius: 'var(--rs-radius)', boxSizing: 'border-box' }} />
          </div>
          <div>
            <label style={{ fontSize: '12px', color: 'var(--rs-neutral-600)' }}>Extra Charge</label>
            <input type="number" min={0} value={extraCharge} onChange={e => setExtraCharge(Number(e.target.value) || 0)}
              style={{ width: '100%', padding: '8px', border: '1px solid var(--rs-neutral-300)', borderRadius: 'var(--rs-radius)', boxSizing: 'border-box' }} />
          </div>
        </div>

        <div style={{ background: 'var(--rs-neutral-100)', borderRadius: 'var(--rs-radius)', padding: '10px 14px', fontWeight: 700, fontSize: '18px', textAlign: 'center', marginBottom: '16px', color: 'var(--rs-neutral-900)' }}>
          Total: ₹{grandTotal.toFixed(2)}
        </div>

        {mode === 'PaidNow' ? (
          <>
            {payments.map((p, i) => (
              <div key={i} style={{ display: 'grid', gridTemplateColumns: '1.2fr 1fr auto', gap: '8px', marginBottom: '8px', alignItems: 'center' }}>
                <select value={p.paymentMode} onChange={e => updatePayment(i, { paymentMode: e.target.value as NoshDeskSalePayment['paymentMode'] })}
                  style={{ padding: '8px', border: '1px solid var(--rs-neutral-300)', borderRadius: 'var(--rs-radius)' }}>
                  <option value="Cash">Cash</option>
                  <option value="EWallet">E-Wallet</option>
                  <option value="BankTransfer">Bank Transfer</option>
                </select>
                <input type="number" min={0} value={p.amount} onChange={e => updatePayment(i, { amount: Number(e.target.value) || 0 })}
                  style={{ padding: '8px', border: '1px solid var(--rs-neutral-300)', borderRadius: 'var(--rs-radius)' }} />
                {payments.length > 1
                  ? <button onClick={() => removePayment(i)} style={{ background: 'none', border: 'none', color: 'var(--rs-danger)', cursor: 'pointer' }}>✕</button>
                  : <span />}
                {p.paymentMode !== 'Cash' && (
                  <input placeholder="Reference number" value={p.referenceNumber ?? ''} onChange={e => updatePayment(i, { referenceNumber: e.target.value })}
                    style={{ gridColumn: '1 / 3', padding: '8px', border: '1px solid var(--rs-neutral-300)', borderRadius: 'var(--rs-radius)' }} />
                )}
              </div>
            ))}
            <button onClick={addPaymentSplit} style={{ background: 'var(--rs-primary-tint)', color: 'var(--rs-primary)', border: 'none', padding: '6px 12px', borderRadius: 'var(--rs-radius)', fontSize: '13px', cursor: 'pointer', marginBottom: '12px' }}>
              + Split Payment
            </button>
            <div style={{ fontSize: '13px', color: Math.abs(remaining) < 0.01 ? 'var(--rs-success)' : 'var(--rs-danger)', marginBottom: '16px' }}>
              {Math.abs(remaining) < 0.01 ? '✓ Fully paid' : remaining > 0 ? `₹${remaining.toFixed(2)} remaining` : `₹${Math.abs(remaining).toFixed(2)} over`}
            </div>
          </>
        ) : (
          <>
            <div style={{ marginBottom: '12px' }}>
              <label style={{ fontSize: '12px', color: 'var(--rs-neutral-600)' }}>Customer Name / Phone *</label>
              <input required value={customerReference} onChange={e => setCustomerReference(e.target.value)}
                style={{ width: '100%', padding: '8px', border: '1px solid var(--rs-neutral-300)', borderRadius: 'var(--rs-radius)', boxSizing: 'border-box' }} />
            </div>
            <div style={{ marginBottom: '16px' }}>
              <label style={{ fontSize: '12px', color: 'var(--rs-neutral-600)' }}>Credit Days *</label>
              <input type="number" min={1} value={creditDays} onChange={e => setCreditDays(Number(e.target.value) || 0)}
                style={{ width: '100%', padding: '8px', border: '1px solid var(--rs-neutral-300)', borderRadius: 'var(--rs-radius)', boxSizing: 'border-box' }} />
            </div>
          </>
        )}

        <div style={{ display: 'flex', gap: '10px' }}>
          <button onClick={onClose} style={{ flex: 1, padding: '12px', border: '1px solid var(--rs-neutral-300)', borderRadius: 'var(--rs-radius)', background: 'var(--rs-white)', color: 'var(--rs-neutral-900)', cursor: 'pointer' }}>
            Cancel
          </button>
          <button onClick={handleSubmit} disabled={!canSubmit || submitting}
            style={{ ...btnPrimary, flex: 2, padding: '12px', opacity: (!canSubmit || submitting) ? 0.5 : 1, cursor: (!canSubmit || submitting) ? 'not-allowed' : 'pointer' }}>
            {submitting ? 'Processing...' : 'Complete Sale'}
          </button>
        </div>
      </div>
    </div>
  );
}

// ════════════════════════════════════════════════════════════════════════════
// Receipt modal — spec §16 step 4/8 evidence ("Completed receipt")
// ════════════════════════════════════════════════════════════════════════════
function ReceiptModal({ receipt, onClose }: { receipt: NoshDeskSaleResult; onClose: () => void }) {
  return (
    <div style={{ position: 'fixed', inset: 0, background: 'rgba(0,0,0,0.4)', display: 'flex', alignItems: 'center', justifyContent: 'center', zIndex: 70, padding: '16px' }}>
      <div style={{ background: 'var(--rs-white)', borderRadius: 'var(--rs-radius)', width: '100%', maxWidth: '380px', padding: '24px' }}>
        <div style={{ textAlign: 'center', marginBottom: '16px' }}>
          <div style={{ fontSize: '32px' }}>✓</div>
          <h2 style={{ fontSize: '16px', fontWeight: 700, margin: '4px 0 0 0', color: 'var(--rs-success)' }}>Sale Complete</h2>
          <p style={{ fontSize: '12px', color: 'var(--rs-neutral-600)', margin: '4px 0 0 0' }}>
            Invoice {receipt.invoiceNumber} · {receipt.terminalName}
          </p>
        </div>
        <div style={{ borderTop: '1px dashed var(--rs-neutral-300)', borderBottom: '1px dashed var(--rs-neutral-300)', padding: '12px 0', marginBottom: '12px' }}>
          {receipt.items.map((it, i) => (
            <div key={i} style={{ display: 'flex', justifyContent: 'space-between', fontSize: '13px', marginBottom: '4px' }}>
              <span>{it.quantity}× {it.productName}{it.isGift ? ' (Gift)' : it.isSample ? ' (Sample)' : ''}</span>
              <span>₹{it.lineTotal.toFixed(2)}</span>
            </div>
          ))}
        </div>
        <div style={{ fontSize: '14px', fontWeight: 700, display: 'flex', justifyContent: 'space-between', marginBottom: '4px' }}>
          <span>Total</span><span>₹{receipt.grandTotal.toFixed(2)}</span>
        </div>
        {receipt.saleMode === 'Credit' ? (
          <p style={{ fontSize: '12px', color: 'var(--rs-warning)', textAlign: 'center', marginTop: '8px' }}>
            On credit — due {receipt.creditDueDate ? new Date(receipt.creditDueDate).toLocaleDateString() : ''}
          </p>
        ) : (
          <p style={{ fontSize: '12px', color: 'var(--rs-success)', textAlign: 'center', marginTop: '8px' }}>Paid in full</p>
        )}
        <button onClick={onClose} style={{ ...btnPrimary, width: '100%', padding: '12px', marginTop: '16px' }}>Done</button>
      </div>
    </div>
  );
}
