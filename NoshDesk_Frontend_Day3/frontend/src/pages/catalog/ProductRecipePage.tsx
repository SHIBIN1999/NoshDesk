// NoshDesk Day 1 — "Product -> Recipe" tab/page.
// Day 1 scope: view/save the current recipe and see a best-effort calculated cost.
// Full versioning/cost-history engine is Day 2 — see docs/KNOWN_GAPS_AND_CLARIFICATIONS.md.

import { useState, useEffect, useCallback } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import { recipeService } from '../../services/catalog/recipeService';
import { rawMaterialService } from '../../services/operations/rawMaterialService';
import { productService } from '../../services/catalog/productService';
import type { RecipeFormData, RecipeItemData } from '../../types/noshdesk';
import type { RawMaterial } from '../../types/noshdesk';
import type { Product } from '../../types/catalog';
import { getErrorMessage } from '../../utils/getErrorMessage';

const inputStyle: React.CSSProperties = {
  width: '100%',
  border: '1px solid var(--rs-neutral-300)',
  borderRadius: 'var(--rs-radius)',
  padding: '8px 12px',
  fontSize: '13px',
  color: 'var(--rs-neutral-900)',
  background: 'var(--rs-white)',
  boxSizing: 'border-box',
};

const labelStyle: React.CSSProperties = {
  display: 'block',
  fontSize: '13px',
  fontWeight: 500,
  color: 'var(--rs-neutral-900)',
  marginBottom: '4px',
};

const emptyForm: RecipeFormData = {
  standardYield: 1,
  packagingCost: 0,
  labourHours: 0,
  labourRate: 0,
  electricityHours: 0,
  electricityRate: 0,
  overheadPercent: 0,
  salesExpensePercent: 0,
  marketingExpensePercent: 0,
  makingProcess: '',
  notes: '',
  items: [],
};

// Narrows an unknown catch-block error down to the API's { error: string } shape
// without resorting to `any` — see the identical helper in ProductsPage.tsx.
export default function ProductRecipePage() {
  const { productId } = useParams<{ productId: string }>();
  const navigate = useNavigate();

  const [product, setProduct] = useState<Product | null>(null);
  const [rawMaterials, setRawMaterials] = useState<RawMaterial[]>([]);
  const [form, setForm] = useState<RecipeFormData>(emptyForm);
  const [calculated, setCalculated] = useState<{ batchCost: number; unitCost: number; marginPercent: number } | null>(null);
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState('');
  const [savedMessage, setSavedMessage] = useState('');

  const load = useCallback(async () => {
    if (!productId) return;
    setLoading(true);
    setError('');
    try {
      const [productRes, materialsRes, recipeRes] = await Promise.all([
        productService.getById(productId),
        rawMaterialService.getAll(true),
        recipeService.getByProduct(productId),
      ]);
      setProduct(productRes.data);
      setRawMaterials(materialsRes.data);
      if (recipeRes.data) {
        const r = recipeRes.data;
        setForm({
          standardYield: r.standardYield,
          packagingCost: r.packagingCost,
          labourHours: r.labourHours,
          labourRate: r.labourRate,
          electricityHours: r.electricityHours,
          electricityRate: r.electricityRate,
          overheadPercent: r.overheadPercent,
          salesExpensePercent: r.salesExpensePercent,
          marketingExpensePercent: r.marketingExpensePercent,
          makingProcess: r.makingProcess ?? '',
          notes: r.notes ?? '',
          items: r.items,
        });
        setCalculated({ batchCost: r.calculatedBatchCost, unitCost: r.calculatedUnitCost, marginPercent: r.grossMarginPercent });
      }
    } catch {
      setError('Failed to load recipe. Please try again.');
    } finally {
      setLoading(false);
    }
  }, [productId]);

  useEffect(() => { load(); }, [load]);

  const addItem = () => {
    if (rawMaterials.length === 0) return;
    const item: RecipeItemData = { rawMaterialId: rawMaterials[0].id, quantityRequired: 0, unit: rawMaterials[0].unit };
    setForm(f => ({ ...f, items: [...f.items, item] }));
  };

  const updateItem = (index: number, patch: Partial<RecipeItemData>) => {
    setForm(f => ({ ...f, items: f.items.map((it, i) => (i === index ? { ...it, ...patch } : it)) }));
  };

  const removeItem = (index: number) => {
    setForm(f => ({ ...f, items: f.items.filter((_, i) => i !== index) }));
  };

  const handleSave = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!productId) return;
    setSaving(true);
    setError('');
    setSavedMessage('');
    try {
      const res = await recipeService.upsert(productId, form);
      const data = res.data as { calculatedBatchCost: number; calculatedUnitCost: number; grossMarginPercent: number };
      setCalculated({ batchCost: data.calculatedBatchCost, unitCost: data.calculatedUnitCost, marginPercent: data.grossMarginPercent });
      setSavedMessage('Recipe saved.');
      window.setTimeout(() => setSavedMessage(''), 3000);
    } catch (err: unknown) {
      setError(getErrorMessage(err, 'Failed to save recipe.'));
    } finally {
      setSaving(false);
    }
  };

  if (loading) {
    return <div style={{ padding: '64px', textAlign: 'center', color: 'var(--rs-neutral-600)' }}>Loading recipe...</div>;
  }

  return (
    <div style={{ padding: '24px', maxWidth: '800px', margin: '0 auto' }}>
      <div style={{ marginBottom: '16px' }}>
        <button onClick={() => navigate('/catalog/products')} style={{ background: 'none', border: 'none', color: 'var(--rs-primary)', fontSize: '13px', cursor: 'pointer', padding: 0 }}>
          ← Back to Products
        </button>
      </div>

      <div style={{ background: 'var(--rs-white)', borderRadius: 'var(--rs-radius)', padding: '20px 24px', marginBottom: '20px', border: '1px solid var(--rs-neutral-300)' }}>
        <h1 style={{ fontSize: '20px', fontWeight: '600', color: 'var(--rs-neutral-900)', margin: 0 }}>
          Recipe — {product?.name ?? 'Product'}
        </h1>
        <p style={{ fontSize: '13px', color: 'var(--rs-neutral-600)', margin: '4px 0 0 0' }}>
          Bill of materials and cost model. Costing shown here is a Day 1 estimate — the full costing engine lands Day 2.
        </p>
      </div>

      {error && (
        <div style={{ background: 'var(--rs-danger-bg)', border: '1px solid var(--rs-danger)', color: 'var(--rs-danger)', padding: '12px 16px', borderRadius: 'var(--rs-radius)', marginBottom: '16px', fontSize: '13px' }}>
          {error}
        </div>
      )}

      {savedMessage && (
        <div style={{ background: 'var(--rs-success-bg)', border: '1px solid var(--rs-success)', color: 'var(--rs-success)', padding: '12px 16px', borderRadius: 'var(--rs-radius)', marginBottom: '16px', fontSize: '13px' }}>
          ✓ {savedMessage}
        </div>
      )}

      {calculated && (
        <div style={{ display: 'grid', gridTemplateColumns: 'repeat(3, 1fr)', gap: '12px', marginBottom: '20px' }}>
          {[
            ['Batch Cost', calculated.batchCost],
            ['Unit Cost', calculated.unitCost],
            ['Gross Margin %', calculated.marginPercent],
          ].map(([label, value]) => (
            <div key={label as string} style={{ background: 'var(--rs-white)', border: '1px solid var(--rs-neutral-300)', borderRadius: 'var(--rs-radius)', padding: '14px' }}>
              <p style={{ fontSize: '11px', color: 'var(--rs-neutral-600)', margin: 0, textTransform: 'uppercase' }}>{label}</p>
              <p style={{ fontSize: '18px', fontWeight: 600, color: 'var(--rs-neutral-900)', margin: '4px 0 0 0' }}>
                {typeof value === 'number' ? value.toFixed(2) : value}{label === 'Gross Margin %' ? '%' : ''}
              </p>
            </div>
          ))}
        </div>
      )}

      <form onSubmit={handleSave} style={{ background: 'var(--rs-white)', border: '1px solid var(--rs-neutral-300)', borderRadius: 'var(--rs-radius)', padding: '20px', display: 'flex', flexDirection: 'column', gap: '18px' }}>
        <div>
          <label style={labelStyle}>Standard Yield (units per batch) *</label>
          <input required type="number" min={0.01} step={0.01} value={form.standardYield}
            onChange={e => setForm(f => ({ ...f, standardYield: Number(e.target.value) || 0 }))} style={{ ...inputStyle, maxWidth: '200px' }} />
        </div>

        <div>
          <p style={{ fontSize: '13px', fontWeight: 600, color: 'var(--rs-neutral-900)', margin: '0 0 10px 0' }}>Ingredients</p>
          {form.items.map((item, i) => (
            <div key={i} style={{ display: 'grid', gridTemplateColumns: '2fr 1fr 1fr auto', gap: '10px', marginBottom: '8px', alignItems: 'center' }}>
              <select value={item.rawMaterialId} onChange={e => {
                const material = rawMaterials.find(m => m.id === e.target.value);
                updateItem(i, { rawMaterialId: e.target.value, unit: material?.unit ?? item.unit });
              }} style={inputStyle}>
                {rawMaterials.map(m => <option key={m.id} value={m.id}>{m.name}</option>)}
              </select>
              <input type="number" min={0} step={0.01} value={item.quantityRequired}
                onChange={e => updateItem(i, { quantityRequired: Number(e.target.value) || 0 })} style={inputStyle} placeholder="Qty" />
              <input value={item.unit} onChange={e => updateItem(i, { unit: e.target.value })} style={inputStyle} placeholder="Unit" />
              <button type="button" onClick={() => removeItem(i)} style={{ color: 'var(--rs-danger)', background: 'none', border: 'none', cursor: 'pointer', fontSize: '13px' }}>Remove</button>
            </div>
          ))}
          <button type="button" onClick={addItem} disabled={rawMaterials.length === 0} style={{ marginTop: '4px', background: 'var(--rs-primary-tint)', color: 'var(--rs-primary)', border: 'none', padding: '6px 12px', borderRadius: 'var(--rs-radius)', fontSize: '13px', cursor: 'pointer' }}>
            + Add Ingredient
          </button>
          {rawMaterials.length === 0 && (
            <p style={{ fontSize: '12px', color: 'var(--rs-neutral-600)', marginTop: '6px' }}>Add raw materials first under Operations → Raw Materials.</p>
          )}
        </div>

        <div>
          <p style={{ fontSize: '13px', fontWeight: 600, color: 'var(--rs-neutral-900)', margin: '0 0 10px 0' }}>Cost Components</p>
          <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr 1fr', gap: '14px' }}>
            <div><label style={labelStyle}>Packaging Cost</label><input type="number" min={0} step={0.01} value={form.packagingCost} onChange={e => setForm(f => ({ ...f, packagingCost: Number(e.target.value) || 0 }))} style={inputStyle} /></div>
            <div><label style={labelStyle}>Labour Hours</label><input type="number" min={0} step={0.01} value={form.labourHours} onChange={e => setForm(f => ({ ...f, labourHours: Number(e.target.value) || 0 }))} style={inputStyle} /></div>
            <div><label style={labelStyle}>Labour Rate / hr</label><input type="number" min={0} step={0.01} value={form.labourRate} onChange={e => setForm(f => ({ ...f, labourRate: Number(e.target.value) || 0 }))} style={inputStyle} /></div>
            <div><label style={labelStyle}>Electricity Hours</label><input type="number" min={0} step={0.01} value={form.electricityHours} onChange={e => setForm(f => ({ ...f, electricityHours: Number(e.target.value) || 0 }))} style={inputStyle} /></div>
            <div><label style={labelStyle}>Electricity Rate / hr</label><input type="number" min={0} step={0.01} value={form.electricityRate} onChange={e => setForm(f => ({ ...f, electricityRate: Number(e.target.value) || 0 }))} style={inputStyle} /></div>
            <div><label style={labelStyle}>Overhead %</label><input type="number" min={0} step={0.01} value={form.overheadPercent} onChange={e => setForm(f => ({ ...f, overheadPercent: Number(e.target.value) || 0 }))} style={inputStyle} /></div>
          </div>
        </div>

        <div>
          <label style={labelStyle}>Making Process / Notes</label>
          <textarea rows={3} value={form.makingProcess} onChange={e => setForm(f => ({ ...f, makingProcess: e.target.value }))} style={{ ...inputStyle, resize: 'vertical' }} />
        </div>

        <div style={{ display: 'flex', justifyContent: 'flex-end', paddingTop: '8px', borderTop: '1px solid var(--rs-neutral-300)' }}>
          <button type="submit" disabled={saving} style={{ padding: '8px 20px', fontSize: '13px', border: 'none', borderRadius: 'var(--rs-radius)', color: 'var(--rs-white)', background: 'var(--rs-primary)', cursor: saving ? 'not-allowed' : 'pointer', opacity: saving ? 0.6 : 1 }}>
            {saving ? 'Saving...' : 'Save Recipe'}
          </button>
        </div>
      </form>
    </div>
  );
}
