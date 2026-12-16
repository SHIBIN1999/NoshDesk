// NoshDesk Day 2 — "Operations -> Production & Stock -> Allocation".
// Allocate (Central -> Terminal), Return (Terminal -> Central), Waste (Terminal -> gone).
// Every line shows its running reconciliation (Allocated = Sold+Returned+Wasted+AtTerminal).

import { useState, useEffect, useCallback } from 'react';
import { stockAllocationService } from '../../services/operations/stockAllocationService';
import { productionBatchService } from '../../services/operations/productionBatchService';
import { terminalService } from '../../services/setup/terminalService';
import type { StockAllocationLineItem, AllocateFormData } from '../../types/noshdesk';
import type { ProductionBatchListItem } from '../../types/noshdesk';
import type { Terminal } from '../../types/noshdesk';
import { getErrorMessage } from '../../utils/getErrorMessage';

const inputStyle: React.CSSProperties = {
  width: '100%', border: '1px solid var(--rs-neutral-300)', borderRadius: 'var(--rs-radius)',
  padding: '8px 12px', fontSize: '13px', color: 'var(--rs-neutral-900)', background: 'var(--rs-white)', boxSizing: 'border-box',
};
const labelStyle: React.CSSProperties = {
  display: 'block', fontSize: '13px', fontWeight: 500, color: 'var(--rs-neutral-900)', marginBottom: '4px',
};

type ActionModal =
  | { mode: 'allocate' }
  | { mode: 'return' | 'waste'; line: StockAllocationLineItem }
  | null;

export default function AllocationPage() {
  const [lines, setLines] = useState<StockAllocationLineItem[]>([]);
  const [batches, setBatches] = useState<ProductionBatchListItem[]>([]);
  const [terminals, setTerminals] = useState<Terminal[]>([]);
  const [loading, setLoading] = useState(true);
  const [pageError, setPageError] = useState('');
  const [modal, setModal] = useState<ActionModal>(null);
  const [allocateForm, setAllocateForm] = useState<AllocateFormData>({ terminalId: '', productionBatchId: '', quantity: 0, notes: '' });
  const [qtyInput, setQtyInput] = useState(0);
  const [reasonInput, setReasonInput] = useState('');
  const [submitting, setSubmitting] = useState(false);
  const [formError, setFormError] = useState('');

  const load = useCallback(async () => {
    setLoading(true);
    setPageError('');
    try {
      const [linesRes, batchesRes, terminalsRes] = await Promise.all([
        stockAllocationService.getAll({ currentOnly: false }),
        productionBatchService.getAll(),
        terminalService.getAll(true),
      ]);
      setLines(linesRes.data);
      setBatches(batchesRes.data.filter(b => b.quantityAvailable > 0));
      setTerminals(terminalsRes.data.filter(t => t.type !== 'CentralWarehouse'));
    } catch {
      setPageError('Failed to load allocations. Please try again.');
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => { load(); }, [load]);

  const openAllocate = () => {
    setAllocateForm({ terminalId: '', productionBatchId: '', quantity: 0, notes: '' });
    setFormError('');
    setModal({ mode: 'allocate' });
  };
  const openReturn = (line: StockAllocationLineItem) => { setQtyInput(0); setFormError(''); setModal({ mode: 'return', line }); };
  const openWaste = (line: StockAllocationLineItem) => { setQtyInput(0); setReasonInput(''); setFormError(''); setModal({ mode: 'waste', line }); };

  const handleAllocate = async (e: React.FormEvent) => {
    e.preventDefault();
    setSubmitting(true);
    setFormError('');
    try {
      await stockAllocationService.allocate(allocateForm);
      setModal(null);
      await load();
    } catch (err: unknown) {
      setFormError(getErrorMessage(err, 'Failed to allocate stock.'));
    } finally {
      setSubmitting(false);
    }
  };

  const handleReturn = async (e: React.FormEvent) => {
    e.preventDefault();
    if (modal?.mode !== 'return') return;
    setSubmitting(true);
    setFormError('');
    try {
      await stockAllocationService.returnStock({ stockAllocationLineId: modal.line.stockAllocationLineId, quantity: qtyInput });
      setModal(null);
      await load();
    } catch (err: unknown) {
      setFormError(getErrorMessage(err, 'Failed to return stock.'));
    } finally {
      setSubmitting(false);
    }
  };

  const handleWaste = async (e: React.FormEvent) => {
    e.preventDefault();
    if (modal?.mode !== 'waste') return;
    setSubmitting(true);
    setFormError('');
    try {
      await stockAllocationService.wasteStock({ stockAllocationLineId: modal.line.stockAllocationLineId, quantity: qtyInput, reason: reasonInput });
      setModal(null);
      await load();
    } catch (err: unknown) {
      setFormError(getErrorMessage(err, 'Failed to record waste.'));
    } finally {
      setSubmitting(false);
    }
  };

  return (
    <div style={{ padding: '24px', maxWidth: '1100px', margin: '0 auto' }}>
      <div style={{
        background: 'var(--rs-white)', borderRadius: 'var(--rs-radius)', padding: '20px 24px',
        marginBottom: '20px', border: '1px solid var(--rs-neutral-300)',
        display: 'flex', alignItems: 'center', justifyContent: 'space-between'
      }}>
        <div>
          <h1 style={{ fontSize: '20px', fontWeight: '600', color: 'var(--rs-neutral-900)', margin: 0 }}>Stock Allocation</h1>
          <p style={{ fontSize: '13px', color: 'var(--rs-neutral-600)', margin: '4px 0 0 0' }}>
            Send finished stock from Central Warehouse to a selling terminal, or bring it back / record waste.
          </p>
        </div>
        <button onClick={openAllocate} style={{
          background: 'var(--rs-primary)', color: 'var(--rs-white)', border: 'none',
          padding: '8px 16px', borderRadius: 'var(--rs-radius)', fontSize: '13px', fontWeight: '500', cursor: 'pointer'
        }}>
          + Allocate
        </button>
      </div>

      {pageError && (
        <div style={{ background: 'var(--rs-danger-bg)', border: '1px solid var(--rs-danger)', color: 'var(--rs-danger)', padding: '12px 16px', borderRadius: 'var(--rs-radius)', marginBottom: '16px', fontSize: '13px' }}>
          {pageError}
        </div>
      )}

      {loading ? (
        <div style={{ textAlign: 'center', padding: '64px', color: 'var(--rs-neutral-600)' }}>Loading allocations...</div>
      ) : lines.length === 0 ? (
        <div style={{ textAlign: 'center', padding: '64px', color: 'var(--rs-neutral-600)' }}>No stock has been allocated yet.</div>
      ) : (
        <div style={{ background: 'var(--rs-white)', borderRadius: 'var(--rs-radius)', border: '1px solid var(--rs-neutral-300)', overflow: 'hidden' }}>
          <table style={{ width: '100%', borderCollapse: 'collapse', fontSize: '13px' }}>
            <thead>
              <tr style={{ background: 'var(--rs-neutral-100)', borderBottom: '1px solid var(--rs-neutral-300)' }}>
                <th style={{ textAlign: 'left', padding: '10px 14px', color: 'var(--rs-neutral-600)', fontWeight: '500' }}>Terminal</th>
                <th style={{ textAlign: 'left', padding: '10px 14px', color: 'var(--rs-neutral-600)', fontWeight: '500' }}>Product / Batch</th>
                <th style={{ textAlign: 'right', padding: '10px 14px', color: 'var(--rs-neutral-600)', fontWeight: '500' }}>Allocated</th>
                <th style={{ textAlign: 'right', padding: '10px 14px', color: 'var(--rs-neutral-600)', fontWeight: '500' }}>Sold</th>
                <th style={{ textAlign: 'right', padding: '10px 14px', color: 'var(--rs-neutral-600)', fontWeight: '500' }}>Returned</th>
                <th style={{ textAlign: 'right', padding: '10px 14px', color: 'var(--rs-neutral-600)', fontWeight: '500' }}>Wasted</th>
                <th style={{ textAlign: 'right', padding: '10px 14px', color: 'var(--rs-neutral-600)', fontWeight: '500' }}>At Terminal</th>
                <th style={{ textAlign: 'right', padding: '10px 14px', color: 'var(--rs-neutral-600)', fontWeight: '500' }}>Actions</th>
              </tr>
            </thead>
            <tbody>
              {lines.map((l, i) => (
                <tr key={l.stockAllocationLineId} style={{ borderBottom: i < lines.length - 1 ? '1px solid var(--rs-neutral-300)' : 'none' }}>
                  <td style={{ padding: '10px 14px', fontWeight: '500', color: 'var(--rs-neutral-900)' }}>{l.terminalName}</td>
                  <td style={{ padding: '10px 14px', color: 'var(--rs-neutral-600)' }}>{l.productName} <span style={{ color: 'var(--rs-neutral-400)' }}>({l.batchCode})</span></td>
                  <td style={{ padding: '10px 14px', textAlign: 'right' }}>{l.quantityAllocated}</td>
                  <td style={{ padding: '10px 14px', textAlign: 'right' }}>{l.quantitySold}</td>
                  <td style={{ padding: '10px 14px', textAlign: 'right' }}>{l.quantityReturned}</td>
                  <td style={{ padding: '10px 14px', textAlign: 'right' }}>{l.quantityWasted}</td>
                  <td style={{ padding: '10px 14px', textAlign: 'right', fontWeight: 600 }}>{l.quantityAtTerminal}</td>
                  <td style={{ padding: '10px 14px', textAlign: 'right' }}>
                    {l.quantityAtTerminal > 0 && (
                      <>
                        <button onClick={() => openReturn(l)} style={{ color: 'var(--rs-primary)', background: 'none', border: 'none', fontSize: '12px', fontWeight: '500', cursor: 'pointer', marginRight: '10px' }}>
                          Return
                        </button>
                        <button onClick={() => openWaste(l)} style={{ color: 'var(--rs-danger)', background: 'none', border: 'none', fontSize: '12px', fontWeight: '500', cursor: 'pointer' }}>
                          Waste
                        </button>
                      </>
                    )}
                    {!l.isReconciled && (
                      <span style={{ marginLeft: '8px', fontSize: '11px', color: 'var(--rs-danger)' }}>⚠ unreconciled</span>
                    )}
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}

      {modal?.mode === 'allocate' && (
        <div style={{ position: 'fixed', inset: 0, background: 'rgba(0,0,0,0.4)', display: 'flex', alignItems: 'center', justifyContent: 'center', zIndex: 50, padding: '16px' }}>
          <div style={{ background: 'var(--rs-white)', borderRadius: 'var(--rs-radius)', boxShadow: '0 20px 60px rgba(0,0,0,0.2)', width: '100%', maxWidth: '440px', padding: '24px' }}>
            <h2 style={{ fontSize: '16px', fontWeight: '600', color: 'var(--rs-neutral-900)', margin: '0 0 16px 0' }}>Allocate Stock</h2>
            <form onSubmit={handleAllocate} style={{ display: 'flex', flexDirection: 'column', gap: '14px' }}>
              {formError && (
                <div style={{ background: 'var(--rs-danger-bg)', border: '1px solid var(--rs-danger)', color: 'var(--rs-danger)', padding: '10px 14px', borderRadius: 'var(--rs-radius)', fontSize: '13px' }}>
                  {formError}
                </div>
              )}
              <div>
                <label style={labelStyle}>Terminal *</label>
                <select required value={allocateForm.terminalId} onChange={e => setAllocateForm(f => ({ ...f, terminalId: e.target.value }))} style={inputStyle}>
                  <option value="">Select terminal...</option>
                  {terminals.map(t => <option key={t.id} value={t.id}>{t.name}</option>)}
                </select>
              </div>
              <div>
                <label style={labelStyle}>Batch *</label>
                <select required value={allocateForm.productionBatchId} onChange={e => setAllocateForm(f => ({ ...f, productionBatchId: e.target.value }))} style={inputStyle}>
                  <option value="">Select batch...</option>
                  {batches.map(b => <option key={b.id} value={b.id}>{b.productName} — {b.batchCode} ({b.quantityAvailable} available)</option>)}
                </select>
              </div>
              <div>
                <label style={labelStyle}>Quantity *</label>
                <input required type="number" min={0.01} step={0.01} value={allocateForm.quantity}
                  onChange={e => setAllocateForm(f => ({ ...f, quantity: Number(e.target.value) || 0 }))} style={inputStyle} />
              </div>
              <div style={{ display: 'flex', gap: '12px', justifyContent: 'flex-end', paddingTop: '8px', borderTop: '1px solid var(--rs-neutral-300)' }}>
                <button type="button" onClick={() => setModal(null)} style={{ padding: '8px 16px', fontSize: '13px', border: '1px solid var(--rs-neutral-300)', borderRadius: 'var(--rs-radius)', color: 'var(--rs-neutral-900)', background: 'var(--rs-white)', cursor: 'pointer' }}>
                  Cancel
                </button>
                <button type="submit" disabled={submitting} style={{ padding: '8px 16px', fontSize: '13px', border: 'none', borderRadius: 'var(--rs-radius)', color: 'var(--rs-white)', background: 'var(--rs-primary)', cursor: submitting ? 'not-allowed' : 'pointer', opacity: submitting ? 0.6 : 1 }}>
                  {submitting ? 'Allocating...' : 'Allocate'}
                </button>
              </div>
            </form>
          </div>
        </div>
      )}

      {(modal?.mode === 'return' || modal?.mode === 'waste') && (
        <div style={{ position: 'fixed', inset: 0, background: 'rgba(0,0,0,0.4)', display: 'flex', alignItems: 'center', justifyContent: 'center', zIndex: 50, padding: '16px' }}>
          <div style={{ background: 'var(--rs-white)', borderRadius: 'var(--rs-radius)', boxShadow: '0 20px 60px rgba(0,0,0,0.2)', width: '100%', maxWidth: '400px', padding: '24px' }}>
            <h2 style={{ fontSize: '16px', fontWeight: '600', color: 'var(--rs-neutral-900)', margin: '0 0 4px 0' }}>
              {modal.mode === 'return' ? 'Return to Central' : 'Record Waste'}
            </h2>
            <p style={{ fontSize: '12px', color: 'var(--rs-neutral-600)', margin: '0 0 16px 0' }}>
              {modal.line.productName} at {modal.line.terminalName} — {modal.line.quantityAtTerminal} currently at terminal.
            </p>
            <form onSubmit={modal.mode === 'return' ? handleReturn : handleWaste} style={{ display: 'flex', flexDirection: 'column', gap: '14px' }}>
              {formError && (
                <div style={{ background: 'var(--rs-danger-bg)', border: '1px solid var(--rs-danger)', color: 'var(--rs-danger)', padding: '10px 14px', borderRadius: 'var(--rs-radius)', fontSize: '13px' }}>
                  {formError}
                </div>
              )}
              <div>
                <label style={labelStyle}>Quantity *</label>
                <input required type="number" min={0.01} max={modal.line.quantityAtTerminal} step={0.01} value={qtyInput}
                  onChange={e => setQtyInput(Number(e.target.value) || 0)} style={inputStyle} />
              </div>
              {modal.mode === 'waste' && (
                <div>
                  <label style={labelStyle}>Reason *</label>
                  <input required value={reasonInput} onChange={e => setReasonInput(e.target.value)} style={inputStyle} />
                </div>
              )}
              <div style={{ display: 'flex', gap: '12px', justifyContent: 'flex-end', paddingTop: '8px', borderTop: '1px solid var(--rs-neutral-300)' }}>
                <button type="button" onClick={() => setModal(null)} style={{ padding: '8px 16px', fontSize: '13px', border: '1px solid var(--rs-neutral-300)', borderRadius: 'var(--rs-radius)', color: 'var(--rs-neutral-900)', background: 'var(--rs-white)', cursor: 'pointer' }}>
                  Cancel
                </button>
                <button type="submit" disabled={submitting} style={{ padding: '8px 16px', fontSize: '13px', border: 'none', borderRadius: 'var(--rs-radius)', color: 'var(--rs-white)', background: modal.mode === 'waste' ? 'var(--rs-danger)' : 'var(--rs-primary)', cursor: submitting ? 'not-allowed' : 'pointer', opacity: submitting ? 0.6 : 1 }}>
                  {submitting ? 'Saving...' : modal.mode === 'return' ? 'Return' : 'Record Waste'}
                </button>
              </div>
            </form>
          </div>
        </div>
      )}
    </div>
  );
}
