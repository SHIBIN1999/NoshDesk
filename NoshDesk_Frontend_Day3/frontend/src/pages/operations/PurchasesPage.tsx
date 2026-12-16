// NoshDesk Day 2 — "Operations -> Finance -> Purchases -> + Record Purchase".
// Landed cost (tax/delivery prorated by line value) is calculated server-side; this page
// shows the result immediately after saving so the calculation is visibly demonstrated.

import { useState, useEffect, useCallback } from 'react';
import { purchaseLotService } from '../../services/operations/purchaseLotService';
import { rawMaterialService } from '../../services/operations/rawMaterialService';
import { supplierService } from '../../services/supplier/supplierService';
import type { PurchaseLotFormData, PurchaseLotItemFormData, PurchaseLotResult, PurchaseLotListItem } from '../../types/noshdesk';
import type { RawMaterial } from '../../types/noshdesk';
import type { SupplierListItem } from '../../types/supplier';
import { getErrorMessage } from '../../utils/getErrorMessage';

const inputStyle: React.CSSProperties = {
  width: '100%', border: '1px solid var(--rs-neutral-300)', borderRadius: 'var(--rs-radius)',
  padding: '8px 12px', fontSize: '13px', color: 'var(--rs-neutral-900)', background: 'var(--rs-white)', boxSizing: 'border-box',
};
const labelStyle: React.CSSProperties = {
  display: 'block', fontSize: '13px', fontWeight: 500, color: 'var(--rs-neutral-900)', marginBottom: '4px',
};

const emptyForm = (): PurchaseLotFormData => ({
  supplierId: '', purchaseDate: new Date().toISOString().slice(0, 10),
  invoiceNumber: '', taxAmount: 0, deliveryCharge: 0, paidBy: '', notes: '', items: [],
});

export default function PurchasesPage() {
  const [lots, setLots] = useState<PurchaseLotListItem[]>([]);
  const [rawMaterials, setRawMaterials] = useState<RawMaterial[]>([]);
  const [suppliers, setSuppliers] = useState<SupplierListItem[]>([]);
  const [loading, setLoading] = useState(true);
  const [pageError, setPageError] = useState('');
  const [showForm, setShowForm] = useState(false);
  const [form, setForm] = useState<PurchaseLotFormData>(emptyForm());
  const [submitting, setSubmitting] = useState(false);
  const [formError, setFormError] = useState('');
  const [lastResult, setLastResult] = useState<PurchaseLotResult | null>(null);

  const load = useCallback(async () => {
    setLoading(true);
    setPageError('');
    try {
      const [lotsRes, materialsRes, supplierList] = await Promise.all([
        purchaseLotService.getAll(),
        rawMaterialService.getAll(true),
        supplierService.getAll(),
      ]);
      setLots(lotsRes.data);
      setRawMaterials(materialsRes.data);
      setSuppliers(supplierList);
    } catch {
      setPageError('Failed to load purchases. Please try again.');
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => { load(); }, [load]);

  const openCreate = () => { setForm(emptyForm()); setFormError(''); setLastResult(null); setShowForm(true); };

  const addItem = () => {
    if (rawMaterials.length === 0) return;
    const item: PurchaseLotItemFormData = { rawMaterialId: rawMaterials[0].id, quantity: 0, unit: rawMaterials[0].unit, lineAmount: 0 };
    setForm(f => ({ ...f, items: [...f.items, item] }));
  };
  const updateItem = (i: number, patch: Partial<PurchaseLotItemFormData>) =>
    setForm(f => ({ ...f, items: f.items.map((it, idx) => (idx === i ? { ...it, ...patch } : it)) }));
  const removeItem = (i: number) => setForm(f => ({ ...f, items: f.items.filter((_, idx) => idx !== i) }));

  const subtotal = form.items.reduce((sum, i) => sum + (i.lineAmount || 0), 0);
  const total = subtotal + (form.taxAmount || 0) + (form.deliveryCharge || 0);

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setSubmitting(true);
    setFormError('');
    try {
      const res = await purchaseLotService.create(form);
      setLastResult(res.data);
      await load();
    } catch (err: unknown) {
      setFormError(getErrorMessage(err, 'Failed to record purchase. Please try again.'));
    } finally {
      setSubmitting(false);
    }
  };

  return (
    <div style={{ padding: '24px', maxWidth: '1000px', margin: '0 auto' }}>
      <div style={{
        background: 'var(--rs-white)', borderRadius: 'var(--rs-radius)', padding: '20px 24px',
        marginBottom: '20px', border: '1px solid var(--rs-neutral-300)',
        display: 'flex', alignItems: 'center', justifyContent: 'space-between'
      }}>
        <div>
          <h1 style={{ fontSize: '20px', fontWeight: '600', color: 'var(--rs-neutral-900)', margin: 0 }}>Purchases</h1>
          <p style={{ fontSize: '13px', color: 'var(--rs-neutral-600)', margin: '4px 0 0 0' }}>
            Record raw-material purchases. Tax and delivery are automatically prorated into each line's landed cost.
          </p>
        </div>
        <button onClick={openCreate} style={{
          background: 'var(--rs-primary)', color: 'var(--rs-white)', border: 'none',
          padding: '8px 16px', borderRadius: 'var(--rs-radius)', fontSize: '13px', fontWeight: '500', cursor: 'pointer'
        }}>
          + Record Purchase
        </button>
      </div>

      {pageError && (
        <div style={{ background: 'var(--rs-danger-bg)', border: '1px solid var(--rs-danger)', color: 'var(--rs-danger)', padding: '12px 16px', borderRadius: 'var(--rs-radius)', marginBottom: '16px', fontSize: '13px' }}>
          {pageError}
        </div>
      )}

      {loading ? (
        <div style={{ textAlign: 'center', padding: '64px', color: 'var(--rs-neutral-600)' }}>Loading purchases...</div>
      ) : lots.length === 0 ? (
        <div style={{ textAlign: 'center', padding: '64px', color: 'var(--rs-neutral-600)' }}>No purchases recorded yet.</div>
      ) : (
        <div style={{ background: 'var(--rs-white)', borderRadius: 'var(--rs-radius)', border: '1px solid var(--rs-neutral-300)', overflow: 'hidden' }}>
          <table style={{ width: '100%', borderCollapse: 'collapse', fontSize: '14px' }}>
            <thead>
              <tr style={{ background: 'var(--rs-neutral-100)', borderBottom: '1px solid var(--rs-neutral-300)' }}>
                <th style={{ textAlign: 'left', padding: '12px 16px', color: 'var(--rs-neutral-600)', fontWeight: '500' }}>Date</th>
                <th style={{ textAlign: 'left', padding: '12px 16px', color: 'var(--rs-neutral-600)', fontWeight: '500' }}>Vendor</th>
                <th style={{ textAlign: 'left', padding: '12px 16px', color: 'var(--rs-neutral-600)', fontWeight: '500' }}>Invoice #</th>
                <th style={{ textAlign: 'right', padding: '12px 16px', color: 'var(--rs-neutral-600)', fontWeight: '500' }}>Lines</th>
                <th style={{ textAlign: 'right', padding: '12px 16px', color: 'var(--rs-neutral-600)', fontWeight: '500' }}>Tax</th>
                <th style={{ textAlign: 'right', padding: '12px 16px', color: 'var(--rs-neutral-600)', fontWeight: '500' }}>Delivery</th>
                <th style={{ textAlign: 'right', padding: '12px 16px', color: 'var(--rs-neutral-600)', fontWeight: '500' }}>Total</th>
              </tr>
            </thead>
            <tbody>
              {lots.map((l, i) => (
                <tr key={l.id} style={{ borderBottom: i < lots.length - 1 ? '1px solid var(--rs-neutral-300)' : 'none' }}>
                  <td style={{ padding: '12px 16px', color: 'var(--rs-neutral-900)' }}>{new Date(l.purchaseDate).toLocaleDateString()}</td>
                  <td style={{ padding: '12px 16px', fontWeight: '500', color: 'var(--rs-neutral-900)' }}>{l.supplierName}</td>
                  <td style={{ padding: '12px 16px', color: 'var(--rs-neutral-600)' }}>{l.invoiceNumber || '—'}</td>
                  <td style={{ padding: '12px 16px', textAlign: 'right', color: 'var(--rs-neutral-600)' }}>{l.lineCount}</td>
                  <td style={{ padding: '12px 16px', textAlign: 'right', color: 'var(--rs-neutral-600)' }}>₹{l.taxAmount.toFixed(2)}</td>
                  <td style={{ padding: '12px 16px', textAlign: 'right', color: 'var(--rs-neutral-600)' }}>₹{l.deliveryCharge.toFixed(2)}</td>
                  <td style={{ padding: '12px 16px', textAlign: 'right', fontWeight: '600', color: 'var(--rs-neutral-900)' }}>₹{l.totalAmount.toFixed(2)}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}

      {showForm && (
        <div style={{ position: 'fixed', inset: 0, background: 'rgba(0,0,0,0.4)', display: 'flex', alignItems: 'center', justifyContent: 'center', zIndex: 50, padding: '16px', overflowY: 'auto' }}>
          <div style={{ background: 'var(--rs-white)', borderRadius: 'var(--rs-radius)', boxShadow: '0 20px 60px rgba(0,0,0,0.2)', width: '100%', maxWidth: '640px', padding: '24px', maxHeight: '90vh', overflowY: 'auto' }}>
            {!lastResult ? (
              <>
                <h2 style={{ fontSize: '16px', fontWeight: '600', color: 'var(--rs-neutral-900)', margin: '0 0 16px 0' }}>Record Purchase</h2>
                <form onSubmit={handleSubmit} style={{ display: 'flex', flexDirection: 'column', gap: '14px' }}>
                  {formError && (
                    <div style={{ background: 'var(--rs-danger-bg)', border: '1px solid var(--rs-danger)', color: 'var(--rs-danger)', padding: '10px 14px', borderRadius: 'var(--rs-radius)', fontSize: '13px' }}>
                      {formError}
                    </div>
                  )}
                  <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: '14px' }}>
                    <div>
                      <label style={labelStyle}>Vendor / Supplier *</label>
                      <select required value={form.supplierId} onChange={e => setForm(f => ({ ...f, supplierId: e.target.value }))} style={inputStyle}>
                        <option value="">Select vendor...</option>
                        {suppliers.map(s => <option key={s.supplierId} value={s.supplierId}>{s.name}</option>)}
                      </select>
                    </div>
                    <div>
                      <label style={labelStyle}>Purchase Date *</label>
                      <input required type="date" value={form.purchaseDate} onChange={e => setForm(f => ({ ...f, purchaseDate: e.target.value }))} style={inputStyle} />
                    </div>
                    <div>
                      <label style={labelStyle}>Invoice / Bill No.</label>
                      <input value={form.invoiceNumber} onChange={e => setForm(f => ({ ...f, invoiceNumber: e.target.value }))} style={inputStyle} />
                    </div>
                    <div>
                      <label style={labelStyle}>Paid By</label>
                      <input value={form.paidBy} onChange={e => setForm(f => ({ ...f, paidBy: e.target.value }))} placeholder="e.g. Owner - Bank" style={inputStyle} />
                    </div>
                  </div>

                  <div>
                    <p style={{ fontSize: '13px', fontWeight: 600, color: 'var(--rs-neutral-900)', margin: '0 0 10px 0' }}>Raw Materials</p>
                    {form.items.map((item, i) => (
                      <div key={i} style={{ display: 'grid', gridTemplateColumns: '2fr 1fr 1fr 1fr auto', gap: '8px', marginBottom: '8px', alignItems: 'center' }}>
                        <select value={item.rawMaterialId} onChange={e => {
                          const m = rawMaterials.find(x => x.id === e.target.value);
                          updateItem(i, { rawMaterialId: e.target.value, unit: m?.unit ?? item.unit });
                        }} style={inputStyle}>
                          {rawMaterials.map(m => <option key={m.id} value={m.id}>{m.name}</option>)}
                        </select>
                        <input type="number" min={0} step={0.01} value={item.quantity} onChange={e => updateItem(i, { quantity: Number(e.target.value) || 0 })} placeholder="Qty" style={inputStyle} />
                        <input value={item.unit} onChange={e => updateItem(i, { unit: e.target.value })} placeholder="Unit" style={inputStyle} />
                        <input type="number" min={0} step={0.01} value={item.lineAmount} onChange={e => updateItem(i, { lineAmount: Number(e.target.value) || 0 })} placeholder="Amount ₹" style={inputStyle} />
                        <button type="button" onClick={() => removeItem(i)} style={{ color: 'var(--rs-danger)', background: 'none', border: 'none', cursor: 'pointer', fontSize: '13px' }}>✕</button>
                      </div>
                    ))}
                    <button type="button" onClick={addItem} disabled={rawMaterials.length === 0} style={{ marginTop: '4px', background: 'var(--rs-primary-tint)', color: 'var(--rs-primary)', border: 'none', padding: '6px 12px', borderRadius: 'var(--rs-radius)', fontSize: '13px', cursor: 'pointer' }}>
                      + Add Line
                    </button>
                  </div>

                  <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: '14px' }}>
                    <div>
                      <label style={labelStyle}>Tax / VAT (₹)</label>
                      <input type="number" min={0} step={0.01} value={form.taxAmount} onChange={e => setForm(f => ({ ...f, taxAmount: Number(e.target.value) || 0 }))} style={inputStyle} />
                    </div>
                    <div>
                      <label style={labelStyle}>Delivery Charges (₹)</label>
                      <input type="number" min={0} step={0.01} value={form.deliveryCharge} onChange={e => setForm(f => ({ ...f, deliveryCharge: Number(e.target.value) || 0 }))} style={inputStyle} />
                    </div>
                  </div>

                  <div style={{ background: 'var(--rs-neutral-100)', borderRadius: 'var(--rs-radius)', padding: '12px 16px', fontSize: '13px', display: 'flex', justifyContent: 'space-between' }}>
                    <span style={{ color: 'var(--rs-neutral-600)' }}>Subtotal ₹{subtotal.toFixed(2)} + Tax ₹{(form.taxAmount || 0).toFixed(2)} + Delivery ₹{(form.deliveryCharge || 0).toFixed(2)}</span>
                    <strong style={{ color: 'var(--rs-neutral-900)' }}>Total ₹{total.toFixed(2)}</strong>
                  </div>

                  <div style={{ display: 'flex', gap: '12px', justifyContent: 'flex-end', paddingTop: '8px', borderTop: '1px solid var(--rs-neutral-300)' }}>
                    <button type="button" onClick={() => setShowForm(false)} style={{ padding: '8px 16px', fontSize: '13px', border: '1px solid var(--rs-neutral-300)', borderRadius: 'var(--rs-radius)', color: 'var(--rs-neutral-900)', background: 'var(--rs-white)', cursor: 'pointer' }}>
                      Cancel
                    </button>
                    <button type="submit" disabled={submitting || form.items.length === 0} style={{ padding: '8px 16px', fontSize: '13px', border: 'none', borderRadius: 'var(--rs-radius)', color: 'var(--rs-white)', background: 'var(--rs-primary)', cursor: submitting ? 'not-allowed' : 'pointer', opacity: submitting ? 0.6 : 1 }}>
                      {submitting ? 'Saving...' : 'Record Purchase'}
                    </button>
                  </div>
                </form>
              </>
            ) : (
              <>
                <h2 style={{ fontSize: '16px', fontWeight: '600', color: 'var(--rs-success)', margin: '0 0 4px 0' }}>✓ Purchase Recorded</h2>
                <p style={{ fontSize: '13px', color: 'var(--rs-neutral-600)', margin: '0 0 16px 0' }}>Landed cost per raw material:</p>
                <table style={{ width: '100%', borderCollapse: 'collapse', fontSize: '13px', marginBottom: '16px' }}>
                  <thead>
                    <tr style={{ background: 'var(--rs-neutral-100)' }}>
                      <th style={{ textAlign: 'left', padding: '8px' }}>Material</th>
                      <th style={{ textAlign: 'right', padding: '8px' }}>Base Cost/Unit</th>
                      <th style={{ textAlign: 'right', padding: '8px' }}>+Tax</th>
                      <th style={{ textAlign: 'right', padding: '8px' }}>+Delivery</th>
                      <th style={{ textAlign: 'right', padding: '8px' }}>Landed Cost/Unit</th>
                      <th style={{ textAlign: 'right', padding: '8px' }}>Stock After</th>
                    </tr>
                  </thead>
                  <tbody>
                    {lastResult.items.map(it => (
                      <tr key={it.rawMaterialId} style={{ borderTop: '1px solid var(--rs-neutral-300)' }}>
                        <td style={{ padding: '8px', fontWeight: 500 }}>{it.rawMaterialName}</td>
                        <td style={{ padding: '8px', textAlign: 'right' }}>₹{it.baseUnitCost.toFixed(4)}</td>
                        <td style={{ padding: '8px', textAlign: 'right' }}>₹{it.allocatedTax.toFixed(2)}</td>
                        <td style={{ padding: '8px', textAlign: 'right' }}>₹{it.allocatedDelivery.toFixed(2)}</td>
                        <td style={{ padding: '8px', textAlign: 'right', fontWeight: 600, color: 'var(--rs-primary)' }}>₹{it.landedUnitCost.toFixed(4)}</td>
                        <td style={{ padding: '8px', textAlign: 'right' }}>{it.stockBefore} → {it.stockAfter} {it.unit}</td>
                      </tr>
                    ))}
                  </tbody>
                </table>
                <div style={{ display: 'flex', justifyContent: 'flex-end', gap: '12px' }}>
                  <button onClick={() => setShowForm(false)} style={{ padding: '8px 16px', fontSize: '13px', border: 'none', borderRadius: 'var(--rs-radius)', color: 'var(--rs-white)', background: 'var(--rs-primary)', cursor: 'pointer' }}>
                    Done
                  </button>
                </div>
              </>
            )}
          </div>
        </div>
      )}
    </div>
  );
}
