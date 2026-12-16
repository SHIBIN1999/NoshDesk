// NoshDesk Day 3 — "Reports -> Daily Report" (spec §14).

import { useState, useEffect, useCallback } from 'react';
import { dailyReportService } from '../../services/reports/dailyReportService';
import type { DailyReport } from '../../types/noshdeskDay3';

function todayIso() {
  return new Date().toISOString().slice(0, 10);
}

function Stat({ label, value }: { label: string; value: string }) {
  return (
    <div style={{ background: 'var(--rs-white)', border: '1px solid var(--rs-neutral-300)', borderRadius: 'var(--rs-radius)', padding: '14px 16px' }}>
      <div style={{ fontSize: '11px', color: 'var(--rs-neutral-600)', textTransform: 'uppercase', letterSpacing: '0.03em', marginBottom: '4px' }}>{label}</div>
      <div style={{ fontSize: '18px', fontWeight: 700, color: 'var(--rs-neutral-900)' }}>{value}</div>
    </div>
  );
}

export default function DailyReportPage() {
  const [date, setDate] = useState(todayIso());
  const [report, setReport] = useState<DailyReport | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  const load = useCallback(async () => {
    setLoading(true);
    setError('');
    try {
      const res = await dailyReportService.get(date);
      setReport(res.data);
    } catch {
      setError('Failed to load report. Please try again.');
    } finally {
      setLoading(false);
    }
  }, [date]);

  useEffect(() => { load(); }, [load]);

  return (
    <div style={{ padding: '24px', maxWidth: '1100px', margin: '0 auto' }}>
      <div style={{ display: 'flex', alignItems: 'center', justifyContent: 'space-between', marginBottom: '20px', flexWrap: 'wrap', gap: '12px' }}>
        <div>
          <h1 style={{ fontSize: '20px', fontWeight: '600', color: 'var(--rs-neutral-900)', margin: 0 }}>Daily Report</h1>
          <p style={{ fontSize: '13px', color: 'var(--rs-neutral-600)', margin: '4px 0 0 0' }}>Revenue, transactions, and sales log for a selling day.</p>
        </div>
        <input type="date" value={date} onChange={e => setDate(e.target.value)}
          style={{ padding: '8px 12px', border: '1px solid var(--rs-neutral-300)', borderRadius: 'var(--rs-radius)', fontSize: '13px' }} />
      </div>

      {error && (
        <div style={{ background: 'var(--rs-danger-bg)', border: '1px solid var(--rs-danger)', color: 'var(--rs-danger)', padding: '12px 16px', borderRadius: 'var(--rs-radius)', marginBottom: '16px', fontSize: '13px' }}>
          {error}
        </div>
      )}

      {loading ? (
        <div style={{ textAlign: 'center', padding: '64px', color: 'var(--rs-neutral-600)' }}>Loading report...</div>
      ) : report ? (
        <>
          <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(140px, 1fr))', gap: '12px', marginBottom: '14px' }}>
            <Stat label="Revenue" value={`₹${report.revenue.toFixed(2)}`} />
            <Stat label="Transactions" value={String(report.transactions)} />
            <Stat label="Average Invoice" value={`₹${report.averageInvoice.toFixed(2)}`} />
            <Stat label="Discounts" value={`₹${report.discounts.toFixed(2)}`} />
            <Stat label="Credit Sales" value={`₹${report.creditTotal.toFixed(2)}`} />
            {report.grossProfitEstimate != null && <Stat label="Gross Profit (Est.)" value={`₹${report.grossProfitEstimate.toFixed(2)}`} />}
          </div>

          <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(140px, 1fr))', gap: '12px', marginBottom: '20px' }}>
            <Stat label="Cash" value={`₹${report.cashTotal.toFixed(2)}`} />
            <Stat label="E-Wallet" value={`₹${report.eWalletTotal.toFixed(2)}`} />
            <Stat label="Bank" value={`₹${report.bankTotal.toFixed(2)}`} />
          </div>

          {report.grossProfitEstimate == null && (
            <p style={{ fontSize: '12px', color: 'var(--rs-neutral-600)', marginBottom: '16px', fontStyle: 'italic' }}>
              Profit figures are visible to Board and Owner only.
            </p>
          )}

          <h2 style={{ fontSize: '15px', fontWeight: 600, color: 'var(--rs-neutral-900)', margin: '0 0 10px 0' }}>Sales Log</h2>
          {report.salesLog.length === 0 ? (
            <div style={{ textAlign: 'center', padding: '48px', color: 'var(--rs-neutral-600)' }}>No sales on this date.</div>
          ) : (
            <div style={{ background: 'var(--rs-white)', borderRadius: 'var(--rs-radius)', border: '1px solid var(--rs-neutral-300)', overflow: 'hidden' }}>
              <table style={{ width: '100%', borderCollapse: 'collapse', fontSize: '13px' }}>
                <thead>
                  <tr style={{ background: 'var(--rs-neutral-100)', borderBottom: '1px solid var(--rs-neutral-300)' }}>
                    <th style={{ textAlign: 'left', padding: '10px 14px', color: 'var(--rs-neutral-600)' }}>Time</th>
                    <th style={{ textAlign: 'left', padding: '10px 14px', color: 'var(--rs-neutral-600)' }}>Invoice</th>
                    <th style={{ textAlign: 'left', padding: '10px 14px', color: 'var(--rs-neutral-600)' }}>Terminal</th>
                    <th style={{ textAlign: 'left', padding: '10px 14px', color: 'var(--rs-neutral-600)' }}>Seller</th>
                    <th style={{ textAlign: 'left', padding: '10px 14px', color: 'var(--rs-neutral-600)' }}>Mode</th>
                    <th style={{ textAlign: 'left', padding: '10px 14px', color: 'var(--rs-neutral-600)' }}>Customer</th>
                    <th style={{ textAlign: 'right', padding: '10px 14px', color: 'var(--rs-neutral-600)' }}>Total</th>
                  </tr>
                </thead>
                <tbody>
                  {report.salesLog.map((s, i) => (
                    <tr key={s.saleId} style={{ borderBottom: i < report.salesLog.length - 1 ? '1px solid var(--rs-neutral-300)' : 'none' }}>
                      <td style={{ padding: '10px 14px', color: 'var(--rs-neutral-600)' }}>{new Date(s.time).toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' })}</td>
                      <td style={{ padding: '10px 14px', fontWeight: 500 }}>{s.invoiceNumber}</td>
                      <td style={{ padding: '10px 14px', color: 'var(--rs-neutral-600)' }}>{s.terminalName}</td>
                      <td style={{ padding: '10px 14px', color: 'var(--rs-neutral-600)' }}>{s.sellerName}</td>
                      <td style={{ padding: '10px 14px' }}>
                        <span style={{ fontSize: '11px', fontWeight: 600, padding: '2px 8px', borderRadius: '10px', background: s.saleMode === 'Credit' ? 'var(--rs-warning-bg)' : 'var(--rs-success-bg)', color: s.saleMode === 'Credit' ? 'var(--rs-warning)' : 'var(--rs-success)' }}>
                          {s.saleMode === 'Credit' ? 'Credit' : 'Paid'}
                        </span>
                      </td>
                      <td style={{ padding: '10px 14px', color: 'var(--rs-neutral-600)' }}>{s.customerReference ?? '—'}</td>
                      <td style={{ padding: '10px 14px', textAlign: 'right', fontWeight: 600 }}>₹{s.grandTotal.toFixed(2)}</td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          )}
        </>
      ) : null}
    </div>
  );
}
