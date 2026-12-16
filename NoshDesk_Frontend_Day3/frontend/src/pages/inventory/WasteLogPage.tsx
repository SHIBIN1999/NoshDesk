// NoshDesk Day 3 — "Operations -> Inventory -> Waste Log" (spec §1 nav target).
// A filtered view of the same Inventory Ledger, showing only RawMaterialWaste and
// TerminalWaste movements — rather than a separate data source, since the ledger already
// captures every waste event with full traceability (spec §11: "Update ... ledger").

import { useEffect, useState, useCallback } from 'react';
import { inventoryService } from '../../services/inventory/inventoryService';
import type { LedgerEntry } from '../../types/inventory';

export default function WasteLogPage() {
  const [entries, setEntries] = useState<LedgerEntry[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  const load = useCallback(async () => {
    setLoading(true);
    setError('');
    try {
      const all = await inventoryService.getLedger();
      setEntries(all.filter(e => e.movementType === 'RawMaterialWaste' || e.movementType === 'TerminalWaste'));
    } catch {
      setError('Failed to load waste log.');
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => { load(); }, [load]);

  return (
    <div style={{ padding: '24px', maxWidth: '1000px', margin: '0 auto' }}>
      <div style={{ marginBottom: '20px' }}>
        <h1 style={{ fontSize: '20px', fontWeight: '600', color: 'var(--rs-neutral-900)', margin: 0 }}>Waste Log</h1>
        <p style={{ fontSize: '13px', color: 'var(--rs-neutral-600)', margin: '4px 0 0 0' }}>
          Every recorded raw-material and finished-stock waste event, most recent first.
        </p>
      </div>

      {error && (
        <div style={{ background: 'var(--rs-danger-bg)', border: '1px solid var(--rs-danger)', color: 'var(--rs-danger)', padding: '12px 16px', borderRadius: 'var(--rs-radius)', marginBottom: '16px', fontSize: '13px' }}>
          {error}
        </div>
      )}

      {loading ? (
        <div style={{ textAlign: 'center', padding: '64px', color: 'var(--rs-neutral-600)' }}>Loading...</div>
      ) : entries.length === 0 ? (
        <div style={{ textAlign: 'center', padding: '64px', color: 'var(--rs-neutral-600)' }}>No waste recorded yet.</div>
      ) : (
        <div style={{ background: 'var(--rs-white)', borderRadius: 'var(--rs-radius)', border: '1px solid var(--rs-neutral-300)', overflow: 'hidden' }}>
          <table style={{ width: '100%', borderCollapse: 'collapse', fontSize: '13px' }}>
            <thead>
              <tr style={{ background: 'var(--rs-neutral-100)', borderBottom: '1px solid var(--rs-neutral-300)' }}>
                <th style={{ textAlign: 'left', padding: '10px 14px', color: 'var(--rs-neutral-600)' }}>Date &amp; Time</th>
                <th style={{ textAlign: 'left', padding: '10px 14px', color: 'var(--rs-neutral-600)' }}>Item</th>
                <th style={{ textAlign: 'left', padding: '10px 14px', color: 'var(--rs-neutral-600)' }}>Type</th>
                <th style={{ textAlign: 'right', padding: '10px 14px', color: 'var(--rs-neutral-600)' }}>Quantity</th>
                <th style={{ textAlign: 'left', padding: '10px 14px', color: 'var(--rs-neutral-600)' }}>Reason</th>
              </tr>
            </thead>
            <tbody>
              {entries.map((e, i) => (
                <tr key={e.ledgerId} style={{ borderBottom: i < entries.length - 1 ? '1px solid var(--rs-neutral-300)' : 'none' }}>
                  <td style={{ padding: '10px 14px', color: 'var(--rs-neutral-600)' }}>
                    {new Date(e.occurredAt).toLocaleString('en-IN', { day: '2-digit', month: 'short', year: 'numeric', hour: '2-digit', minute: '2-digit' })}
                  </td>
                  <td style={{ padding: '10px 14px', fontWeight: 500, color: 'var(--rs-neutral-900)' }}>{e.productName}</td>
                  <td style={{ padding: '10px 14px' }}>
                    <span style={{ fontSize: '11px', fontWeight: 600, padding: '2px 8px', borderRadius: '10px', background: 'var(--rs-danger-bg)', color: 'var(--rs-danger)' }}>
                      {e.movementType === 'RawMaterialWaste' ? 'Raw Material' : 'Terminal'}
                    </span>
                  </td>
                  <td style={{ padding: '10px 14px', textAlign: 'right', color: 'var(--rs-danger)', fontWeight: 600 }}>{e.quantityChange}</td>
                  <td style={{ padding: '10px 14px', color: 'var(--rs-neutral-600)' }}>{e.reason ?? '—'}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </div>
  );
}
