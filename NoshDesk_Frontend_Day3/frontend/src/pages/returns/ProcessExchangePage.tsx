// src/pages/returns/ProcessExchangePage.tsx
// Phase 5 — Exchange flow: return items + pick replacement + show difference amount.
// Phase 10 UI/UX: rewritten from non-functional Tailwind classes to real inline
// styles using design tokens. All logic, routes, and data behaviour unchanged.

import { useState } from 'react';
import { useNavigate, useLocation } from 'react-router-dom';
import InvoiceSearchWidget    from '../../components/returns/InvoiceSearchWidget';
import ReturnItemSelector     from '../../components/returns/ReturnItemSelector';
import ReturnSummaryPanel     from '../../components/returns/ReturnSummaryPanel';
import ExchangeProductPicker  from '../../components/returns/ExchangeProductPicker';
import { returnsService }     from '../../services/returns/returnsService';
import type { ReturnableItemsResponse, ReturnItemInput } from '../../types/returns';

interface SelectedVariant {
  productVariantId: string;
  productName: string;
  sku: string;
  sellingPrice: number;
}

function formatMoney(n: number) {
  return `₹${n.toLocaleString('en-IN', { minimumFractionDigits: 2 })}`;
}

export default function ProcessExchangePage() {
  const navigate = useNavigate();
  const location = useLocation();
  const preloaded = (location.state as { saleData?: ReturnableItemsResponse } | null)?.saleData;

  const [saleData, setSaleData]             = useState<ReturnableItemsResponse | null>(preloaded ?? null);
  const [selected, setSelected]             = useState<ReturnItemInput[]>([]);
  const [returnReason, setReturnReason]     = useState('');
  const [notes, setNotes]                   = useState('');
  const [replacement, setReplacement]       = useState<SelectedVariant | null>(null);
  const [replacementQty, setReplacementQty] = useState(1);
  const [submitting, setSubmitting]         = useState(false);
  const [error, setError]                   = useState<string | null>(null);

  const returnedValue = selected.reduce((sum, s) => {
    const item = saleData?.items.find(i => i.saleItemId === s.saleItemId);
    return sum + (item ? s.returnQuantity * item.unitPrice : 0);
  }, 0);

  const replacementValue = replacement ? replacementQty * replacement.sellingPrice : 0;
  const difference       = replacementValue - returnedValue;

  const handleSubmit = async () => {
    if (!saleData || !replacement || selected.length === 0 || !returnReason.trim()) return;
    setSubmitting(true);
    setError(null);
    try {
      const result = await returnsService.processExchange({
        originalSaleId: saleData.saleId,
        returnItems: selected,
        replacementProductVariantId: replacement.productVariantId,
        replacementQuantity: replacementQty,
        returnReason: returnReason.trim(),
        notes: notes.trim() || undefined,
      });
      navigate(`/returns/${result.saleReturnId}`, { state: { justCreated: true } });
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Exchange processing failed. Please try again.';
      setError(msg);
      setSubmitting(false);
    }
  };

  const canSubmit = saleData && replacement && selected.length > 0 && returnReason.trim().length > 0 && !submitting;

  // Difference banner color: orange = customer pays, green = store owes, gray = even
  const diffStyle =
    difference > 0
      ? { bg: 'var(--rs-warning-bg)', border: 'var(--rs-warning)', text: 'var(--rs-warning)' }
      : difference < 0
      ? { bg: 'var(--rs-success-bg)', border: 'var(--rs-success)', text: 'var(--rs-success)' }
      : { bg: 'var(--rs-neutral-100)', border: 'var(--rs-neutral-300)', text: 'var(--rs-neutral-900)' };

  return (
    <div style={{ maxWidth: '1100px', margin: '0 auto', padding: '32px 16px', display: 'flex', flexDirection: 'column', gap: '24px' }}>
      <div style={{ display: 'flex', alignItems: 'center', gap: '12px' }}>
        <button onClick={() => navigate('/returns')} style={{ background: 'none', border: 'none', color: 'var(--rs-neutral-600)', cursor: 'pointer', fontSize: '14px', padding: 0 }}>← Back</button>
        <h1 style={{ fontSize: '20px', fontWeight: 700, color: 'var(--rs-neutral-900)', margin: 0 }}>Process Exchange</h1>
      </div>

      {error && (
        <div style={{ background: 'var(--rs-danger-bg)', border: '1px solid var(--rs-danger)', borderRadius: 'var(--rs-radius)', padding: '12px 16px', fontSize: '13px', color: 'var(--rs-danger)' }}>{error}</div>
      )}

      {!saleData && <InvoiceSearchWidget onSaleLoaded={data => { setSaleData(data); setSelected([]); }} />}

      {saleData && (
        <>
          <div style={{ background: 'var(--rs-info-bg)', border: '1px solid var(--rs-info)', borderRadius: 'var(--rs-radius)', padding: '12px 16px', display: 'flex', alignItems: 'center', justifyContent: 'space-between', fontSize: '13px' }}>
            <span style={{ color: 'var(--rs-info)', fontWeight: 500 }}>
              Invoice {saleData.invoiceNumber || saleData.saleId.slice(0, 8) + '…'}
              {saleData.customerName && <span style={{ opacity: 0.8, marginLeft: '8px' }}>— {saleData.customerName}</span>}
            </span>
            <button onClick={() => setSaleData(null)} style={{ fontSize: '12px', color: 'var(--rs-info)', background: 'none', border: 'none', textDecoration: 'underline', cursor: 'pointer' }}>
              Change invoice
            </button>
          </div>

          <div style={{ display: 'grid', gridTemplateColumns: '2fr 1fr', gap: '24px' }}>
            <div style={{ display: 'flex', flexDirection: 'column', gap: '20px' }}>
              {/* Step 1: Items to return */}
              <ReturnItemSelector items={saleData.items} selected={selected} onChange={setSelected} />

              {/* Step 2: Replacement item */}
              <ExchangeProductPicker
                selectedVariantId={replacement?.productVariantId ?? ''}
                selectedVariantSku={replacement?.sku ?? ''}
                selectedVariantName={replacement?.productName ?? ''}
                selectedVariantPrice={replacement?.sellingPrice ?? 0}
                onVariantSelected={v => setReplacement(v.productVariantId ? v : null)}
                replacementQuantity={replacementQty}
                onQuantityChange={setReplacementQty}
              />

              {/* Difference summary */}
              {replacement && selected.length > 0 && (
                <div style={{ borderRadius: 'var(--rs-radius)', border: `1px solid ${diffStyle.border}`, background: diffStyle.bg, padding: '16px 20px' }}>
                  <div style={{ display: 'flex', justifyContent: 'space-between', fontSize: '13px', marginBottom: '4px' }}>
                    <span style={{ color: 'var(--rs-neutral-600)' }}>Items being returned</span>
                    <span style={{ fontWeight: 500, color: 'var(--rs-neutral-900)' }}>{formatMoney(returnedValue)}</span>
                  </div>
                  <div style={{ display: 'flex', justifyContent: 'space-between', fontSize: '13px', marginBottom: '8px' }}>
                    <span style={{ color: 'var(--rs-neutral-600)' }}>Replacement item ({replacementQty}×)</span>
                    <span style={{ fontWeight: 500, color: 'var(--rs-neutral-900)' }}>{formatMoney(replacementValue)}</span>
                  </div>
                  <div style={{ display: 'flex', justifyContent: 'space-between', fontSize: '16px', fontWeight: 700, borderTop: `1px solid ${diffStyle.border}`, paddingTop: '8px' }}>
                    <span style={{ color: diffStyle.text }}>{difference > 0 ? 'Customer pays extra' : difference < 0 ? 'Store owes customer' : 'Even exchange'}</span>
                    <span style={{ color: diffStyle.text }}>
                      {difference !== 0 ? formatMoney(Math.abs(difference)) : '—'}
                    </span>
                  </div>
                </div>
              )}
            </div>

            {/* Right: reason + submit */}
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
                submitLabel="Process Exchange"
              />
              {!canSubmit && replacement === null && selected.length > 0 && (
                <p style={{ fontSize: '12px', color: 'var(--rs-warning)', marginTop: '8px', textAlign: 'center' }}>
                  Select a replacement item to continue.
                </p>
              )}
            </div>
          </div>
        </>
      )}
    </div>
  );
}
