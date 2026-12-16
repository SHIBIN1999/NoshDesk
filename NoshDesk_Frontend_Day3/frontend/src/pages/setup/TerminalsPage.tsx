// NoshDesk Day 1 — "Business Setup -> Sales Terminals" screen.
// Central Warehouse is seeded once per tenant and shown read-only-ish (still editable via
// the API, but the UI doesn't offer to create a second one) since it's the default
// finished-goods stock location.

import { useState, useEffect, useCallback } from 'react';
import { terminalService } from '../../services/setup/terminalService';
import type { Terminal, TerminalFormData, TerminalType } from '../../types/noshdesk';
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

const typeLabel: Record<TerminalType, string> = {
  CentralWarehouse: 'Central Warehouse',
  Online: 'Online',
  PopUp: 'Pop-Up',
  OwnStore: 'Own Store',
  Partner: 'Partner',
  Aggregator: 'Aggregator',
};

const emptyForm: TerminalFormData = { name: '', type: 'OwnStore', location: '' };

export default function TerminalsPage() {
  const [terminals, setTerminals] = useState<Terminal[]>([]);
  const [loading, setLoading] = useState(true);
  const [pageError, setPageError] = useState('');
  const [showForm, setShowForm] = useState(false);
  const [form, setForm] = useState<TerminalFormData>(emptyForm);
  const [submitting, setSubmitting] = useState(false);
  const [formError, setFormError] = useState('');

  const load = useCallback(async () => {
    setLoading(true);
    setPageError('');
    try {
      const res = await terminalService.getAll(true);
      setTerminals(res.data);
    } catch {
      setPageError('Failed to load sales terminals. Please try again.');
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => { load(); }, [load]);

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setSubmitting(true);
    setFormError('');
    try {
      await terminalService.create(form);
      setShowForm(false);
      setForm(emptyForm);
      await load();
    } catch (err: unknown) {
      setFormError(getErrorMessage(err, 'An error occurred. Please try again.'));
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
            Sales Terminals
          </h1>
          <p style={{ fontSize: '13px', color: 'var(--rs-neutral-600)', margin: '4px 0 0 0' }}>
            Central Warehouse plus every channel you sell through
          </p>
        </div>
        <button onClick={() => { setForm(emptyForm); setFormError(''); setShowForm(true); }} style={{
          background: 'var(--rs-primary)', color: 'var(--rs-white)', border: 'none',
          padding: '8px 16px', borderRadius: 'var(--rs-radius)', fontSize: '13px', fontWeight: '500', cursor: 'pointer'
        }}>
          + Add Terminal
        </button>
      </div>

      {pageError && (
        <div style={{ background: 'var(--rs-danger-bg)', border: '1px solid var(--rs-danger)', color: 'var(--rs-danger)', padding: '12px 16px', borderRadius: 'var(--rs-radius)', marginBottom: '16px', fontSize: '13px' }}>
          {pageError}
        </div>
      )}

      {loading ? (
        <div style={{ textAlign: 'center', padding: '64px', color: 'var(--rs-neutral-600)' }}>Loading terminals...</div>
      ) : (
        <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fill, minmax(240px, 1fr))', gap: '14px' }}>
          {terminals.map(t => (
            <div key={t.id} style={{ background: 'var(--rs-white)', border: '1px solid var(--rs-neutral-300)', borderRadius: 'var(--rs-radius)', padding: '16px' }}>
              <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'flex-start' }}>
                <h3 style={{ fontSize: '15px', fontWeight: 600, color: 'var(--rs-neutral-900)', margin: 0 }}>{t.name}</h3>
                {t.type === 'CentralWarehouse' && (
                  <span style={{ fontSize: '11px', fontWeight: 500, color: 'var(--rs-primary)', background: 'var(--rs-primary-tint)', borderRadius: '4px', padding: '2px 6px' }}>
                    Default
                  </span>
                )}
              </div>
              <p style={{ fontSize: '12px', color: 'var(--rs-neutral-600)', margin: '4px 0 0 0' }}>{typeLabel[t.type]}</p>
              {t.location && <p style={{ fontSize: '12px', color: 'var(--rs-neutral-600)', margin: '4px 0 0 0' }}>📍 {t.location}</p>}
              {t.partnerName && <p style={{ fontSize: '12px', color: 'var(--rs-neutral-600)', margin: '4px 0 0 0' }}>🤝 {t.partnerName}</p>}
            </div>
          ))}
        </div>
      )}

      {showForm && (
        <div style={{ position: 'fixed', inset: 0, background: 'rgba(0,0,0,0.4)', display: 'flex', alignItems: 'center', justifyContent: 'center', zIndex: 50, padding: '16px' }}>
          <div style={{ background: 'var(--rs-white)', borderRadius: 'var(--rs-radius)', boxShadow: '0 20px 60px rgba(0,0,0,0.2)', width: '100%', maxWidth: '440px', padding: '24px' }}>
            <h2 style={{ fontSize: '16px', fontWeight: '600', color: 'var(--rs-neutral-900)', margin: '0 0 16px 0' }}>New Terminal</h2>
            <form onSubmit={handleSubmit} style={{ display: 'flex', flexDirection: 'column', gap: '14px' }}>
              {formError && (
                <div style={{ background: 'var(--rs-danger-bg)', border: '1px solid var(--rs-danger)', color: 'var(--rs-danger)', padding: '10px 14px', borderRadius: 'var(--rs-radius)', fontSize: '13px' }}>
                  {formError}
                </div>
              )}
              <div>
                <label style={labelStyle}>Name *</label>
                <input required maxLength={200} value={form.name} onChange={e => setForm(f => ({ ...f, name: e.target.value }))} placeholder="e.g. Sunday Market Stall" style={inputStyle} />
              </div>
              <div>
                <label style={labelStyle}>Type *</label>
                <select value={form.type} onChange={e => setForm(f => ({ ...f, type: e.target.value as TerminalType }))} style={inputStyle}>
                  <option value="OwnStore">Own Store</option>
                  <option value="Online">Online</option>
                  <option value="PopUp">Pop-Up</option>
                  <option value="Partner">Partner</option>
                  <option value="Aggregator">Aggregator</option>
                </select>
              </div>
              <div>
                <label style={labelStyle}>Location</label>
                <input maxLength={300} value={form.location} onChange={e => setForm(f => ({ ...f, location: e.target.value }))} style={inputStyle} />
              </div>
              {(form.type === 'Partner' || form.type === 'Aggregator') && (
                <div>
                  <label style={labelStyle}>Partner Name</label>
                  <input maxLength={200} value={form.partnerName ?? ''} onChange={e => setForm(f => ({ ...f, partnerName: e.target.value }))} style={inputStyle} />
                </div>
              )}
              <div style={{ display: 'flex', gap: '12px', justifyContent: 'flex-end', paddingTop: '8px', borderTop: '1px solid var(--rs-neutral-300)', marginTop: '4px' }}>
                <button type="button" onClick={() => setShowForm(false)} style={{ padding: '8px 16px', fontSize: '13px', border: '1px solid var(--rs-neutral-300)', borderRadius: 'var(--rs-radius)', color: 'var(--rs-neutral-900)', background: 'var(--rs-white)', cursor: 'pointer' }}>
                  Cancel
                </button>
                <button type="submit" disabled={submitting} style={{ padding: '8px 16px', fontSize: '13px', border: 'none', borderRadius: 'var(--rs-radius)', color: 'var(--rs-white)', background: 'var(--rs-primary)', cursor: submitting ? 'not-allowed' : 'pointer', opacity: submitting ? 0.6 : 1 }}>
                  {submitting ? 'Saving...' : 'Create'}
                </button>
              </div>
            </form>
          </div>
        </div>
      )}
    </div>
  );
}
