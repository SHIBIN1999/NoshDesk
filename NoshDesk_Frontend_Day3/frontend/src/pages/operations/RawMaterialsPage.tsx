// NoshDesk Day 1 — "Operations -> Inventory -> Raw Materials" screen.
// Stock is always shown as derived (from PurchaseLotItem.QuantityRemaining server-side) —
// this page never lets the user type in a raw stock number directly.

import { useState, useEffect, useCallback } from 'react';
import { rawMaterialService } from '../../services/operations/rawMaterialService';
import type { RawMaterial, RawMaterialFormData, RawMaterialWasteFormData } from '../../types/noshdesk';
import { getErrorMessage } from '../../utils/getErrorMessage';

const inputStyle: React.CSSProperties = {
  width: '100%',
  border: '1px solid var(--rs-neutral-300)',
  borderRadius: 'var(--rs-radius)',
  padding: '8px 12px',
  fontSize: '13px',
  color: 'var(--rs-neutral-900)',
  background: 'var(--rs-white)',
  boxSizing: 'border-box',
};

const labelStyle: React.CSSProperties = {
  display: 'block',
  fontSize: '13px',
  fontWeight: 500,
  color: 'var(--rs-neutral-900)',
  marginBottom: '4px',
};

type Modal = { mode: 'create' } | { mode: 'edit'; material: RawMaterial } | { mode: 'waste'; material: RawMaterial } | null;

const emptyForm: RawMaterialFormData = { name: '', category: '', unit: '', reorderLevel: 0 };

export default function RawMaterialsPage() {
  const [materials, setMaterials] = useState<RawMaterial[]>([]);
  const [loading, setLoading] = useState(true);
  const [pageError, setPageError] = useState('');
  const [modal, setModal] = useState<Modal>(null);
  const [form, setForm] = useState<RawMaterialFormData>(emptyForm);
  const [wasteForm, setWasteForm] = useState<RawMaterialWasteFormData>({ quantity: 0, reason: '' });
  const [submitting, setSubmitting] = useState(false);
  const [formError, setFormError] = useState('');

  const load = useCallback(async () => {
    setLoading(true);
    setPageError('');
    try {
      const res = await rawMaterialService.getAll(true);
      setMaterials(res.data);
    } catch {
      setPageError('Failed to load raw materials. Please try again.');
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => { load(); }, [load]);

  const openCreate = () => { setForm(emptyForm); setFormError(''); setModal({ mode: 'create' }); };
  const openEdit = (m: RawMaterial) => {
    setForm({ name: m.name, category: m.category, unit: m.unit, reorderLevel: m.reorderLevel, isActive: m.isActive });
    setFormError('');
    setModal({ mode: 'edit', material: m });
  };
  const openWaste = (m: RawMaterial) => {
    setWasteForm({ quantity: 0, reason: '' });
    setFormError('');
    setModal({ mode: 'waste', material: m });
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setSubmitting(true);
    setFormError('');
    try {
      if (modal?.mode === 'edit') {
        await rawMaterialService.update(modal.material.id, { ...form, isActive: true });
      } else {
        await rawMaterialService.create(form);
      }
      setModal(null);
      await load();
    } catch (err: unknown) {
      setFormError(getErrorMessage(err, 'An error occurred. Please try again.'));
    } finally {
      setSubmitting(false);
    }
  };

  const handleWasteSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (modal?.mode !== 'waste') return;
    setSubmitting(true);
    setFormError('');
    try {
      await rawMaterialService.waste(modal.material.id, wasteForm);
      setModal(null);
      await load();
    } catch (err: unknown) {
      setFormError(getErrorMessage(err, 'Failed to record waste.'));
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
          <h1 style={{ fontSize: '20px', fontWeight: '600', color: 'var(--rs-neutral-900)', margin: 0 }}>
            Raw Materials
          </h1>
          <p style={{ fontSize: '13px', color: 'var(--rs-neutral-600)', margin: '4px 0 0 0' }}>
            Materials used in recipes. Stock is derived from recorded purchases — it can't be edited directly here.
          </p>
        </div>
        <button onClick={openCreate} style={{
          background: 'var(--rs-primary)', color: 'var(--rs-white)', border: 'none',
          padding: '8px 16px', borderRadius: 'var(--rs-radius)', fontSize: '13px', fontWeight: '500', cursor: 'pointer'
        }}>
          + Add Raw Material
        </button>
      </div>

      {pageError && (
        <div style={{ background: 'var(--rs-danger-bg)', border: '1px solid var(--rs-danger)', color: 'var(--rs-danger)', padding: '12px 16px', borderRadius: 'var(--rs-radius)', marginBottom: '16px', fontSize: '13px' }}>
          {pageError}
        </div>
      )}

      {loading ? (
        <div style={{ textAlign: 'center', padding: '64px', color: 'var(--rs-neutral-600)' }}>Loading raw materials...</div>
      ) : materials.length === 0 ? (
        <div style={{ textAlign: 'center', padding: '64px', color: 'var(--rs-neutral-600)' }}>
          <p style={{ fontSize: '16px', margin: 0 }}>No raw materials yet</p>
          <p style={{ fontSize: '13px', marginTop: '4px' }}>Add your first raw material to start building recipes</p>
        </div>
      ) : (
        <div style={{ background: 'var(--rs-white)', borderRadius: 'var(--rs-radius)', border: '1px solid var(--rs-neutral-300)', overflow: 'hidden' }}>
          <table style={{ width: '100%', borderCollapse: 'collapse', fontSize: '14px' }}>
            <thead>
              <tr style={{ background: 'var(--rs-neutral-100)', borderBottom: '1px solid var(--rs-neutral-300)' }}>
                <th style={{ textAlign: 'left', padding: '12px 16px', color: 'var(--rs-neutral-600)', fontWeight: '500' }}>Name</th>
                <th style={{ textAlign: 'left', padding: '12px 16px', color: 'var(--rs-neutral-600)', fontWeight: '500' }}>Category</th>
                <th style={{ textAlign: 'left', padding: '12px 16px', color: 'var(--rs-neutral-600)', fontWeight: '500' }}>Unit</th>
                <th style={{ textAlign: 'right', padding: '12px 16px', color: 'var(--rs-neutral-600)', fontWeight: '500' }}>Current Stock</th>
                <th style={{ textAlign: 'right', padding: '12px 16px', color: 'var(--rs-neutral-600)', fontWeight: '500' }}>Latest Landed Cost</th>
                <th style={{ textAlign: 'right', padding: '12px 16px', color: 'var(--rs-neutral-600)', fontWeight: '500' }}>Reorder Level</th>
                <th style={{ textAlign: 'right', padding: '12px 16px', color: 'var(--rs-neutral-600)', fontWeight: '500' }}>Actions</th>
              </tr>
            </thead>
            <tbody>
              {materials.map((m, i) => (
                <tr key={m.id} style={{ borderBottom: i < materials.length - 1 ? '1px solid var(--rs-neutral-300)' : 'none' }}>
                  <td style={{ padding: '12px 16px', fontWeight: '500', color: 'var(--rs-neutral-900)' }}>{m.name}</td>
                  <td style={{ padding: '12px 16px', color: 'var(--rs-neutral-600)' }}>{m.category || '—'}</td>
                  <td style={{ padding: '12px 16px', color: 'var(--rs-neutral-600)' }}>{m.unit}</td>
                  <td style={{ padding: '12px 16px', textAlign: 'right', color: m.isLowStock ? 'var(--rs-danger)' : 'var(--rs-neutral-900)', fontWeight: m.isLowStock ? 600 : 400 }}>
                    {m.currentStock} {m.unit}{m.isLowStock ? ' ⚠️' : ''}
                  </td>
                  <td style={{ padding: '12px 16px', textAlign: 'right', color: 'var(--rs-neutral-600)' }}>
                    {m.latestLandedCost != null ? `₹${m.latestLandedCost.toFixed(4)}` : '—'}
                    {m.lastPurchaseDate && (
                      <div style={{ fontSize: '11px', color: 'var(--rs-neutral-400)' }}>
                        {new Date(m.lastPurchaseDate).toLocaleDateString()}
                      </div>
                    )}
                  </td>
                  <td style={{ padding: '12px 16px', textAlign: 'right', color: 'var(--rs-neutral-600)' }}>{m.reorderLevel} {m.unit}</td>
                  <td style={{ padding: '12px 16px', textAlign: 'right' }}>
                    <button onClick={() => openEdit(m)} style={{ color: 'var(--rs-primary)', background: 'none', border: 'none', fontSize: '13px', fontWeight: '500', cursor: 'pointer', marginRight: '10px' }}>
                      Edit
                    </button>
                    <button onClick={() => openWaste(m)} style={{ color: 'var(--rs-danger)', background: 'none', border: 'none', fontSize: '13px', fontWeight: '500', cursor: 'pointer' }}>
                      Waste
                    </button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}

      {modal && (modal.mode === 'create' || modal.mode === 'edit') && (
        <div style={{ position: 'fixed', inset: 0, background: 'rgba(0,0,0,0.4)', display: 'flex', alignItems: 'center', justifyContent: 'center', zIndex: 50, padding: '16px' }}>
          <div style={{ background: 'var(--rs-white)', borderRadius: 'var(--rs-radius)', boxShadow: '0 20px 60px rgba(0,0,0,0.2)', width: '100%', maxWidth: '440px', padding: '24px' }}>
            <h2 style={{ fontSize: '16px', fontWeight: '600', color: 'var(--rs-neutral-900)', margin: '0 0 16px 0' }}>
              {modal.mode === 'edit' ? 'Edit Raw Material' : 'New Raw Material'}
            </h2>
            <form onSubmit={handleSubmit} style={{ display: 'flex', flexDirection: 'column', gap: '14px' }}>
              {formError && (
                <div style={{ background: 'var(--rs-danger-bg)', border: '1px solid var(--rs-danger)', color: 'var(--rs-danger)', padding: '10px 14px', borderRadius: 'var(--rs-radius)', fontSize: '13px' }}>
                  {formError}
                </div>
              )}
              <div>
                <label style={labelStyle}>Name *</label>
                <input required maxLength={200} value={form.name} onChange={e => setForm(f => ({ ...f, name: e.target.value }))} style={inputStyle} />
              </div>
              <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: '14px' }}>
                <div>
                  <label style={labelStyle}>Category</label>
                  <input maxLength={100} value={form.category} onChange={e => setForm(f => ({ ...f, category: e.target.value }))} placeholder="e.g. Nuts" style={inputStyle} />
                </div>
                <div>
                  <label style={labelStyle}>Unit *</label>
                  <input required maxLength={20} value={form.unit} onChange={e => setForm(f => ({ ...f, unit: e.target.value }))} placeholder="e.g. g, kg, pcs" style={inputStyle} />
                </div>
              </div>
              <div>
                <label style={labelStyle}>Reorder Level</label>
                <input type="number" min={0} step={0.01} value={form.reorderLevel} onChange={e => setForm(f => ({ ...f, reorderLevel: Number(e.target.value) || 0 }))} style={inputStyle} />
              </div>
              <div style={{ display: 'flex', gap: '12px', justifyContent: 'flex-end', paddingTop: '8px', borderTop: '1px solid var(--rs-neutral-300)', marginTop: '4px' }}>
                <button type="button" onClick={() => setModal(null)} style={{ padding: '8px 16px', fontSize: '13px', border: '1px solid var(--rs-neutral-300)', borderRadius: 'var(--rs-radius)', color: 'var(--rs-neutral-900)', background: 'var(--rs-white)', cursor: 'pointer' }}>
                  Cancel
                </button>
                <button type="submit" disabled={submitting} style={{ padding: '8px 16px', fontSize: '13px', border: 'none', borderRadius: 'var(--rs-radius)', color: 'var(--rs-white)', background: 'var(--rs-primary)', cursor: submitting ? 'not-allowed' : 'pointer', opacity: submitting ? 0.6 : 1 }}>
                  {submitting ? 'Saving...' : modal.mode === 'edit' ? 'Update' : 'Create'}
                </button>
              </div>
            </form>
          </div>
        </div>
      )}

      {modal && modal.mode === 'waste' && (
        <div style={{ position: 'fixed', inset: 0, background: 'rgba(0,0,0,0.4)', display: 'flex', alignItems: 'center', justifyContent: 'center', zIndex: 50, padding: '16px' }}>
          <div style={{ background: 'var(--rs-white)', borderRadius: 'var(--rs-radius)', boxShadow: '0 20px 60px rgba(0,0,0,0.2)', width: '100%', maxWidth: '400px', padding: '24px' }}>
            <h2 style={{ fontSize: '16px', fontWeight: '600', color: 'var(--rs-neutral-900)', margin: '0 0 4px 0' }}>Record Waste</h2>
            <p style={{ fontSize: '12px', color: 'var(--rs-neutral-600)', margin: '0 0 16px 0' }}>
              {modal.material.name} — {modal.material.currentStock} {modal.material.unit} currently in stock. Oldest / soonest-expiring lots are consumed first.
            </p>
            <form onSubmit={handleWasteSubmit} style={{ display: 'flex', flexDirection: 'column', gap: '14px' }}>
              {formError && (
                <div style={{ background: 'var(--rs-danger-bg)', border: '1px solid var(--rs-danger)', color: 'var(--rs-danger)', padding: '10px 14px', borderRadius: 'var(--rs-radius)', fontSize: '13px' }}>
                  {formError}
                </div>
              )}
              <div>
                <label style={labelStyle}>Quantity ({modal.material.unit}) *</label>
                <input required type="number" min={0.01} max={modal.material.currentStock} step={0.01} value={wasteForm.quantity}
                  onChange={e => setWasteForm(f => ({ ...f, quantity: Number(e.target.value) || 0 }))} style={inputStyle} />
              </div>
              <div>
                <label style={labelStyle}>Reason *</label>
                <input required maxLength={500} value={wasteForm.reason} onChange={e => setWasteForm(f => ({ ...f, reason: e.target.value }))} placeholder="e.g. Spoiled, damaged in storage" style={inputStyle} />
              </div>
              <div style={{ display: 'flex', gap: '12px', justifyContent: 'flex-end', paddingTop: '8px', borderTop: '1px solid var(--rs-neutral-300)' }}>
                <button type="button" onClick={() => setModal(null)} style={{ padding: '8px 16px', fontSize: '13px', border: '1px solid var(--rs-neutral-300)', borderRadius: 'var(--rs-radius)', color: 'var(--rs-neutral-900)', background: 'var(--rs-white)', cursor: 'pointer' }}>
                  Cancel
                </button>
                <button type="submit" disabled={submitting} style={{ padding: '8px 16px', fontSize: '13px', border: 'none', borderRadius: 'var(--rs-radius)', color: 'var(--rs-white)', background: 'var(--rs-danger)', cursor: submitting ? 'not-allowed' : 'pointer', opacity: submitting ? 0.6 : 1 }}>
                  {submitting ? 'Saving...' : 'Record Waste'}
                </button>
              </div>
            </form>
          </div>
        </div>
      )}
    </div>
  );
}
