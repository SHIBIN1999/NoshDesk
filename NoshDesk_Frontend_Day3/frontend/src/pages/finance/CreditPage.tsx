// NoshDesk Day 3 — "Operations -> Finance -> Credit" (spec §9).

import { useState, useEffect, useCallback } from 'react';
import { creditReceivableService } from '../../services/finance/creditReceivableService';
import type { CreditReceivable, CreditSummary } from '../../types/noshdeskDay3';
import { getErrorMessage } from '../../utils/getErrorMessage';

const inputStyle: React.CSSProperties = {
  width: '100%', border: '1px solid var(--rs-neutral-300)', borderRadius: 'var(--rs-radius)',
  padding: '8px 12px', fontSize: '13px', color: 'var(--rs-neutral-900)', background: 'var(--rs-white)', boxSizing: 'border-box',
};

function SummaryCard({ label, value, color }: { label: string; value: number; color?: string }) {
  return (
    <div style={{ background: 'var(--rs-white)', border: '1px solid var(--rs-neutral-300)', borderRadius: 'var(--rs-radius)', padding: '14px 16px' }}>
      <div style={{ fontSize: '11px', color: 'var(--rs-neutral-600)', textTransform: 'uppercase', letterSpacing: '0.03em', marginBottom: '4px' }}>{label}</div>
      <div style={{ fontSize: '20px', fontWeight: 700, color: color ?? 'var(--rs-neutral-900)' }}>₹{value.toFixed(2)}</div>
    </div>
  );
}

export default function CreditPage() {
  const [receivables, setReceivables] = useState<CreditReceivable[]>([]);
  const [summary, setSummary] = useState<CreditSummary | null>(null);
  const [outstandingOnly, setOutstandingOnly] = useState(true);
  const [loading, setLoading] = useState(true);
  const [pageError, setPageError] = useState('');
  const [collectingId, setCollectingId] = useState<string | null>(null);
  const [collectAmount, setCollectAmount] = useState(0);
  const [collectNotes, setCollectNotes] = useState('');
  const [submitting, setSubmitting] = useState(false);
  const [formError, setFormError] = useState('');

  const load = useCallback(async () => {
    setLoading(true);
    setPageError('');
    try {
      const [recRes, sumRes] = await Promise.all([
        creditReceivableService.getAll(outstandingOnly),
        creditReceivableService.getSummary(),
      ]);
      setReceivables(recRes.data);
      setSummary(sumRes.data);
    } catch {
      setPageError('Failed to load credit accounts. Please try again.');
    } finally {
      setLoading(false);
    }
  }, [outstandingOnly]);

  useEffect(() => { load(); }, [load]);

  const openCollect = (r: CreditReceivable) => {
    setCollectingId(r.id);
    setCollectAmount(r.balance);
    setCollectNotes('');
    setFormError('');
  };

  const handleCollect = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!collectingId) return;
    setSubmitting(true);
    setFormError('');
    try {
      await creditReceivableService.collect({ creditReceivableId: collectingId, amount: collectAmount, notes: collectNotes || undefined });
      setCollectingId(null);
      await load();
    } catch (err: unknown) {
      setFormError(getErrorMessage(err, 'Failed to record collection.'));
    } finally {
      setSubmitting(false);
    }
  };

  return (
    <div style={{ padding: '24px', maxWidth: '1100px', margin: '0 auto' }}>
      <div style={{ marginBottom: '20px' }}>
        <h1 style={{ fontSize: '20px', fontWeight: '600', color: 'var(--rs-neutral-900)', margin: 0 }}>Credit</h1>
        <p style={{ fontSize: '13px', color: 'var(--rs-neutral-600)', margin: '4px 0 0 0' }}>
          Outstanding balances from credit sales. Record partial or full collections as customers pay.
        </p>
      </div>

      {summary && (
        <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(150px, 1fr))', gap: '12px', marginBottom: '20px' }}>
          <SummaryCard label="Total Invoiced" value={summary.totalInvoiced} />
          <SummaryCard label="Collected" value={summary.totalCollected} color="var(--rs-success)" />
          <SummaryCard label="Outstanding" value={summary.totalOutstanding} color="var(--rs-warning)" />
          <SummaryCard label="Overdue" value={summary.overdue} color="var(--rs-danger)" />
          <SummaryCard label="Due This Week" value={summary.dueThisWeek} />
        </div>
      )}

      {pageError && (
        <div style={{ background: 'var(--rs-danger-bg)', border: '1px solid var(--rs-danger)', color: 'var(--rs-danger)', padding: '12px 16px', borderRadius: 'var(--rs-radius)', marginBottom: '16px', fontSize: '13px' }}>
          {pageError}
        </div>
      )}

      <div style={{ marginBottom: '12px' }}>
        <label style={{ fontSize: '13px', color: 'var(--rs-neutral-600)', display: 'flex', alignItems: 'center', gap: '6px', cursor: 'pointer' }}>
          <input type="checkbox" checked={outstandingOnly} onChange={e => setOutstandingOnly(e.target.checked)} />
          Show outstanding only
        </label>
      </div>

      {loading ? (
        <div style={{ textAlign: 'center', padding: '64px', color: 'var(--rs-neutral-600)' }}>Loading credit accounts...</div>
      ) : receivables.length === 0 ? (
        <div style={{ textAlign: 'center', padding: '64px', color: 'var(--rs-neutral-600)' }}>No credit accounts found.</div>
      ) : (
        <div style={{ background: 'var(--rs-white)', borderRadius: 'var(--rs-radius)', border: '1px solid var(--rs-neutral-300)', overflow: 'hidden' }}>
          <table style={{ width: '100%', borderCollapse: 'collapse', fontSize: '13px' }}>
            <thead>
              <tr style={{ background: 'var(--rs-neutral-100)', borderBottom: '1px solid var(--rs-neutral-300)' }}>
                <th style={{ textAlign: 'left', padding: '10px 14px', color: 'var(--rs-neutral-600)' }}>Invoice</th>
                <th style={{ textAlign: 'left', padding: '10px 14px', color: 'var(--rs-neutral-600)' }}>Customer</th>
                <th style={{ textAlign: 'left', padding: '10px 14px', color: 'var(--rs-neutral-600)' }}>Terminal</th>
                <th style={{ textAlign: 'right', padding: '10px 14px', color: 'var(--rs-neutral-600)' }}>Original</th>
                <th style={{ textAlign: 'right', padding: '10px 14px', color: 'var(--rs-neutral-600)' }}>Collected</th>
                <th style={{ textAlign: 'right', padding: '10px 14px', color: 'var(--rs-neutral-600)' }}>Balance</th>
                <th style={{ textAlign: 'left', padding: '10px 14px', color: 'var(--rs-neutral-600)' }}>Due Date</th>
                <th style={{ textAlign: 'left', padding: '10px 14px', color: 'var(--rs-neutral-600)' }}>Status</th>
                <th style={{ textAlign: 'right', padding: '10px 14px', color: 'var(--rs-neutral-600)' }}></th>
              </tr>
            </thead>
            <tbody>
              {receivables.map((r, i) => (
                <tr key={r.id} style={{ borderBottom: i < receivables.length - 1 ? '1px solid var(--rs-neutral-300)' : 'none' }}>
                  <td style={{ padding: '10px 14px', fontWeight: 500 }}>{r.invoiceNumber}</td>
                  <td style={{ padding: '10px 14px', color: 'var(--rs-neutral-600)' }}>{r.customerReference ?? '—'}</td>
                  <td style={{ padding: '10px 14px', color: 'var(--rs-neutral-600)' }}>{r.terminalName}</td>
                  <td style={{ padding: '10px 14px', textAlign: 'right' }}>₹{r.originalAmount.toFixed(2)}</td>
                  <td style={{ padding: '10px 14px', textAlign: 'right', color: 'var(--rs-success)' }}>₹{r.collectedAmount.toFixed(2)}</td>
                  <td style={{ padding: '10px 14px', textAlign: 'right', fontWeight: 600 }}>₹{r.balance.toFixed(2)}</td>
                  <td style={{ padding: '10px 14px', color: r.isOverdue ? 'var(--rs-danger)' : 'var(--rs-neutral-600)' }}>
                    {r.dueDate ? new Date(r.dueDate).toLocaleDateString() : '—'}{r.isOverdue ? ' ⚠' : ''}
                  </td>
                  <td style={{ padding: '10px 14px' }}>
                    <span style={{ fontSize: '11px', fontWeight: 600, padding: '2px 8px', borderRadius: '10px', background: r.status === 'Collected' ? 'var(--rs-success-bg)' : 'var(--rs-warning-bg)', color: r.status === 'Collected' ? 'var(--rs-success)' : 'var(--rs-warning)' }}>
                      {r.status}
                    </span>
                  </td>
                  <td style={{ padding: '10px 14px', textAlign: 'right' }}>
                    {r.balance > 0 && (
                      <button onClick={() => openCollect(r)} style={{ color: 'var(--rs-primary)', background: 'none', border: 'none', fontSize: '13px', fontWeight: 500, cursor: 'pointer' }}>
                        Collect
                      </button>
                    )}
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}

      {collectingId && (
        <div style={{ position: 'fixed', inset: 0, background: 'rgba(0,0,0,0.4)', display: 'flex', alignItems: 'center', justifyContent: 'center', zIndex: 50, padding: '16px' }}>
          <div style={{ background: 'var(--rs-white)', borderRadius: 'var(--rs-radius)', width: '100%', maxWidth: '380px', padding: '24px' }}>
            <h2 style={{ fontSize: '16px', fontWeight: 600, margin: '0 0 16px 0', color: 'var(--rs-neutral-900)' }}>Record Collection</h2>
            <form onSubmit={handleCollect} style={{ display: 'flex', flexDirection: 'column', gap: '14px' }}>
              {formError && <div style={{ background: 'var(--rs-danger-bg)', border: '1px solid var(--rs-danger)', color: 'var(--rs-danger)', padding: '10px 14px', borderRadius: 'var(--rs-radius)', fontSize: '13px' }}>{formError}</div>}
              <div>
                <label style={{ fontSize: '13px', fontWeight: 500, color: 'var(--rs-neutral-900)', display: 'block', marginBottom: '4px' }}>Amount (₹) *</label>
                <input required type="number" min={0.01} step={0.01} value={collectAmount} onChange={e => setCollectAmount(Number(e.target.value) || 0)} style={inputStyle} />
              </div>
              <div>
                <label style={{ fontSize: '13px', fontWeight: 500, color: 'var(--rs-neutral-900)', display: 'block', marginBottom: '4px' }}>Notes</label>
                <input value={collectNotes} onChange={e => setCollectNotes(e.target.value)} style={inputStyle} />
              </div>
              <div style={{ display: 'flex', gap: '12px', justifyContent: 'flex-end', paddingTop: '8px', borderTop: '1px solid var(--rs-neutral-300)' }}>
                <button type="button" onClick={() => setCollectingId(null)} style={{ padding: '8px 16px', fontSize: '13px', border: '1px solid var(--rs-neutral-300)', borderRadius: 'var(--rs-radius)', background: 'var(--rs-white)', cursor: 'pointer' }}>Cancel</button>
                <button type="submit" disabled={submitting} style={{ padding: '8px 16px', fontSize: '13px', border: 'none', borderRadius: 'var(--rs-radius)', color: 'var(--rs-white)', background: 'var(--rs-primary)', cursor: 'pointer', opacity: submitting ? 0.6 : 1 }}>
                  {submitting ? 'Saving...' : 'Record Collection'}
                </button>
              </div>
            </form>
          </div>
        </div>
      )}
    </div>
  );
}
