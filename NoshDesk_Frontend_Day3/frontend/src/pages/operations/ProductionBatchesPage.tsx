// NoshDesk Day 2 — "Operations -> Production & Stock -> Production -> + Add Batch".
// A failed batch (insufficient raw materials) shows the server's clean-failure message
// verbatim — no partial stock changes ever occur, per the Day 2 acceptance rule.

import { useState, useEffect, useCallback } from 'react';
import { productionBatchService } from '../../services/operations/productionBatchService';
import { productService } from '../../services/catalog/productService';
import type { ProductionBatchFormData, ProductionBatchResult, ProductionBatchListItem } from '../../types/noshdesk';
import type { Product } from '../../types/catalog';
import { getErrorMessage } from '../../utils/getErrorMessage';

const inputStyle: React.CSSProperties = {
  width: '100%', border: '1px solid var(--rs-neutral-300)', borderRadius: 'var(--rs-radius)',
  padding: '8px 12px', fontSize: '13px', color: 'var(--rs-neutral-900)', background: 'var(--rs-white)', boxSizing: 'border-box',
};
const labelStyle: React.CSSProperties = {
  display: 'block', fontSize: '13px', fontWeight: 500, color: 'var(--rs-neutral-900)', marginBottom: '4px',
};

const emptyForm = (): ProductionBatchFormData => ({
  productId: '', useRecipe: true, actualYield: 0, manufactureDate: new Date().toISOString().slice(0, 10), notes: '',
});

export default function ProductionBatchesPage() {
  const [batches, setBatches] = useState<ProductionBatchListItem[]>([]);
  const [products, setProducts] = useState<Product[]>([]);
  const [loading, setLoading] = useState(true);
  const [pageError, setPageError] = useState('');
  const [showForm, setShowForm] = useState(false);
  const [form, setForm] = useState<ProductionBatchFormData>(emptyForm());
  const [submitting, setSubmitting] = useState(false);
  const [formError, setFormError] = useState('');
  const [lastResult, setLastResult] = useState<ProductionBatchResult | null>(null);

  const load = useCallback(async () => {
    setLoading(true);
    setPageError('');
    try {
      const [batchesRes, productsRes] = await Promise.all([
        productionBatchService.getAll(),
        productService.getAll({ isActive: true }),
      ]);
      setBatches(batchesRes.data);
      setProducts(productsRes.data);
    } catch {
      setPageError('Failed to load production batches. Please try again.');
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => { load(); }, [load]);

  const openCreate = () => { setForm(emptyForm()); setFormError(''); setLastResult(null); setShowForm(true); };

  const selectedProduct = products.find(p => p.id === form.productId);

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setSubmitting(true);
    setFormError('');
    try {
      const res = await productionBatchService.create(form);
      setLastResult(res.data);
      await load();
    } catch (err: unknown) {
      setFormError(getErrorMessage(err, 'Failed to create production batch. Please try again.'));
    } finally {
      setSubmitting(false);
    }
  };

  return (
    <div style={{ padding: '24px', maxWidth: '900px', margin: '0 auto' }}>
      <div style={{
        background: 'var(--rs-white)', borderRadius: 'var(--rs-radius)', padding: '20px 24px',
        marginBottom: '20px', border: '1px solid var(--rs-neutral-300)',
        display: 'flex', alignItems: 'center', justifyContent: 'space-between'
      }}>
        <div>
          <h1 style={{ fontSize: '20px', fontWeight: '600', color: 'var(--rs-neutral-900)', margin: 0 }}>Production</h1>
          <p style={{ fontSize: '13px', color: 'var(--rs-neutral-600)', margin: '4px 0 0 0' }}>
            Produce finished stock from raw materials. A batch that needs more material than you have will fail cleanly — nothing is deducted.
          </p>
        </div>
        <button onClick={openCreate} style={{
          background: 'var(--rs-primary)', color: 'var(--rs-white)', border: 'none',
          padding: '8px 16px', borderRadius: 'var(--rs-radius)', fontSize: '13px', fontWeight: '500', cursor: 'pointer'
        }}>
          + Add Batch
        </button>
      </div>

      {pageError && (
        <div style={{ background: 'var(--rs-danger-bg)', border: '1px solid var(--rs-danger)', color: 'var(--rs-danger)', padding: '12px 16px', borderRadius: 'var(--rs-radius)', marginBottom: '16px', fontSize: '13px' }}>
          {pageError}
        </div>
      )}

      {loading ? (
        <div style={{ textAlign: 'center', padding: '64px', color: 'var(--rs-neutral-600)' }}>Loading batches...</div>
      ) : batches.length === 0 ? (
        <div style={{ textAlign: 'center', padding: '64px', color: 'var(--rs-neutral-600)' }}>No production batches yet.</div>
      ) : (
        <div style={{ background: 'var(--rs-white)', borderRadius: 'var(--rs-radius)', border: '1px solid var(--rs-neutral-300)', overflow: 'hidden' }}>
          <table style={{ width: '100%', borderCollapse: 'collapse', fontSize: '14px' }}>
            <thead>
              <tr style={{ background: 'var(--rs-neutral-100)', borderBottom: '1px solid var(--rs-neutral-300)' }}>
                <th style={{ textAlign: 'left', padding: '12px 16px', color: 'var(--rs-neutral-600)', fontWeight: '500' }}>Batch Code</th>
                <th style={{ textAlign: 'left', padding: '12px 16px', color: 'var(--rs-neutral-600)', fontWeight: '500' }}>Product</th>
                <th style={{ textAlign: 'left', padding: '12px 16px', color: 'var(--rs-neutral-600)', fontWeight: '500' }}>Manufactured</th>
                <th style={{ textAlign: 'left', padding: '12px 16px', color: 'var(--rs-neutral-600)', fontWeight: '500' }}>Expiry</th>
                <th style={{ textAlign: 'right', padding: '12px 16px', color: 'var(--rs-neutral-600)', fontWeight: '500' }}>Yield</th>
                <th style={{ textAlign: 'right', padding: '12px 16px', color: 'var(--rs-neutral-600)', fontWeight: '500' }}>Available</th>
                <th style={{ textAlign: 'right', padding: '12px 16px', color: 'var(--rs-neutral-600)', fontWeight: '500' }}>Unit Cost</th>
              </tr>
            </thead>
            <tbody>
              {batches.map((b, i) => (
                <tr key={b.id} style={{ borderBottom: i < batches.length - 1 ? '1px solid var(--rs-neutral-300)' : 'none' }}>
                  <td style={{ padding: '12px 16px', fontWeight: '500', color: 'var(--rs-neutral-900)' }}>{b.batchCode}</td>
                  <td style={{ padding: '12px 16px', color: 'var(--rs-neutral-900)' }}>{b.productName}</td>
                  <td style={{ padding: '12px 16px', color: 'var(--rs-neutral-600)' }}>{new Date(b.manufactureDate).toLocaleDateString()}</td>
                  <td style={{ padding: '12px 16px', color: 'var(--rs-neutral-600)' }}>{b.expiryDate ? new Date(b.expiryDate).toLocaleDateString() : '—'}</td>
                  <td style={{ padding: '12px 16px', textAlign: 'right', color: 'var(--rs-neutral-600)' }}>{b.actualYield}</td>
                  <td style={{ padding: '12px 16px', textAlign: 'right', fontWeight: 600, color: 'var(--rs-neutral-900)' }}>{b.quantityAvailable}</td>
                  <td style={{ padding: '12px 16px', textAlign: 'right', color: 'var(--rs-neutral-600)' }}>₹{b.unitCostSnapshot.toFixed(2)}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}

      {showForm && (
        <div style={{ position: 'fixed', inset: 0, background: 'rgba(0,0,0,0.4)', display: 'flex', alignItems: 'center', justifyContent: 'center', zIndex: 50, padding: '16px', overflowY: 'auto' }}>
          <div style={{ background: 'var(--rs-white)', borderRadius: 'var(--rs-radius)', boxShadow: '0 20px 60px rgba(0,0,0,0.2)', width: '100%', maxWidth: '520px', padding: '24px', maxHeight: '90vh', overflowY: 'auto' }}>
            {!lastResult ? (
              <>
                <h2 style={{ fontSize: '16px', fontWeight: '600', color: 'var(--rs-neutral-900)', margin: '0 0 16px 0' }}>Add Production Batch</h2>
                <form onSubmit={handleSubmit} style={{ display: 'flex', flexDirection: 'column', gap: '14px' }}>
                  {formError && (
                    <div style={{ background: 'var(--rs-danger-bg)', border: '1px solid var(--rs-danger)', color: 'var(--rs-danger)', padding: '10px 14px', borderRadius: 'var(--rs-radius)', fontSize: '13px' }}>
                      {formError}
                    </div>
                  )}
                  <div>
                    <label style={labelStyle}>Product *</label>
                    <select required value={form.productId} onChange={e => setForm(f => ({ ...f, productId: e.target.value }))} style={inputStyle}>
                      <option value="">Select product...</option>
                      {products.map(p => <option key={p.id} value={p.id}>{p.name} ({p.productType})</option>)}
                    </select>
                    {selectedProduct && !selectedProduct.hasActiveRecipe && (
                      <p style={{ fontSize: '12px', color: 'var(--rs-neutral-600)', marginTop: '4px' }}>
                        No active recipe for this product — use Manual Cost below.
                      </p>
                    )}
                  </div>

                  <div style={{ display: 'flex', alignItems: 'center', gap: '10px' }}>
                    <input type="checkbox" id="useRecipe" checked={form.useRecipe} onChange={e => setForm(f => ({ ...f, useRecipe: e.target.checked }))} />
                    <label htmlFor="useRecipe" style={{ ...labelStyle, marginBottom: 0 }}>Use Recipe (auto-consumes raw materials, auto-calculates cost)</label>
                  </div>

                  {!form.useRecipe && (
                    <div>
                      <label style={labelStyle}>Manual Cost Per Unit (₹) *</label>
                      <input required type="number" min={0} step={0.01} value={form.manualUnitCost ?? ''}
                        onChange={e => setForm(f => ({ ...f, manualUnitCost: Number(e.target.value) || 0 }))} style={inputStyle} />
                    </div>
                  )}

                  <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: '14px' }}>
                    <div>
                      <label style={labelStyle}>Actual Yield *</label>
                      <input required type="number" min={0.01} step={0.01} value={form.actualYield}
                        onChange={e => setForm(f => ({ ...f, actualYield: Number(e.target.value) || 0 }))} style={inputStyle} />
                    </div>
                    <div>
                      <label style={labelStyle}>Manufacture Date *</label>
                      <input required type="date" value={form.manufactureDate} onChange={e => setForm(f => ({ ...f, manufactureDate: e.target.value }))} style={inputStyle} />
                    </div>
                  </div>

                  <div>
                    <label style={labelStyle}>Notes</label>
                    <textarea rows={2} value={form.notes} onChange={e => setForm(f => ({ ...f, notes: e.target.value }))} style={{ ...inputStyle, resize: 'vertical' }} />
                  </div>

                  <div style={{ display: 'flex', gap: '12px', justifyContent: 'flex-end', paddingTop: '8px', borderTop: '1px solid var(--rs-neutral-300)' }}>
                    <button type="button" onClick={() => setShowForm(false)} style={{ padding: '8px 16px', fontSize: '13px', border: '1px solid var(--rs-neutral-300)', borderRadius: 'var(--rs-radius)', color: 'var(--rs-neutral-900)', background: 'var(--rs-white)', cursor: 'pointer' }}>
                      Cancel
                    </button>
                    <button type="submit" disabled={submitting} style={{ padding: '8px 16px', fontSize: '13px', border: 'none', borderRadius: 'var(--rs-radius)', color: 'var(--rs-white)', background: 'var(--rs-primary)', cursor: submitting ? 'not-allowed' : 'pointer', opacity: submitting ? 0.6 : 1 }}>
                      {submitting ? 'Producing...' : 'Create Batch'}
                    </button>
                  </div>
                </form>
              </>
            ) : (
              <>
                <h2 style={{ fontSize: '16px', fontWeight: '600', color: 'var(--rs-success)', margin: '0 0 4px 0' }}>✓ Batch {lastResult.batchCode} Produced</h2>
                <p style={{ fontSize: '13px', color: 'var(--rs-neutral-600)', margin: '0 0 12px 0' }}>
                  {lastResult.actualYield} units at ₹{lastResult.unitCostSnapshot.toFixed(2)}/unit (₹{lastResult.totalBatchCost.toFixed(2)} total).
                  Central stock: {lastResult.centralStockBefore} → {lastResult.centralStockAfter}.
                </p>
                {lastResult.consumption.length > 0 && (
                  <>
                    <p style={{ fontSize: '13px', fontWeight: 600, margin: '0 0 8px 0' }}>Raw materials consumed:</p>
                    <table style={{ width: '100%', borderCollapse: 'collapse', fontSize: '13px', marginBottom: '16px' }}>
                      <thead>
                        <tr style={{ background: 'var(--rs-neutral-100)' }}>
                          <th style={{ textAlign: 'left', padding: '8px' }}>Material</th>
                          <th style={{ textAlign: 'right', padding: '8px' }}>Consumed</th>
                          <th style={{ textAlign: 'right', padding: '8px' }}>Stock</th>
                        </tr>
                      </thead>
                      <tbody>
                        {lastResult.consumption.map(c => (
                          <tr key={c.rawMaterialId} style={{ borderTop: '1px solid var(--rs-neutral-300)' }}>
                            <td style={{ padding: '8px', fontWeight: 500 }}>{c.rawMaterialName}</td>
                            <td style={{ padding: '8px', textAlign: 'right' }}>{c.quantityConsumed} {c.unit}</td>
                            <td style={{ padding: '8px', textAlign: 'right' }}>{c.stockBefore} → {c.stockAfter} {c.unit}</td>
                          </tr>
                        ))}
                      </tbody>
                    </table>
                  </>
                )}
                <div style={{ display: 'flex', justifyContent: 'flex-end' }}>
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
