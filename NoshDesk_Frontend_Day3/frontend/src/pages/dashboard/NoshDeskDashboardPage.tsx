// NoshDesk Day 3 — Dashboard, the first screen in the NoshDesk training workflow (spec §13).
// Replaces the boutique DashboardPage at the /dashboard route (that component is left
// untouched in the codebase, just no longer linked from the main nav — spec §1: "reusable
// code may stay in the repository").

import { useState, useEffect, useCallback } from 'react';
import { useNavigate } from 'react-router-dom';
import { noshDeskDashboardService } from '../../services/dashboard/noshDeskDashboardService';
import { useAuth } from '../../auth/useAuth';
import type { NoshDeskDashboard } from '../../types/noshdeskDay3';

const ALERT_ROUTES: Record<string, string> = {
  OutOfStock: '/inventory/central-products',
  LowProductStock: '/inventory/central-products',
  LowRawMaterials: '/operations/raw-materials',
  OverdueCredit: '/operations/finance/credit',
  OpenSessions: '/operations/finance/terminal-sessions',
};
const ALERT_ICONS: Record<string, string> = {
  OutOfStock: '⛔', LowProductStock: '⚠️', LowRawMaterials: '🌰', OverdueCredit: '🤝', OpenSessions: '🗓️',
};

function KpiCard({ label, value, sub }: { label: string; value: string; sub?: string }) {
  return (
    <div style={{ background: 'var(--rs-white)', border: '1px solid var(--rs-neutral-300)', borderRadius: 'var(--rs-radius)', padding: '18px 20px' }}>
      <div style={{ fontSize: '12px', color: 'var(--rs-neutral-600)', textTransform: 'uppercase', letterSpacing: '0.03em', marginBottom: '6px' }}>{label}</div>
      <div style={{ fontSize: '24px', fontWeight: 700, color: 'var(--rs-neutral-900)' }}>{value}</div>
      {sub && <div style={{ fontSize: '12px', color: 'var(--rs-neutral-600)', marginTop: '2px' }}>{sub}</div>}
    </div>
  );
}

export default function NoshDeskDashboardPage() {
  const navigate = useNavigate();
  const { user } = useAuth();
  const [dashboard, setDashboard] = useState<NoshDeskDashboard | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  const load = useCallback(async () => {
    setLoading(true);
    setError('');
    try {
      const res = await noshDeskDashboardService.get();
      setDashboard(res.data);
    } catch {
      setError('Failed to load dashboard. Please try again.');
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => { load(); }, [load]);

  if (loading) {
    return <div style={{ padding: '64px', textAlign: 'center', color: 'var(--rs-neutral-600)' }}>Loading dashboard...</div>;
  }

  return (
    <div style={{ padding: '24px', maxWidth: '1100px', margin: '0 auto' }}>
      <div style={{ marginBottom: '20px' }}>
        <h1 style={{ fontSize: '22px', fontWeight: 700, color: 'var(--rs-neutral-900)', margin: 0 }}>
          Dashboard
        </h1>
        <p style={{ fontSize: '13px', color: 'var(--rs-neutral-600)', margin: '4px 0 0 0' }}>
          Welcome back, {user?.fullName ?? user?.email} · {user?.role}
        </p>
      </div>

      {error && (
        <div style={{ background: 'var(--rs-danger-bg)', border: '1px solid var(--rs-danger)', color: 'var(--rs-danger)', padding: '12px 16px', borderRadius: 'var(--rs-radius)', marginBottom: '16px', fontSize: '13px' }}>
          {error}
        </div>
      )}

      {dashboard && (
        <>
          {dashboard.alerts.length > 0 && (
            <div style={{ display: 'flex', gap: '10px', flexWrap: 'wrap', marginBottom: '20px' }}>
              {dashboard.alerts.map(a => (
                <button
                  key={a.type}
                  onClick={() => ALERT_ROUTES[a.type] && navigate(ALERT_ROUTES[a.type])}
                  style={{
                    display: 'flex', alignItems: 'center', gap: '6px', padding: '8px 14px', borderRadius: '20px',
                    background: 'var(--rs-danger-bg)', color: 'var(--rs-danger)', border: 'none', fontSize: '13px', fontWeight: 600, cursor: 'pointer',
                  }}
                >
                  <span>{ALERT_ICONS[a.type] ?? '•'}</span> {a.message}
                </button>
              ))}
            </div>
          )}

          <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(180px, 1fr))', gap: '14px', marginBottom: '14px' }}>
            <KpiCard label="Today Revenue" value={`₹${dashboard.todayRevenue.toFixed(2)}`} sub={`${dashboard.transactionsToday} transaction(s)`} />
            <KpiCard label="Yesterday Revenue" value={`₹${dashboard.yesterdayRevenue.toFixed(2)}`} />
            <KpiCard label="This Week Revenue" value={`₹${dashboard.thisWeekRevenue.toFixed(2)}`} />
            {dashboard.grossProfitEstimateToday != null && (
              <KpiCard label="Gross Profit (Today, Est.)" value={`₹${dashboard.grossProfitEstimateToday.toFixed(2)}`} />
            )}
          </div>

          <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(150px, 1fr))', gap: '14px' }}>
            <KpiCard label="Cash Today" value={`₹${dashboard.cashToday.toFixed(2)}`} />
            <KpiCard label="E-Wallet Today" value={`₹${dashboard.eWalletToday.toFixed(2)}`} />
            <KpiCard label="Bank Today" value={`₹${dashboard.bankToday.toFixed(2)}`} />
          </div>

          {dashboard.grossProfitEstimateToday == null && (
            <p style={{ fontSize: '12px', color: 'var(--rs-neutral-600)', marginTop: '16px', fontStyle: 'italic' }}>
              Profit figures are visible to Board and Owner only.
            </p>
          )}
        </>
      )}
    </div>
  );
}
