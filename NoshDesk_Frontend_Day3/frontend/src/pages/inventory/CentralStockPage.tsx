// NoshDesk Day 2 — "Operations -> Inventory -> Products" operational stock view.
// Distinct from Business Setup -> Products (master data) — this shows live Central +
// Allocated quantities.

import { useState, useEffect, useCallback } from 'react';
import { centralStockService } from '../../services/inventory/centralStockService';
import type { CentralProductStock } from '../../types/noshdesk';

export default function CentralStockPage() {
  const [stock, setStock] = useState<CentralProductStock[]>([]);
  const [loading, setLoading] = useState(true);
  const [pageError, setPageError] = useState('');

  const load = useCallback(async () => {
    setLoading(true);
    setPageError('');
    try {
      const res = await centralStockService.getAll();
      setStock(res.data);
    } catch {
      setPageError('Failed to load finished-stock overview. Please try again.');
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => { load(); }, [load]);

  return (
    <div style={{ padding: '24px', maxWidth: '1000px', margin: '0 auto' }}>
      <div style={{ background: 'var(--rs-white)', borderRadius: 'var(--rs-radius)', padding: '20px 24px', marginBottom: '20px', border: '1px solid var(--rs-neutral-300)' }}>
        <h1 style={{ fontSize: '20px', fontWeight: '600', color: 'var(--rs-neutral-900)', margin: 0 }}>Finished Stock</h1>
        <p style={{ fontSize: '13px', color: 'var(--rs-neutral-600)', margin: '4px 0 0 0' }}>
          Central Warehouse stock and stock currently allocated to selling channels, by product.
        </p>
      </div>

      {pageError && (
        <div style={{ background: 'var(--rs-danger-bg)', border: '1px solid var(--rs-danger)', color: 'var(--rs-danger)', padding: '12px 16px', borderRadius: 'var(--rs-radius)', marginBottom: '16px', fontSize: '13px' }}>
          {pageError}
        </div>
      )}

      {loading ? (
        <div style={{ textAlign: 'center', padding: '64px', color: 'var(--rs-neutral-600)' }}>Loading finished stock...</div>
      ) : stock.length === 0 ? (
        <div style={{ textAlign: 'center', padding: '64px', color: 'var(--rs-neutral-600)' }}>
          No finished stock yet — produce a batch under Production first.
        </div>
      ) : (
        <div style={{ background: 'var(--rs-white)', borderRadius: 'var(--rs-radius)', border: '1px solid var(--rs-neutral-300)', overflow: 'hidden' }}>
          <table style={{ width: '100%', borderCollapse: 'collapse', fontSize: '14px' }}>
            <thead>
              <tr style={{ background: 'var(--rs-neutral-100)', borderBottom: '1px solid var(--rs-neutral-300)' }}>
                <th style={{ textAlign: 'left', padding: '12px 16px', color: 'var(--rs-neutral-600)', fontWeight: '500' }}>Product</th>
                <th style={{ textAlign: 'right', padding: '12px 16px', color: 'var(--rs-neutral-600)', fontWeight: '500' }}>Central</th>
                <th style={{ textAlign: 'right', padding: '12px 16px', color: 'var(--rs-neutral-600)', fontWeight: '500' }}>Allocated</th>
                <th style={{ textAlign: 'right', padding: '12px 16px', color: 'var(--rs-neutral-600)', fontWeight: '500' }}>Total</th>
                <th style={{ textAlign: 'right', padding: '12px 16px', color: 'var(--rs-neutral-600)', fontWeight: '500' }}>Batches</th>
                <th style={{ textAlign: 'left', padding: '12px 16px', color: 'var(--rs-neutral-600)', fontWeight: '500' }}>Nearest Expiry</th>
                <th style={{ textAlign: 'left', padding: '12px 16px', color: 'var(--rs-neutral-600)', fontWeight: '500' }}>Status</th>
              </tr>
            </thead>
            <tbody>
              {stock.map((s, i) => (
                <tr key={s.productId} style={{ borderBottom: i < stock.length - 1 ? '1px solid var(--rs-neutral-300)' : 'none' }}>
                  <td style={{ padding: '12px 16px', fontWeight: '500', color: 'var(--rs-neutral-900)' }}>{s.productName}</td>
                  <td style={{ padding: '12px 16px', textAlign: 'right', color: 'var(--rs-neutral-900)' }}>{s.centralStock} {s.sellingUnit}</td>
                  <td style={{ padding: '12px 16px', textAlign: 'right', color: 'var(--rs-neutral-600)' }}>{s.allocatedStock} {s.sellingUnit}</td>
                  <td style={{ padding: '12px 16px', textAlign: 'right', fontWeight: 600, color: 'var(--rs-neutral-900)' }}>{s.totalAvailable} {s.sellingUnit}</td>
                  <td style={{ padding: '12px 16px', textAlign: 'right', color: 'var(--rs-neutral-600)' }}>{s.batchCount}</td>
                  <td style={{ padding: '12px 16px', color: 'var(--rs-neutral-600)' }}>{s.nearestExpiry ? new Date(s.nearestExpiry).toLocaleDateString() : '—'}</td>
                  <td style={{ padding: '12px 16px' }}>
                    {s.isLowStock ? (
                      <span style={{ fontSize: '12px', fontWeight: 500, color: 'var(--rs-danger)', background: 'var(--rs-danger-bg)', borderRadius: '4px', padding: '2px 8px' }}>Low Stock</span>
                    ) : (
                      <span style={{ fontSize: '12px', fontWeight: 500, color: 'var(--rs-success)', background: 'var(--rs-success-bg)', borderRadius: '4px', padding: '2px 8px' }}>OK</span>
                    )}
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </div>
  );
}
