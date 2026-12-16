import { useState } from 'react';
import type { PaymentMode, PaymentSplitEntry } from '../../types/billing';
import { getReconciliationError } from '../../services/billing/paymentValidator';

interface PaymentCapturePanelProps {
  grandTotal: number;
  splits: PaymentSplitEntry[];
  onChange: (splits: PaymentSplitEntry[]) => void;
}

let nextId = 1;

export default function PaymentCapturePanel({ grandTotal, splits, onChange }: PaymentCapturePanelProps) {
  const [newMode, setNewMode] = useState<PaymentMode>('Cash');

  const totalEntered = splits.reduce((sum, s) => sum + s.amount, 0);
  const remaining = Math.round((grandTotal - totalEntered) * 100) / 100;
  const error = getReconciliationError(grandTotal, splits);

  const addSplit = () => {
    const amount = remaining > 0 ? remaining : 0;
    onChange([
      ...splits,
      { id: String(nextId++), paymentMode: newMode, amount, referenceNumber: undefined },
    ]);
  };

  const updateSplit = (id: string, patch: Partial<PaymentSplitEntry>) => {
    onChange(splits.map((s) => (s.id === id ? { ...s, ...patch } : s)));
  };

  const removeSplit = (id: string) => {
    onChange(splits.filter((s) => s.id !== id));
  };

  return (
    <div style={{ borderTop: '1px solid var(--rs-neutral-300)', paddingTop: '12px', marginTop: '12px' }}>
      <h4 style={{ fontSize: '14px', fontWeight: 600, margin: '0 0 8px 0', color: 'var(--rs-neutral-900)' }}>
        Payment
      </h4>

      {splits.map((split) => (
        <div key={split.id} style={{ display: 'flex', alignItems: 'center', gap: '8px', marginBottom: '6px' }}>
          <select
            value={split.paymentMode}
            onChange={(e) => updateSplit(split.id, { paymentMode: e.target.value as PaymentMode })}
            style={{ fontSize: '13px', padding: '4px 6px', borderRadius: 'var(--rs-radius)', border: '1px solid var(--rs-neutral-300)' }}
          >
            <option value="Cash">Cash</option>
            <option value="UPI">UPI</option>
            <option value="Card">Card</option>
          </select>

          <input
            type="number"
            min={0}
            value={split.amount}
            onChange={(e) => updateSplit(split.id, { amount: Number(e.target.value) || 0 })}
            style={{ width: '90px', fontSize: '13px', padding: '4px 6px', borderRadius: 'var(--rs-radius)', border: '1px solid var(--rs-neutral-300)' }}
          />

          {split.paymentMode !== 'Cash' && (
            <input
              type="text"
              placeholder="Reference no."
              value={split.referenceNumber ?? ''}
              onChange={(e) => updateSplit(split.id, { referenceNumber: e.target.value || undefined })}
              style={{ flex: 1, fontSize: '13px', padding: '4px 6px', borderRadius: 'var(--rs-radius)', border: '1px solid var(--rs-neutral-300)' }}
            />
          )}

          <button
            onClick={() => removeSplit(split.id)}
            style={{ background: 'none', border: 'none', color: 'var(--rs-danger)', cursor: 'pointer', fontSize: '13px' }}
          >
            Remove
          </button>
        </div>
      ))}

      <div style={{ display: 'flex', alignItems: 'center', gap: '8px', marginTop: '8px' }}>
        <select
          value={newMode}
          onChange={(e) => setNewMode(e.target.value as PaymentMode)}
          style={{ fontSize: '13px', padding: '4px 6px', borderRadius: 'var(--rs-radius)', border: '1px solid var(--rs-neutral-300)' }}
        >
          <option value="Cash">Cash</option>
          <option value="UPI">UPI</option>
          <option value="Card">Card</option>
        </select>
        <button
          onClick={addSplit}
          style={{
            fontSize: '13px',
            padding: '4px 10px',
            borderRadius: 'var(--rs-radius)',
            border: '1px solid var(--rs-primary)',
            color: 'var(--rs-primary)',
            background: 'var(--rs-white)',
            cursor: 'pointer',
          }}
        >
          + Add payment
        </button>
      </div>

      <div style={{ marginTop: '12px', fontSize: '13px', display: 'flex', flexDirection: 'column', gap: '4px' }}>
        <Row label="Grand Total" value={grandTotal} />
        <Row label="Entered" value={totalEntered} />
        <Row
          label={remaining >= 0 ? 'Remaining' : 'Overpaid'}
          value={Math.abs(remaining)}
          highlight={remaining !== 0}
        />
      </div>

      {error ? (
        <p style={{ fontSize: '12px', color: 'var(--rs-danger)', marginTop: '8px' }}>{error}</p>
      ) : splits.length > 0 ? (
        <p style={{ fontSize: '12px', color: 'var(--rs-success)', marginTop: '8px' }}>✓ Payment fully reconciled.</p>
      ) : null}
    </div>
  );
}

function Row({ label, value, highlight }: { label: string; value: number; highlight?: boolean }) {
  return (
    <div style={{ display: 'flex', justifyContent: 'space-between', fontWeight: highlight ? 600 : 400, color: 'var(--rs-neutral-900)' }}>
      <span>{label}</span>
      <span style={{ color: highlight ? 'var(--rs-danger)' : undefined }}>₹{value.toFixed(2)}</span>
    </div>
  );
}
