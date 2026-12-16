import { useState } from 'react';
import ProductSearchPanel from '../../components/billing/ProductSearchPanel';
import BillingCartPanel from '../../components/billing/BillingCartPanel';
import DiscountControls from '../../components/billing/DiscountControls';
import GstSummaryPanel from '../../components/billing/GstSummaryPanel';
import PaymentCapturePanel from '../../components/billing/PaymentCapturePanel';
import InvoiceView from '../../components/billing/InvoiceView';
import { CustomerSearchWidget } from '../../components/customers/CustomerSearchWidget';
import { calculateSale } from '../../services/billing/saleCalculator';
import { getReconciliationError } from '../../services/billing/paymentValidator';
import { salesService } from '../../services/billing/salesService';
import type {
  SellableProductSearchResult,
  CartItem,
  DiscountType,
  PaymentSplitEntry,
  InvoicePreview,
} from '../../types/billing';
import type { Customer } from '../../types/customer';
import { getErrorMessage } from '../../utils/getErrorMessage';

export default function POSBillingPage() {
  const [cartItems, setCartItems] = useState<CartItem[]>([]);
  const [invoiceDiscountType, setInvoiceDiscountType] = useState<DiscountType | undefined>();
  const [invoiceDiscountValue, setInvoiceDiscountValue] = useState<number | undefined>();
  const [paymentSplits, setPaymentSplits] = useState<PaymentSplitEntry[]>([]);
  const [invoice, setInvoice] = useState<InvoicePreview | null>(null);
  const [completing, setCompleting] = useState(false);
  const [completeError, setCompleteError] = useState<string | null>(null);

  // Phase 4 — optional customer selection
  const [selectedCustomer, setSelectedCustomer] = useState<Customer | null>(null);

  const handleSelect = (item: SellableProductSearchResult) => {
    setCartItems((prev) => {
      const existing = prev.find((c) => c.productVariantId === item.productVariantId);
      if (existing) {
        return prev.map((c) =>
          c.productVariantId === item.productVariantId
            ? { ...c, quantity: Math.min(c.quantity + 1, c.quantityAvailable) }
            : c
        );
      }
      return [
        ...prev,
        {
          productVariantId: item.productVariantId,
          productName: item.productName,
          sku: item.sku,
          size: item.size,
          color: item.color,
          sellingPrice: item.sellingPrice,
          gstRate: item.gstRate,
          quantityAvailable: item.quantityAvailable,
          quantity: 1,
        },
      ];
    });
  };

  const handleUpdateQuantity = (productVariantId: string, quantity: number) => {
    setCartItems((prev) => prev.map((c) => (c.productVariantId === productVariantId ? { ...c, quantity } : c)));
  };

  const handleRemove = (productVariantId: string) => {
    setCartItems((prev) => prev.filter((c) => c.productVariantId !== productVariantId));
  };

  const handleUpdateLineDiscount = (productVariantId: string, type?: DiscountType, value?: number) => {
    setCartItems((prev) =>
      prev.map((c) =>
        c.productVariantId === productVariantId
          ? { ...c, lineDiscountType: type, lineDiscountValue: value }
          : c
      )
    );
  };

  const calc = calculateSale(
    cartItems.map((i) => ({
      productVariantId: i.productVariantId,
      quantity: i.quantity,
      unitPrice: i.sellingPrice,
      gstRate: i.gstRate,
      lineDiscountType: i.lineDiscountType,
      lineDiscountValue: i.lineDiscountValue,
    })),
    invoiceDiscountType,
    invoiceDiscountValue
  );

  const reconciliationError = getReconciliationError(calc.grandTotal, paymentSplits);

  const resetForNextSale = () => {
    setCartItems([]);
    setInvoiceDiscountType(undefined);
    setInvoiceDiscountValue(undefined);
    setPaymentSplits([]);
    setSelectedCustomer(null);
  };

  const handleCompleteSale = async () => {
    if (cartItems.length === 0 || reconciliationError) return;

    setCompleting(true);
    setCompleteError(null);
    try {
      const res = await salesService.completeSale({
        customerId: selectedCustomer?.id,
        items: cartItems.map((c) => ({
          productVariantId: c.productVariantId,
          quantity: c.quantity,
          lineDiscountType: c.lineDiscountType,
          lineDiscountValue: c.lineDiscountValue,
        })),
        invoiceDiscountType,
        invoiceDiscountValue,
        payments: paymentSplits.map((p) => ({
          paymentMode: p.paymentMode,
          amount: p.amount,
          referenceNumber: p.referenceNumber,
        })),
      });

      const data = res.data;

      // Phase 5 — saleId added so the Return button can navigate directly
      setInvoice({
        saleId: data.saleId,
        invoiceNumber: data.invoiceNumber,
        invoiceDate: data.invoiceDate,
        customerName: data.customerName,
        items: data.items,
        subTotal: data.subTotal,
        itemDiscountTotal: data.itemDiscountTotal,
        invoiceDiscountAmount: data.invoiceDiscountAmount,
        taxableTotal: data.taxableTotal,
        gstTotal: data.gstTotal,
        grandTotal: data.grandTotal,
        payments: paymentSplits,
      });
    } catch (err: unknown) {
      setCompleteError(getErrorMessage(err, 'Failed to complete sale. Please try again.'));
    } finally {
      setCompleting(false);
    }
  };

  return (
    <div style={{ padding: '24px' }}>
      <h2 style={{ marginBottom: '16px', color: 'var(--rs-neutral-900)' }}>POS Billing</h2>

      {/* Phase 4 — Customer selector bar */}
      <div
        style={{
          background: 'var(--rs-white)',
          border: '1px solid var(--rs-neutral-300)',
          borderRadius: 'var(--rs-radius)',
          padding: '12px 16px',
          marginBottom: '16px',
          display: 'flex',
          alignItems: 'center',
          gap: '12px',
        }}
      >
        <span style={{ fontSize: '13px', fontWeight: 500, color: 'var(--rs-neutral-900)', whiteSpace: 'nowrap' }}>
          👤 Customer
        </span>

        {selectedCustomer ? (
          <div
            style={{
              display: 'flex',
              alignItems: 'center',
              gap: '8px',
              background: 'var(--rs-primary-tint)',
              borderRadius: '20px',
              padding: '4px 12px 4px 10px',
            }}
          >
            <span style={{ fontSize: '13px', fontWeight: 600, color: 'var(--rs-primary)' }}>
              {selectedCustomer.name}
            </span>
            <span style={{ fontSize: '12px', color: 'var(--rs-neutral-600)' }}>
              {selectedCustomer.mobileNumber}
            </span>
            <button
              onClick={() => setSelectedCustomer(null)}
              style={{
                background: 'none',
                border: 'none',
                cursor: 'pointer',
                color: 'var(--rs-neutral-600)',
                fontSize: '14px',
                padding: '0 0 0 4px',
                lineHeight: 1,
              }}
              title="Remove customer"
            >
              ✕
            </button>
          </div>
        ) : (
          <div style={{ flex: 1, maxWidth: '380px' }}>
            <CustomerSearchWidget
              onSelect={(c) => setSelectedCustomer(c)}
              placeholder="Search customer (optional — skip for walk-in)"
            />
          </div>
        )}

        {!selectedCustomer && (
          <span style={{ fontSize: '12px', color: 'var(--rs-neutral-600)' }}>
            Walk-in sale if no customer selected
          </span>
        )}
      </div>

      <div style={{ display: 'flex', gap: '16px' }}>
        <div
          style={{
            flex: 1,
            height: '800px',
            border: '1px solid var(--rs-neutral-300)',
            borderRadius: 'var(--rs-radius)',
            padding: '12px',
          }}
        >
          <ProductSearchPanel onSelect={handleSelect} />
        </div>
        <div
          style={{
            flex: 1,
            height: '800px',
            border: '1px solid var(--rs-neutral-300)',
            borderRadius: 'var(--rs-radius)',
            padding: '12px',
            overflowY: 'auto',
          }}
        >
          <BillingCartPanel
            items={cartItems}
            onUpdateQuantity={handleUpdateQuantity}
            onRemove={handleRemove}
            onUpdateLineDiscount={handleUpdateLineDiscount}
          />
          <DiscountControls
            invoiceDiscountType={invoiceDiscountType}
            invoiceDiscountValue={invoiceDiscountValue}
            onChange={(type, value) => {
              setInvoiceDiscountType(type);
              setInvoiceDiscountValue(value);
            }}
          />
          <GstSummaryPanel
            items={cartItems}
            invoiceDiscountType={invoiceDiscountType}
            invoiceDiscountValue={invoiceDiscountValue}
          />
          <PaymentCapturePanel grandTotal={calc.grandTotal} splits={paymentSplits} onChange={setPaymentSplits} />

          <button
            onClick={handleCompleteSale}
            disabled={cartItems.length === 0 || !!reconciliationError || completing}
            style={{
              width: '100%',
              marginTop: '16px',
              padding: '12px',
              borderRadius: 'var(--rs-radius)',
              border: 'none',
              background: cartItems.length === 0 || reconciliationError ? 'var(--rs-neutral-300)' : 'var(--rs-success)',
              color: 'var(--rs-white)',
              fontSize: '14px',
              fontWeight: 600,
              cursor: cartItems.length === 0 || reconciliationError ? 'not-allowed' : 'pointer',
            }}
          >
            {completing ? 'Completing Sale...' : 'Complete Sale'}
          </button>
          {completeError && (
            <p style={{ color: 'var(--rs-danger)', fontSize: '12px', marginTop: '8px' }}>{completeError}</p>
          )}
        </div>
      </div>

      {invoice && (
        <InvoiceView
          invoice={invoice}
          onClose={() => {
            setInvoice(null);
            resetForNextSale();
          }}
        />
      )}
    </div>
  );
}
