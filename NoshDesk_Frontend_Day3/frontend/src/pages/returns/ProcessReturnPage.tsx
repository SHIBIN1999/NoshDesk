// src/pages/returns/ProcessReturnPage.tsx
// Phase 5 — Step-by-step return flow: load invoice → select items → confirm.
// Phase 7 fix: navigate() called before onClose() to preserve location.state.
// Phase 10 UI/UX: rewritten from non-functional Tailwind classes to real inline
// styles using design tokens. Removed leftover debug console.log statements.
// All logic, routes, and data behaviour unchanged.

import { useState, useEffect, useRef } from 'react';
import { useNavigate, useLocation } from 'react-router-dom';
import InvoiceSearchWidget from '../../components/returns/InvoiceSearchWidget';
import ReturnItemSelector  from '../../components/returns/ReturnItemSelector';
import ReturnSummaryPanel  from '../../components/returns/ReturnSummaryPanel';
import { returnsService }  from '../../services/returns/returnsService';
import type { ReturnableItemsResponse, ReturnItemInput } from '../../types/returns';

export default function ProcessReturnPage() {
  const navigate  = useNavigate();
  const location  = useLocation();
  const loadedRef = useRef(false);

  const preloaded = (location.state as { saleData?: ReturnableItemsResponse } | null)?.saleData;
  const preloadedSaleId = (location.state as { saleId?: string } | null)?.saleId ?? null;

  const [saleData, setSaleData]         = useState<ReturnableItemsResponse | null>(preloaded ?? null);
  const [selected, setSelected]         = useState<ReturnItemInput[]>([]);
  const [returnReason, setReturnReason] = useState('');
  const [notes, setNotes]               = useState('');
  const [submitting, setSubmitting]     = useState(false);
  const [error, setError]               = useState<string | null>(null);

  useEffect(() => {
    if (preloadedSaleId && !saleData && !loadedRef.current) {
      loadedRef.current = true;
      window.history.replaceState({}, document.title);

      returnsService
        .getReturnableItems(preloadedSaleId)
        .then(data => setSaleData(data))
        .catch(() => setError('Could not load sale items. Please try again.'));
    }
  }, [preloadedSaleId]);

  const handleSaleLoaded = (data: ReturnableItemsResponse) => {
    setSaleData(data);
    setSelected([]);
    setReturnReason('');
    setNotes('');
    setError(null);
  };

  const handleSubmit = async () => {
    if (!saleData || selected.length === 0 || !returnReason.trim()) return;
    setSubmitting(true);
    setError(null);
    try {
      const result = await returnsService.processReturn({
        originalSaleId: saleData.saleId,
        items: selected,
        returnReason: returnReason.trim(),
        notes: notes.trim() || undefined,
      });
      navigate(`/returns/${result.saleReturnId}`, { state: { justCreated: true } });
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Return processing failed. Please try again.';
      setError(msg);
      setSubmitting(false);
    }
  };

  return (
    <div style={{ maxWidth: '1100px', margin: '0 auto', padding: '32px 16px', display: 'flex', flexDirection: 'column', gap: '24px' }}>
      {/* Header */}
      <div style={{ display: 'flex', alignItems: 'center', gap: '12px' }}>
        <button onClick={() => navigate('/returns')} style={{ background: 'none', border: 'none', color: 'var(--rs-neutral-600)', cursor: 'pointer', fontSize: '14px', padding: 0 }}>
          ← Back
        </button>
        <h1 style={{ fontSize: '20px', fontWeight: 700, color: 'var(--rs-neutral-900)', margin: 0 }}>Process Return</h1>
      </div>

      {error && (
        <div style={{ background: 'var(--rs-danger-bg)', border: '1px solid var(--rs-danger)', borderRadius: 'var(--rs-radius)', padding: '12px 16px', fontSize: '13px', color: 'var(--rs-danger)' }}>
          {error}
        </div>
      )}

      {!saleData && !preloadedSaleId && (
        <InvoiceSearchWidget onSaleLoaded={handleSaleLoaded} />
      )}

      {!saleData && preloadedSaleId && !error && (
        <div style={{ background: 'var(--rs-white)', borderRadius: 'var(--rs-radius)', border: '1px solid var(--rs-neutral-300)', padding: '32px', textAlign: 'center', fontSize: '13px', color: 'var(--rs-neutral-600)' }}>
          Loading invoice items…
        </div>
      )}

      {saleData && (
        <>
          {/* Invoice context bar */}
          <div style={{
            background: 'var(--rs-primary-tint)', border: '1px solid var(--rs-primary)', borderRadius: 'var(--rs-radius)',
            padding: '12px 16px', display: 'flex', alignItems: 'center', justifyContent: 'space-between', fontSize: '13px',
          }}>
            <span style={{ color: 'var(--rs-primary)', fontWeight: 500 }}>
              Invoice {saleData.invoiceNumber || saleData.saleId.slice(0, 8) + '…'}
              {saleData.customerName && (
                <span style={{ color: 'var(--rs-primary)', opacity: 0.8, marginLeft: '8px' }}>— {saleData.customerName}</span>
              )}
            </span>
            <button
              onClick={() => { setSaleData(null); loadedRef.current = false; }}
              style={{ fontSize: '12px', color: 'var(--rs-primary)', background: 'none', border: 'none', textDecoration: 'underline', cursor: 'pointer' }}
            >
              Change invoice
            </button>
          </div>

          <div style={{ display: 'grid', gridTemplateColumns: '2fr 1fr', gap: '24px' }}>
            {/* Left: item selector */}
            <div>
              <ReturnItemSelector
                items={saleData.items}
                selected={selected}
                onChange={setSelected}
              />
            </div>

            {/* Right: summary + submit */}
            <div>
              <ReturnSummaryPanel
                invoiceNumber={saleData.invoiceNumber}
                saleDate={saleData.saleDate}
                customerName={saleData.customerName}
                originalTotal={saleData.originalTotal}
                items={saleData.items}
                selected={selected}
                returnReason={returnReason}
                onReasonChange={setReturnReason}
                notes={notes}
                onNotesChange={setNotes}
                onSubmit={handleSubmit}
                submitting={submitting}
              />
            </div>
          </div>
        </>
      )}
    </div>
  );
}
