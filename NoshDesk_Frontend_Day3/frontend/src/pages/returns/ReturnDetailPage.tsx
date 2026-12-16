// src/pages/returns/ReturnDetailPage.tsx
// Phase 5 — Full audit view. Also inline refund recording for Pending returns.
// Phase 10 UI/UX: rewritten from non-functional Tailwind classes to real inline
// styles using design tokens. All logic, refund flow, and data unchanged.

import { useState, useEffect } from 'react';
import { useParams, useNavigate, useLocation } from 'react-router-dom';
import RefundModeCapture from '../../components/returns/RefundModeCapture';
import { returnsService } from '../../services/returns/returnsService';
import type { ReturnDetail, RefundMode } from '../../types/returns';

const STATUS_BADGE: Record<string, { bg: string; color: string }> = {
  Pending:  { bg: 'var(--rs-warning-bg)', color: 'var(--rs-warning)' },
  Approved: { bg: 'var(--rs-info-bg)',    color: 'var(--rs-info)' },
  Refunded: { bg: 'var(--rs-success-bg)', color: 'var(--rs-success)' },
};

function formatMoney(n: number) {
  return `₹${n.toLocaleString('en-IN', { minimumFractionDigits: 2 })}`;
}

export default function ReturnDetailPage() {
  const { id }   = useParams<{ id: string }>();
  const navigate = useNavigate();
  const location = useLocation();
  const justCreated = (location.state as { justCreated?: boolean } | null)?.justCreated;

  const [detail, setDetail]             = useState<ReturnDetail | null>(null);
  const [loading, setLoading]           = useState(true);
  const [error, setError]               = useState<string | null>(null);

  const [refundMode, setRefundMode]     = useState<RefundMode | ''>('');
  const [refundAmount, setRefundAmount] = useState(0);
  const [refundRef, setRefundRef]       = useState('');
  const [refunding, setRefunding]       = useState(false);
  const [refundError, setRefundError]   = useState<string | null>(null);

  useEffect(() => {
    if (!id) return;
    returnsService.getReturnById(id)
      .then(d => { setDetail(d); setRefundAmount(d.totalRefundableAmount); })
      .catch(() => setError('Return not found.'))
      .finally(() => setLoading(false));
  }, [id]);

  const handleRecordRefund = async () => {
    if (!id || !detail || refundMode === '') return;
    setRefunding(true);
    setRefundError(null);
    try {
      await returnsService.recordRefund(id, {
        refundMode: refundMode as RefundMode,
        refundAmount,
        referenceNumber: refundMode === 'UPI' ? refundRef : undefined,
      });
      const updated = await returnsService.getReturnById(id);
      setDetail(updated);
    } catch (err: unknown) {
      setRefundError(err instanceof Error ? err.message : 'Refund recording failed.');
    } finally {
      setRefunding(false);
    }
  };

  if (loading) return <div style={{ padding: '32px', textAlign: 'center', fontSize: '13px', color: 'var(--rs-neutral-600)' }}>Loading return…</div>;
  if (error || !detail) return <div style={{ padding: '32px', textAlign: 'center', fontSize: '13px', color: 'var(--rs-danger)' }}>{error ?? 'Not found.'}</div>;

  const statusBadge = STATUS_BADGE[detail.status] ?? { bg: 'var(--rs-neutral-100)', color: 'var(--rs-neutral-600)' };

  const cardStyle: React.CSSProperties = { background: 'var(--rs-white)', borderRadius: 'var(--rs-radius)', border: '1px solid var(--rs-neutral-300)' };
  const badgePill: React.CSSProperties = { fontSize: '12px', fontWeight: 600, padding: '2px 10px', borderRadius: '12px' };

  return (
    <div style={{ maxWidth: '840px', margin: '0 auto', padding: '32px 16px', display: 'flex', flexDirection: 'column', gap: '24px' }}>
      {/* Header */}
      <div style={{ display: 'flex', alignItems: 'center', gap: '12px', flexWrap: 'wrap' }}>
        <button onClick={() => navigate(-1)} style={{ background: 'none', border: 'none', color: 'var(--rs-neutral-600)', cursor: 'pointer', fontSize: '14px', padding: 0 }}>← Back</button>
        <h1 style={{ fontSize: '20px', fontWeight: 700, color: 'var(--rs-neutral-900)', margin: 0 }}>Return Detail</h1>
        <span style={{ ...badgePill, background: statusBadge.bg, color: statusBadge.color }}>{detail.status}</span>
        {detail.isExchange && (
          <span style={{ ...badgePill, background: 'var(--rs-info-bg)', color: 'var(--rs-info)' }}>Exchange</span>
        )}
      </div>

      {justCreated && (
        <div style={{ background: 'var(--rs-success-bg)', border: '1px solid var(--rs-success)', borderRadius: 'var(--rs-radius)', padding: '12px 16px', fontSize: '13px', color: 'var(--rs-success)' }}>
          Return processed successfully. Record a refund below to complete the flow.
        </div>
      )}

      {/* Meta */}
      <div style={{ ...cardStyle, padding: '24px', display: 'grid', gridTemplateColumns: 'repeat(3, 1fr)', gap: '16px', fontSize: '13px' }}>
        <div>
          <p style={{ fontSize: '11px', color: 'var(--rs-neutral-600)', margin: '0 0 2px 0' }}>Invoice</p>
          <p style={{ fontWeight: 500, color: 'var(--rs-neutral-900)', margin: 0 }}>{detail.invoiceNumber || '—'}</p>
        </div>
        <div>
          <p style={{ fontSize: '11px', color: 'var(--rs-neutral-600)', margin: '0 0 2px 0' }}>Return date</p>
          <p style={{ fontWeight: 500, color: 'var(--rs-neutral-900)', margin: 0 }}>{new Date(detail.returnDate).toLocaleDateString('en-IN')}</p>
        </div>
        <div>
          <p style={{ fontSize: '11px', color: 'var(--rs-neutral-600)', margin: '0 0 2px 0' }}>Refundable amount</p>
          <p style={{ fontWeight: 600, color: 'var(--rs-primary)', margin: 0 }}>{formatMoney(detail.totalRefundableAmount)}</p>
        </div>
        <div style={{ gridColumn: 'span 3' }}>
          <p style={{ fontSize: '11px', color: 'var(--rs-neutral-600)', margin: '0 0 2px 0' }}>Sale ID</p>
          <p style={{ fontFamily: 'monospace', fontSize: '12px', color: 'var(--rs-neutral-600)', margin: 0, wordBreak: 'break-all' }}>{detail.originalSaleId}</p>
        </div>
        <div style={{ gridColumn: 'span 3' }}>
          <p style={{ fontSize: '11px', color: 'var(--rs-neutral-600)', margin: '0 0 2px 0' }}>Return reason</p>
          <p style={{ color: 'var(--rs-neutral-900)', margin: 0 }}>{detail.returnReason}</p>
        </div>
        {detail.notes && (
          <div style={{ gridColumn: 'span 3' }}>
            <p style={{ fontSize: '11px', color: 'var(--rs-neutral-600)', margin: '0 0 2px 0' }}>Notes</p>
            <p style={{ color: 'var(--rs-neutral-900)', margin: 0 }}>{detail.notes}</p>
          </div>
        )}
      </div>

      {/* Returned items */}
      <div style={{ ...cardStyle, overflow: 'hidden' }}>
        <div style={{ padding: '16px 24px', borderBottom: '1px solid var(--rs-neutral-300)' }}>
          <h2 style={{ fontSize: '15px', fontWeight: 600, color: 'var(--rs-neutral-900)', margin: 0 }}>Returned Items</h2>
        </div>
        <table style={{ width: '100%', borderCollapse: 'collapse', fontSize: '14px' }}>
          <thead>
            <tr style={{ background: 'var(--rs-neutral-100)', borderBottom: '1px solid var(--rs-neutral-300)' }}>
              {['Product', 'Qty', 'Unit price', 'Line total'].map((h, i) => (
                <th key={h} style={{ textAlign: i === 0 ? 'left' : 'right', padding: '12px 16px', fontWeight: 600, color: 'var(--rs-neutral-600)', fontSize: '12px', textTransform: 'uppercase' }}>{h}</th>
              ))}
            </tr>
          </thead>
          <tbody>
            {detail.items.map((item, index) => (
              <tr key={item.saleReturnItemId} style={{ borderBottom: index < detail.items.length - 1 ? '1px solid var(--rs-neutral-300)' : 'none' }}>
                <td style={{ padding: '12px 16px' }}>
                  <p style={{ fontWeight: 500, color: 'var(--rs-neutral-900)', margin: 0 }}>{item.productName}</p>
                  <p style={{ fontSize: '12px', color: 'var(--rs-neutral-600)', margin: '2px 0 0 0' }}>
                    {item.sku}
                    {item.size  && ` / ${item.size}`}
                    {item.color && ` / ${item.color}`}
                  </p>
                </td>
                <td style={{ padding: '12px 16px', textAlign: 'right', color: 'var(--rs-neutral-900)' }}>{item.returnQuantity}</td>
                <td style={{ padding: '12px 16px', textAlign: 'right', color: 'var(--rs-neutral-900)' }}>{formatMoney(item.unitPrice)}</td>
                <td style={{ padding: '12px 16px', textAlign: 'right', fontWeight: 600, color: 'var(--rs-neutral-900)' }}>{formatMoney(item.lineTotal)}</td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>

      {/* Exchange details */}
      {detail.exchange && (
        <div style={{ background: 'var(--rs-info-bg)', border: '1px solid var(--rs-info)', borderRadius: 'var(--rs-radius)', padding: '20px', fontSize: '13px' }}>
          <h2 style={{ fontWeight: 600, color: 'var(--rs-info)', margin: '0 0 12px 0', fontSize: '14px' }}>Exchange — Replacement Issued</h2>
          <div style={{ display: 'grid', gridTemplateColumns: 'repeat(2, 1fr)', gap: '12px' }}>
            <div>
              <p style={{ fontSize: '11px', color: 'var(--rs-info)', opacity: 0.8, margin: '0 0 2px 0' }}>Replacement product</p>
              <p style={{ fontWeight: 500, color: 'var(--rs-info)', margin: 0 }}>{detail.exchange.replacementProductName}</p>
              <p style={{ fontSize: '11px', color: 'var(--rs-info)', opacity: 0.8, margin: '2px 0 0 0' }}>{detail.exchange.replacementSku}</p>
            </div>
            <div>
              <p style={{ fontSize: '11px', color: 'var(--rs-info)', opacity: 0.8, margin: '0 0 2px 0' }}>Quantity issued</p>
              <p style={{ fontWeight: 500, color: 'var(--rs-info)', margin: 0 }}>{detail.exchange.replacementQuantity}</p>
            </div>
            <div>
              <p style={{ fontSize: '11px', color: 'var(--rs-info)', opacity: 0.8, margin: '0 0 2px 0' }}>Replacement value</p>
              <p style={{ fontWeight: 500, color: 'var(--rs-info)', margin: 0 }}>
                {formatMoney(detail.exchange.replacementQuantity * detail.exchange.replacementUnitPrice)}
              </p>
            </div>
            <div>
              <p style={{ fontSize: '11px', color: 'var(--rs-info)', opacity: 0.8, margin: '0 0 2px 0' }}>Difference</p>
              <p style={{
                fontWeight: 600, margin: 0,
                color: detail.exchange.differenceAmount > 0 ? 'var(--rs-warning)' : detail.exchange.differenceAmount < 0 ? 'var(--rs-success)' : 'var(--rs-info)',
              }}>
                {detail.exchange.differenceAmount === 0 ? 'Even' : formatMoney(Math.abs(detail.exchange.differenceAmount))}
                {detail.exchange.differenceAmount > 0 && ' (customer owes)'}
                {detail.exchange.differenceAmount < 0 && ' (store owes)'}
              </p>
            </div>
          </div>
        </div>
      )}

      {/* Refund details */}
      {detail.refund && (
        <div style={{ background: 'var(--rs-success-bg)', border: '1px solid var(--rs-success)', borderRadius: 'var(--rs-radius)', padding: '20px', fontSize: '13px' }}>
          <h2 style={{ fontWeight: 600, color: 'var(--rs-success)', margin: '0 0 12px 0', fontSize: '14px' }}>Refund Recorded</h2>
          <div style={{ display: 'grid', gridTemplateColumns: 'repeat(2, 1fr)', gap: '12px' }}>
            <div>
              <p style={{ fontSize: '11px', color: 'var(--rs-success)', opacity: 0.8, margin: '0 0 2px 0' }}>Mode</p>
              <p style={{ fontWeight: 500, color: 'var(--rs-success)', margin: 0 }}>{detail.refund.refundMode}</p>
            </div>
            <div>
              <p style={{ fontSize: '11px', color: 'var(--rs-success)', opacity: 0.8, margin: '0 0 2px 0' }}>Amount</p>
              <p style={{ fontWeight: 600, color: 'var(--rs-success)', margin: 0 }}>{formatMoney(detail.refund.refundAmount)}</p>
            </div>
            {detail.refund.referenceNumber && (
              <div>
                <p style={{ fontSize: '11px', color: 'var(--rs-success)', opacity: 0.8, margin: '0 0 2px 0' }}>Reference</p>
                <p style={{ fontWeight: 500, color: 'var(--rs-success)', margin: 0 }}>{detail.refund.referenceNumber}</p>
              </div>
            )}
            <div>
              <p style={{ fontSize: '11px', color: 'var(--rs-success)', opacity: 0.8, margin: '0 0 2px 0' }}>Refunded at</p>
              <p style={{ color: 'var(--rs-success)', margin: 0 }}>{new Date(detail.refund.refundedAt).toLocaleString('en-IN')}</p>
            </div>
          </div>
        </div>
      )}

      {/* Inline refund recording for Pending/Approved returns */}
      {(detail.status === 'Pending' || detail.status === 'Approved') && !detail.refund && (
        <div>
          {refundError && (
            <div style={{ marginBottom: '12px', background: 'var(--rs-danger-bg)', border: '1px solid var(--rs-danger)', borderRadius: 'var(--rs-radius)', padding: '10px 16px', fontSize: '13px', color: 'var(--rs-danger)' }}>
              {refundError}
            </div>
          )}
          <RefundModeCapture
            refundMode={refundMode}
            onRefundModeChange={setRefundMode}
            refundAmount={refundAmount}
            maxRefundAmount={detail.totalRefundableAmount}
            onRefundAmountChange={setRefundAmount}
            referenceNumber={refundRef}
            onReferenceNumberChange={setRefundRef}
            onSubmit={handleRecordRefund}
            submitting={refunding}
          />
        </div>
      )}

      {/* Return ledger */}
      <div style={{ ...cardStyle, overflow: 'hidden' }}>
        <div style={{ padding: '16px 24px', borderBottom: '1px solid var(--rs-neutral-300)' }}>
          <h2 style={{ fontSize: '15px', fontWeight: 600, color: 'var(--rs-neutral-900)', margin: 0 }}>Inventory Ledger Entries</h2>
          <p style={{ fontSize: '12px', color: 'var(--rs-neutral-600)', margin: '2px 0 0 0' }}>Stock movements written by this return/exchange.</p>
        </div>
        {detail.ledgerEntries.length === 0 ? (
          <p style={{ padding: '24px', fontSize: '13px', color: 'var(--rs-neutral-600)' }}>No ledger entries found.</p>
        ) : (
          <table style={{ width: '100%', borderCollapse: 'collapse', fontSize: '14px' }}>
            <thead>
              <tr style={{ background: 'var(--rs-neutral-100)', borderBottom: '1px solid var(--rs-neutral-300)' }}>
                {['SKU', 'Type', 'Qty', 'Refund line', 'Timestamp'].map((h, i) => (
                  <th key={h} style={{ textAlign: i === 0 || i === 1 ? 'left' : 'right', padding: '12px 16px', fontWeight: 600, color: 'var(--rs-neutral-600)', fontSize: '12px', textTransform: 'uppercase' }}>{h}</th>
                ))}
              </tr>
            </thead>
            <tbody>
              {detail.ledgerEntries.map((e, index) => (
                <tr key={e.returnLedgerId} style={{ borderBottom: index < detail.ledgerEntries.length - 1 ? '1px solid var(--rs-neutral-300)' : 'none' }}>
                  <td style={{ padding: '12px 16px', fontFamily: 'monospace', fontSize: '12px', color: 'var(--rs-neutral-900)' }}>{e.sku}</td>
                  <td style={{ padding: '12px 16px' }}>
                    <span style={{
                      fontSize: '11px', fontWeight: 500, padding: '2px 10px', borderRadius: '12px',
                      background: e.movementType === 'SaleReturn' ? 'var(--rs-primary-tint)' : 'var(--rs-info-bg)',
                      color: e.movementType === 'SaleReturn' ? 'var(--rs-primary)' : 'var(--rs-info)',
                    }}>
                      {e.movementType}
                    </span>
                  </td>
                  <td style={{ padding: '12px 16px', textAlign: 'right', color: 'var(--rs-neutral-900)' }}>{e.quantity}</td>
                  <td style={{ padding: '12px 16px', textAlign: 'right', color: 'var(--rs-neutral-900)' }}>{formatMoney(Math.abs(e.lineRefundAmount))}</td>
                  <td style={{ padding: '12px 16px', textAlign: 'right', color: 'var(--rs-neutral-600)', fontSize: '12px' }}>
                    {new Date(e.occurredAt).toLocaleString('en-IN')}
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        )}
      </div>
    </div>
  );
}
