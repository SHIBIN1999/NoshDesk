// src/components/returns/ExchangeProductPicker.tsx
// Phase 5 — Picks a replacement product variant for an exchange.
// Reuses the existing product variant search pattern from Phase 3/4.

import { useState, useCallback } from 'react';
import apiClient from '../../api/apiClient';

interface VariantResult {
  productVariantId: string;
  productName: string;
  sku: string;
  size?: string;
  color?: string;
  sellingPrice: number;
  quantityOnHand: number;
}

interface Props {
  selectedVariantId: string;
  selectedVariantSku: string;
  selectedVariantName: string;
  selectedVariantPrice: number;
  onVariantSelected: (variant: VariantResult) => void;
  replacementQuantity: number;
  onQuantityChange: (qty: number) => void;
}

function formatMoney(n: number) {
  return `₹${n.toLocaleString('en-IN', { minimumFractionDigits: 2 })}`;
}

export default function ExchangeProductPicker({
  selectedVariantId, selectedVariantSku, selectedVariantName, selectedVariantPrice,
  onVariantSelected, replacementQuantity, onQuantityChange,
}: Props) {
  const [searchTerm, setSearchTerm] = useState('');
  const [results, setResults]       = useState<VariantResult[]>([]);
  const [searching, setSearching]   = useState(false);

  const handleSearch = useCallback(async (term: string) => {
    setSearchTerm(term);
    if (term.trim().length < 2) { setResults([]); return; }

    setSearching(true);
    try {
      const { data } = await apiClient.get<VariantResult[]>(
        '/products/variants/search',
        { params: { q: term.trim(), pageSize: 10 } }
      );
      setResults(data);
    } catch {
      setResults([]);
    } finally {
      setSearching(false);
    }
  }, []);

  const handleSelect = (variant: VariantResult) => {
    onVariantSelected(variant);
    setSearchTerm('');
    setResults([]);
  };

  const qtyBtnStyle: React.CSSProperties = {
    width: '28px', height: '28px', borderRadius: '6px', border: '1px solid var(--rs-primary)',
    background: 'var(--rs-white)', color: 'var(--rs-primary)', fontSize: '15px',
    lineHeight: 1, cursor: 'pointer',
  };

  return (
    <div style={{
      background: 'var(--rs-white)', borderRadius: 'var(--rs-radius)', border: '1px solid var(--rs-neutral-300)',
      padding: '24px', display: 'flex', flexDirection: 'column', gap: '18px',
    }}>
      <h2 style={{ margin: 0, fontSize: '15px', fontWeight: 700, color: 'var(--rs-neutral-900)' }}>
        Replacement Item
      </h2>

      {/* Selected variant display */}
      {selectedVariantId ? (
        <div style={{ background: 'var(--rs-primary-tint)', border: '1px solid var(--rs-primary)', borderRadius: 'var(--rs-radius)', padding: '14px 16px' }}>
          <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'flex-start' }}>
            <div>
              <p style={{ margin: 0, fontSize: '13px', fontWeight: 700, color: 'var(--rs-primary)' }}>{selectedVariantName}</p>
              <p style={{ margin: '2px 0 0', fontSize: '11px', color: 'var(--rs-primary)' }}>SKU: {selectedVariantSku}</p>
            </div>
            <p style={{ margin: 0, fontSize: '14px', fontWeight: 700, color: 'var(--rs-primary)' }}>{formatMoney(selectedVariantPrice)}</p>
          </div>

          {/* Quantity for replacement */}
          <div style={{ marginTop: '12px', display: 'flex', alignItems: 'center', gap: '8px' }}>
            <label style={{ fontSize: '12px', fontWeight: 600, color: 'var(--rs-primary)' }}>Qty to issue:</label>
            <div style={{ display: 'flex', alignItems: 'center', gap: '4px' }}>
              <button onClick={() => onQuantityChange(Math.max(1, replacementQuantity - 1))} style={qtyBtnStyle}>−</button>
              <input
                type="number"
                value={replacementQuantity}
                min={1}
                onChange={e => onQuantityChange(Math.max(1, Number(e.target.value)))}
                style={{
                  width: '48px', textAlign: 'center', border: '1px solid var(--rs-primary)',
                  borderRadius: '6px', fontSize: '13px', padding: '4px', color: 'var(--rs-primary)',
                  background: 'var(--rs-white)', outline: 'none',
                }}
              />
              <button onClick={() => onQuantityChange(replacementQuantity + 1)} style={qtyBtnStyle}>+</button>
            </div>
            <p style={{ fontSize: '11px', color: 'var(--rs-primary)', marginLeft: 'auto' }}>
              Total: {formatMoney(replacementQuantity * selectedVariantPrice)}
            </p>
          </div>

          <button
            onClick={() => onVariantSelected({ productVariantId: '', productName: '', sku: '', sellingPrice: 0, quantityOnHand: 0 })}
            style={{ marginTop: '10px', fontSize: '11px', color: 'var(--rs-primary)', textDecoration: 'underline', background: 'none', border: 'none', cursor: 'pointer', padding: 0 }}
          >
            Change replacement item
          </button>
        </div>
      ) : (
        <>
          {/* Search input */}
          <div style={{ position: 'relative' }}>
            <input
              type="text"
              value={searchTerm}
              onChange={e => handleSearch(e.target.value)}
              placeholder="Search by product name or SKU…"
              style={{
                width: '100%', border: '1px solid var(--rs-neutral-300)', borderRadius: 'var(--rs-radius)',
                padding: '10px 14px', fontSize: '13px', color: 'var(--rs-neutral-900)', outline: 'none', boxSizing: 'border-box',
                background: 'var(--rs-white)',
              }}
            />
            {searching && (
              <span style={{ position: 'absolute', right: '12px', top: '50%', transform: 'translateY(-50%)', fontSize: '11px', color: 'var(--rs-neutral-600)' }}>
                Searching…
              </span>
            )}
          </div>

          {/* Results */}
          {results.length > 0 && (
            <div style={{ border: '1px solid var(--rs-neutral-300)', borderRadius: 'var(--rs-radius)', maxHeight: '224px', overflowY: 'auto' }}>
              {results.map((v, index) => (
                <button
                  key={v.productVariantId}
                  onClick={() => handleSelect(v)}
                  style={{
                    width: '100%', textAlign: 'left', padding: '12px 16px', background: 'none', border: 'none',
                    borderBottom: index < results.length - 1 ? '1px solid var(--rs-neutral-300)' : 'none', cursor: 'pointer',
                  }}
                >
                  <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
                    <div>
                      <p style={{ margin: 0, fontSize: '13px', fontWeight: 600, color: 'var(--rs-neutral-900)' }}>{v.productName}</p>
                      <p style={{ margin: '2px 0 0', fontSize: '11px', color: 'var(--rs-neutral-600)' }}>
                        {v.sku}
                        {v.size  && <span style={{ marginLeft: '8px' }}>/ {v.size}</span>}
                        {v.color && <span style={{ marginLeft: '8px' }}>/ {v.color}</span>}
                        <span style={{ marginLeft: '8px', color: v.quantityOnHand <= 0 ? 'var(--rs-danger)' : 'var(--rs-success)' }}>
                          Stock: {v.quantityOnHand}
                        </span>
                      </p>
                    </div>
                    <p style={{ margin: 0, fontSize: '13px', fontWeight: 700, color: 'var(--rs-neutral-900)' }}>{formatMoney(v.sellingPrice)}</p>
                  </div>
                  {v.quantityOnHand <= 0 && (
                    <p style={{ margin: '4px 0 0', fontSize: '11px', color: 'var(--rs-danger)' }}>Out of stock — cannot use for exchange</p>
                  )}
                </button>
              ))}
            </div>
          )}

          {searchTerm.length >= 2 && !searching && results.length === 0 && (
            <p style={{ fontSize: '13px', color: 'var(--rs-neutral-600)', textAlign: 'center', padding: '8px 0' }}>
              No matching variants found.
            </p>
          )}
        </>
      )}
    </div>
  );
}
