// NoshDesk Day 3 — "Operations -> Finance -> Operating Expenses" (spec §10).

import { useState, useEffect, useCallback } from 'react';
import { expenseService } from '../../services/finance/expenseService';
import { terminalService } from '../../services/setup/terminalService';
import type { Expense, ExpenseFormData } from '../../types/noshdeskDay3';
import type { Terminal } from '../../types/noshdesk';
import { getErrorMessage } from '../../utils/getErrorMessage';

const inputStyle: React.CSSProperties = {
  width: '100%', border: '1px solid var(--rs-neutral-300)', borderRadius: 'var(--rs-radius)',
  padding: '8px 12px', fontSize: '13px', color: 'var(--rs-neutral-900)', background: 'var(--rs-white)', boxSizing: 'border-box',
};
const labelStyle: React.CSSProperties = {
  display: 'block', fontSize: '13px', fontWeight: 500, color: 'var(--rs-neutral-900)', marginBottom: '4px',
};

const emptyForm = (): ExpenseFormData => ({
  expenseDate: new Date().toISOString().slice(0, 10),
  scope: 'Common', terminalId: undefined, category: '', amount: 0, paidBy: '', notes: '', classification: 'Opex',
});

export default function ExpensesPage() {
  const [expenses, setExpenses] = useState<Expense[]>([]);
  const [terminals, setTerminals] = useState<Terminal[]>([]);
  const [loading, setLoading] = useState(true);
  const [pageError, setPageError] = useState('');
  const [showForm, setShowForm] = useState(false);
  const [form, setForm] = useState<ExpenseFormData>(emptyForm());
  const [submitting, setSubmitting] = useState(false);
  const [formError, setFormError] = useState('');

  const load = useCallback(async () => {
    setLoading(true);
    setPageError('');
    try {
      const [expRes, termRes] = await Promise.all([expenseService.getAll(), terminalService.getAll(true)]);
      setExpenses(expRes.data);
      setTerminals(termRes.data.filter(t => t.type !== 'CentralWarehouse'));
    } catch {
      setPageError('Failed to load expenses. Please try again.');
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => { load(); }, [load]);

  const openCreate = () => { setForm(emptyForm()); setFormError(''); setShowForm(true); };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setSubmitting(true);
    setFormError('');
    try {
      await expenseService.create({ ...form, terminalId: form.scope === 'Terminal' ? form.terminalId : undefined });
      setShowForm(false);
      await load();
    } catch (err: unknown) {
      setFormError(getErrorMessage(err, 'Failed to record expense.'));
    } finally {
      setSubmitting(false);
    }
  };

  return (
    <div style={{ padding: '24px', maxWidth: '1000px', margin: '0 auto' }}>
      <div style={{ background: 'var(--rs-white)', borderRadius: 'var(--rs-radius)', padding: '20px 24px', marginBottom: '20px', border: '1px solid var(--rs-neutral-300)', display: 'flex', alignItems: 'center', justifyContent: 'space-between' }}>
        <div>
          <h1 style={{ fontSize: '20px', fontWeight: '600', color: 'var(--rs-neutral-900)', margin: 0 }}>Operating Expenses</h1>
          <p style={{ fontSize: '13px', color: 'var(--rs-neutral-600)', margin: '4px 0 0 0' }}>
            Rent, fuel, wages, and other operating spend. Raw-material purchases are recorded under Purchases, not here.
          </p>
        </div>
        <button onClick={openCreate} style={{ background: 'var(--rs-primary)', color: 'var(--rs-white)', border: 'none', padding: '8px 16px', borderRadius: 'var(--rs-radius)', fontSize: '13px', fontWeight: '500', cursor: 'pointer' }}>
          + Record Expense
        </button>
      </div>

      {pageError && (
        <div style={{ background: 'var(--rs-danger-bg)', border: '1px solid var(--rs-danger)', color: 'var(--rs-danger)', padding: '12px 16px', borderRadius: 'var(--rs-radius)', marginBottom: '16px', fontSize: '13px' }}>
          {pageError}
        </div>
      )}

      {loading ? (
        <div style={{ textAlign: 'center', padding: '64px', color: 'var(--rs-neutral-600)' }}>Loading expenses...</div>
      ) : expenses.length === 0 ? (
        <div style={{ textAlign: 'center', padding: '64px', color: 'var(--rs-neutral-600)' }}>No expenses recorded yet.</div>
      ) : (
        <div style={{ background: 'var(--rs-white)', borderRadius: 'var(--rs-radius)', border: '1px solid var(--rs-neutral-300)', overflow: 'hidden' }}>
          <table style={{ width: '100%', borderCollapse: 'collapse', fontSize: '13px' }}>
            <thead>
              <tr style={{ background: 'var(--rs-neutral-100)', borderBottom: '1px solid var(--rs-neutral-300)' }}>
                <th style={{ textAlign: 'left', padding: '10px 14px', color: 'var(--rs-neutral-600)' }}>Date</th>
                <th style={{ textAlign: 'left', padding: '10px 14px', color: 'var(--rs-neutral-600)' }}>Scope</th>
                <th style={{ textAlign: 'left', padding: '10px 14px', color: 'var(--rs-neutral-600)' }}>Category</th>
                <th style={{ textAlign: 'right', padding: '10px 14px', color: 'var(--rs-neutral-600)' }}>Amount</th>
                <th style={{ textAlign: 'left', padding: '10px 14px', color: 'var(--rs-neutral-600)' }}>Paid By</th>
                <th style={{ textAlign: 'left', padding: '10px 14px', color: 'var(--rs-neutral-600)' }}>Notes</th>
              </tr>
            </thead>
            <tbody>
              {expenses.map((ex, i) => (
                <tr key={ex.id} style={{ borderBottom: i < expenses.length - 1 ? '1px solid var(--rs-neutral-300)' : 'none' }}>
                  <td style={{ padding: '10px 14px', color: 'var(--rs-neutral-600)' }}>{new Date(ex.expenseDate).toLocaleDateString()}</td>
                  <td style={{ padding: '10px 14px' }}>{ex.scope === 'Terminal' ? ex.terminalName ?? 'Terminal' : 'Common'}</td>
                  <td style={{ padding: '10px 14px', fontWeight: 500, color: 'var(--rs-neutral-900)' }}>{ex.category}</td>
                  <td style={{ padding: '10px 14px', textAlign: 'right', fontWeight: 600 }}>₹{ex.amount.toFixed(2)}</td>
                  <td style={{ padding: '10px 14px', color: 'var(--rs-neutral-600)' }}>{ex.paidBy ?? '—'}</td>
                  <td style={{ padding: '10px 14px', color: 'var(--rs-neutral-600)' }}>{ex.notes ?? '—'}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}

      {showForm && (
        <div style={{ position: 'fixed', inset: 0, background: 'rgba(0,0,0,0.4)', display: 'flex', alignItems: 'center', justifyContent: 'center', zIndex: 50, padding: '16px' }}>
          <div style={{ background: 'var(--rs-white)', borderRadius: 'var(--rs-radius)', width: '100%', maxWidth: '440px', padding: '24px', maxHeight: '90vh', overflowY: 'auto' }}>
            <h2 style={{ fontSize: '16px', fontWeight: 600, margin: '0 0 16px 0', color: 'var(--rs-neutral-900)' }}>Record Expense</h2>
            <form onSubmit={handleSubmit} style={{ display: 'flex', flexDirection: 'column', gap: '14px' }}>
              {formError && <div style={{ background: 'var(--rs-danger-bg)', border: '1px solid var(--rs-danger)', color: 'var(--rs-danger)', padding: '10px 14px', borderRadius: 'var(--rs-radius)', fontSize: '13px' }}>{formError}</div>}
              <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: '14px' }}>
                <div>
                  <label style={labelStyle}>Date *</label>
                  <input required type="date" value={form.expenseDate} onChange={e => setForm(f => ({ ...f, expenseDate: e.target.value }))} style={inputStyle} />
                </div>
                <div>
                  <label style={labelStyle}>Scope *</label>
                  <select value={form.scope} onChange={e => setForm(f => ({ ...f, scope: e.target.value as 'Terminal' | 'Common' }))} style={inputStyle}>
                    <option value="Common">Common</option>
                    <option value="Terminal">Terminal</option>
                  </select>
                </div>
              </div>
              {form.scope === 'Terminal' && (
                <div>
                  <label style={labelStyle}>Terminal *</label>
                  <select required value={form.terminalId ?? ''} onChange={e => setForm(f => ({ ...f, terminalId: e.target.value }))} style={inputStyle}>
                    <option value="">Select terminal...</option>
                    {terminals.map(t => <option key={t.id} value={t.id}>{t.name}</option>)}
                  </select>
                </div>
              )}
              <div>
                <label style={labelStyle}>Category *</label>
                <input required value={form.category} onChange={e => setForm(f => ({ ...f, category: e.target.value }))} placeholder="e.g. Fuel, Rent, Wages" style={inputStyle} />
              </div>
              <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: '14px' }}>
                <div>
                  <label style={labelStyle}>Amount (₹) *</label>
                  <input required type="number" min={0.01} step={0.01} value={form.amount} onChange={e => setForm(f => ({ ...f, amount: Number(e.target.value) || 0 }))} style={inputStyle} />
                </div>
                <div>
                  <label style={labelStyle}>Classification</label>
                  <select value={form.classification} onChange={e => setForm(f => ({ ...f, classification: e.target.value as 'Cogs' | 'Opex' }))} style={inputStyle}>
                    <option value="Opex">Operating (Opex)</option>
                    <option value="Cogs">Cost of Goods (COGS)</option>
                  </select>
                </div>
              </div>
              <div>
                <label style={labelStyle}>Paid By</label>
                <input value={form.paidBy} onChange={e => setForm(f => ({ ...f, paidBy: e.target.value }))} placeholder="e.g. Owner - Cash" style={inputStyle} />
              </div>
              <div>
                <label style={labelStyle}>Notes</label>
                <textarea rows={2} value={form.notes} onChange={e => setForm(f => ({ ...f, notes: e.target.value }))} style={{ ...inputStyle, resize: 'vertical' }} />
              </div>
              <div style={{ display: 'flex', gap: '12px', justifyContent: 'flex-end', paddingTop: '8px', borderTop: '1px solid var(--rs-neutral-300)' }}>
                <button type="button" onClick={() => setShowForm(false)} style={{ padding: '8px 16px', fontSize: '13px', border: '1px solid var(--rs-neutral-300)', borderRadius: 'var(--rs-radius)', background: 'var(--rs-white)', cursor: 'pointer' }}>Cancel</button>
                <button type="submit" disabled={submitting} style={{ padding: '8px 16px', fontSize: '13px', border: 'none', borderRadius: 'var(--rs-radius)', color: 'var(--rs-white)', background: 'var(--rs-primary)', cursor: 'pointer', opacity: submitting ? 0.6 : 1 }}>
                  {submitting ? 'Saving...' : 'Record Expense'}
                </button>
              </div>
            </form>
          </div>
        </div>
      )}
    </div>
  );
}
