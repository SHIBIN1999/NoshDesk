import { useState, useEffect } from 'react';
import type { Product, ProductFormData, Category, Brand } from '../../types/catalog';

interface Props {
  initial?: Product;
  categories: Category[];
  brands: Brand[];
  onSubmit: (data: ProductFormData) => Promise<void>;
  onCancel: () => void;
  loading?: boolean;
  error?: string;
}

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

const sectionLabelStyle: React.CSSProperties = {
  fontSize: '11px',
  fontWeight: 600,
  color: 'var(--rs-neutral-600)',
  textTransform: 'uppercase',
  letterSpacing: '0.04em',
  margin: '0 0 8px 0',
};

export function ProductForm({ initial, categories, brands, onSubmit, onCancel, loading, error }: Props) {
  const [form, setForm] = useState<ProductFormData>({
    name: initial?.name ?? '',
    productCode: initial?.productCode ?? '',
    categoryId: initial?.categoryId ?? '',
    brandId: initial?.brandId ?? '',
    description: initial?.description ?? '',
    hsnCode: initial?.hsnCode ?? '',
    gstRate: initial?.gstRate ?? 0,
    productType: initial?.productType ?? 'Standard',
    sellingUnit: initial?.sellingUnit ?? 'Piece',
    sellingPrice: initial?.sellingPrice ?? 0,
    manualCost: initial?.manualCost,
    netWeight: initial?.netWeight,
    lowStockThreshold: initial?.lowStockThreshold ?? 0,
    hasExpiry: initial?.hasExpiry ?? false,
    defaultShelfLifeDays: initial?.defaultShelfLifeDays,
    imageUrl: initial?.imageUrl ?? '',
  });

  useEffect(() => {
    if (initial) {
      setForm({
        name: initial.name,
        productCode: initial.productCode,
        categoryId: initial.categoryId,
        brandId: initial.brandId ?? '',
        description: initial.description ?? '',
        hsnCode: initial.hsnCode ?? '',
        gstRate: initial.gstRate ?? 0,
        productType: initial.productType ?? 'Standard',
        sellingUnit: initial.sellingUnit ?? 'Piece',
        sellingPrice: initial.sellingPrice ?? 0,
        manualCost: initial.manualCost,
        netWeight: initial.netWeight,
        lowStockThreshold: initial.lowStockThreshold ?? 0,
        hasExpiry: initial.hasExpiry ?? false,
        defaultShelfLifeDays: initial.defaultShelfLifeDays,
        imageUrl: initial.imageUrl ?? '',
      });
    }
  }, [initial]);

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    await onSubmit({
      ...form,
      brandId: form.brandId || undefined,
      description: form.description || undefined,
      hsnCode: form.hsnCode || undefined,
    });
  };

  return (
    <form onSubmit={handleSubmit} style={{ display: 'flex', flexDirection: 'column', gap: '20px' }}>
      {error && (
        <div
          style={{
            background: 'var(--rs-danger-bg)',
            border: '1px solid var(--rs-danger)',
            color: 'var(--rs-danger)',
            padding: '10px 14px',
            borderRadius: 'var(--rs-radius)',
            fontSize: '13px',
          }}
        >
          {error}
        </div>
      )}

      {/* Section: Item Details */}
      <div>
        <p style={sectionLabelStyle}>Item Details</p>
        <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: '16px', marginBottom: '16px' }}>
          <div>
            <label style={labelStyle}>
              Product Name <span style={{ color: 'var(--rs-danger)' }}>*</span>
            </label>
            <input
              type="text"
              value={form.name}
              onChange={(e) => setForm((f) => ({ ...f, name: e.target.value }))}
              placeholder="e.g. Silk Kurti"
              maxLength={200}
              required
              style={inputStyle}
            />
          </div>
          <div>
            <label style={labelStyle}>
              Product Code <span style={{ color: 'var(--rs-danger)' }}>*</span>
            </label>
            <input
              type="text"
              value={form.productCode}
              onChange={(e) => setForm((f) => ({ ...f, productCode: e.target.value.toUpperCase() }))}
              placeholder="e.g. KURTI-001"
              maxLength={50}
              required
              style={{ ...inputStyle, fontFamily: 'monospace' }}
            />
          </div>
        </div>

        <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: '16px' }}>
          <div>
            <label style={labelStyle}>
              Category <span style={{ color: 'var(--rs-danger)' }}>*</span>
            </label>
            <select
              value={form.categoryId}
              onChange={(e) => setForm((f) => ({ ...f, categoryId: e.target.value }))}
              required
              style={inputStyle}
            >
              <option value="">Select category...</option>
              {categories.map((c) => (
                <option key={c.id} value={c.id}>{c.name}</option>
              ))}
            </select>
          </div>
          <div>
            <label style={labelStyle}>Brand</label>
            <select
              value={form.brandId}
              onChange={(e) => setForm((f) => ({ ...f, brandId: e.target.value }))}
              style={inputStyle}
            >
              <option value="">No brand</option>
              {brands.map((b) => (
                <option key={b.id} value={b.id}>{b.name}</option>
              ))}
            </select>
          </div>
        </div>
      </div>

      {/* Section: NoshDesk — Type, Selling Unit & Price */}
      <div>
        <p style={sectionLabelStyle}>Type & Selling</p>
        <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: '16px', marginBottom: '16px' }}>
          <div>
            <label style={labelStyle}>Product Type</label>
            <select
              value={form.productType}
              onChange={(e) => setForm((f) => ({ ...f, productType: e.target.value as ProductFormData['productType'] }))}
              style={inputStyle}
            >
              <option value="Standard">Standard (bought-in)</option>
              <option value="FreshlyMade">Freshly Made (recipe/batch)</option>
              <option value="SupplyItem">Supply Item</option>
            </select>
          </div>
          <div>
            <label style={labelStyle}>Selling Unit</label>
            <select
              value={form.sellingUnit}
              onChange={(e) => setForm((f) => ({ ...f, sellingUnit: e.target.value as ProductFormData['sellingUnit'] }))}
              style={inputStyle}
            >
              <option value="Piece">Piece</option>
              <option value="Gram">Gram</option>
              <option value="Ml">Ml</option>
              <option value="Plate">Plate</option>
            </select>
          </div>
        </div>
        <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr 1fr', gap: '16px' }}>
          <div>
            <label style={labelStyle}>Selling Price</label>
            <input
              type="number"
              min={0}
              step={0.01}
              value={form.sellingPrice}
              onChange={(e) => setForm((f) => ({ ...f, sellingPrice: Number(e.target.value) || 0 }))}
              style={inputStyle}
            />
          </div>
          <div>
            <label style={labelStyle}>Manual Cost</label>
            <input
              type="number"
              min={0}
              step={0.01}
              value={form.manualCost ?? ''}
              onChange={(e) => setForm((f) => ({ ...f, manualCost: e.target.value === '' ? undefined : Number(e.target.value) }))}
              placeholder="Ignored if Freshly Made"
              style={inputStyle}
            />
          </div>
          <div>
            <label style={labelStyle}>Low Stock Threshold</label>
            <input
              type="number"
              min={0}
              step={0.01}
              value={form.lowStockThreshold}
              onChange={(e) => setForm((f) => ({ ...f, lowStockThreshold: Number(e.target.value) || 0 }))}
              style={inputStyle}
            />
          </div>
        </div>
      </div>

      {/* Section: NoshDesk — Expiry */}
      <div>
        <p style={sectionLabelStyle}>Expiry</p>
        <div style={{ display: 'flex', alignItems: 'center', gap: '10px', marginBottom: form.hasExpiry ? '12px' : 0 }}>
          <input
            type="checkbox"
            id="hasExpiry"
            checked={form.hasExpiry}
            onChange={(e) => setForm((f) => ({ ...f, hasExpiry: e.target.checked }))}
          />
          <label htmlFor="hasExpiry" style={{ ...labelStyle, marginBottom: 0 }}>This product has an expiry date once produced/received</label>
        </div>
        {form.hasExpiry && (
          <div style={{ maxWidth: '240px' }}>
            <label style={labelStyle}>Default Shelf Life (days)</label>
            <input
              type="number"
              min={1}
              value={form.defaultShelfLifeDays ?? ''}
              onChange={(e) => setForm((f) => ({ ...f, defaultShelfLifeDays: e.target.value === '' ? undefined : Number(e.target.value) }))}
              style={inputStyle}
            />
          </div>
        )}
      </div>

      {/* Section: Tax */}
      <div>
        <p style={sectionLabelStyle}>Tax</p>
        <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: '16px' }}>
          <div>
            <label style={labelStyle}>HSN Code</label>
            <input
              type="text"
              value={form.hsnCode}
              onChange={(e) => setForm((f) => ({ ...f, hsnCode: e.target.value }))}
              placeholder="e.g. 6204"
              maxLength={20}
              style={{ ...inputStyle, fontFamily: 'monospace' }}
            />
          </div>
          <div>
            <label style={labelStyle}>GST Rate (%)</label>
            <input
              type="number"
              min={0}
              max={100}
              step={0.01}
              value={form.gstRate}
              onChange={(e) => setForm((f) => ({ ...f, gstRate: Number(e.target.value) || 0 }))}
              placeholder="e.g. 5"
              style={inputStyle}
            />
          </div>
        </div>
      </div>

      {/* Section: Description */}
      <div>
        <p style={sectionLabelStyle}>Description</p>
        <textarea
          value={form.description}
          onChange={(e) => setForm((f) => ({ ...f, description: e.target.value }))}
          placeholder="Optional product description"
          maxLength={1000}
          rows={3}
          style={{ ...inputStyle, resize: 'vertical' }}
        />
      </div>

      <div style={{ display: 'flex', gap: '12px', justifyContent: 'flex-end', paddingTop: '4px', borderTop: '1px solid var(--rs-neutral-300)', marginTop: '4px' }}>
        <button
          type="button"
          onClick={onCancel}
          style={{
            padding: '8px 16px',
            fontSize: '13px',
            border: '1px solid var(--rs-neutral-300)',
            borderRadius: 'var(--rs-radius)',
            color: 'var(--rs-neutral-900)',
            background: 'var(--rs-white)',
            cursor: 'pointer',
            marginTop: '12px',
          }}
        >
          Cancel
        </button>
        <button
          type="submit"
          disabled={loading}
          style={{
            padding: '8px 16px',
            fontSize: '13px',
            border: 'none',
            borderRadius: 'var(--rs-radius)',
            color: 'var(--rs-white)',
            background: 'var(--rs-primary)',
            cursor: loading ? 'not-allowed' : 'pointer',
            opacity: loading ? 0.6 : 1,
            marginTop: '12px',
          }}
        >
          {loading ? 'Saving...' : initial ? 'Update Product' : 'Create Product'}
        </button>
      </div>
    </form>
  );
}
