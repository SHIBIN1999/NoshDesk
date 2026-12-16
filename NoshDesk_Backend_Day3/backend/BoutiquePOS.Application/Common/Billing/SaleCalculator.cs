using BoutiquePOS.Domain.Enums;

namespace BoutiquePOS.Application.Common.Billing;

/// <summary>
/// Pure calculation logic for sale totals. No database access, no MediatR —
/// deliberately kept dependency-free so it can be unit tested in isolation
/// and reused unchanged by the CompleteSale_Handler in Module 3.7.
///
/// Module 3.3 introduced the discount math. Module 3.4 adds GST on top:
/// GST is computed per line on each line's taxable amount AFTER both the
/// line-level discount and the proportionally-allocated invoice-level discount,
/// so the tax figure is always calculated on the true post-discount value.
/// </summary>
public static class SaleCalculator
{
    public record SaleLineCalcInput(
        Guid ProductVariantId,
        int Quantity,
        decimal UnitPrice,
        decimal GstRate,
        DiscountType? LineDiscountType,
        decimal? LineDiscountValue);

    public record SaleLineCalcResult(
        Guid ProductVariantId,
        decimal LineSubtotal,
        decimal LineDiscountAmount,
        decimal TaxableAmount,   // after line discount AND proportional invoice discount allocation
        decimal GstRate,
        decimal GstAmount,
        decimal LineTotal);      // TaxableAmount + GstAmount

    public record SaleCalculationResult(
        List<SaleLineCalcResult> Lines,
        decimal SubTotal,           // sum of qty * unitPrice, before any discount
        decimal ItemDiscountTotal,  // sum of line-level discount amounts
        decimal InvoiceDiscountAmount,
        decimal TaxableTotal,       // SubTotal - ItemDiscountTotal - InvoiceDiscountAmount
        decimal GstTotal,           // sum of per-line GST amounts
        decimal GrandTotal);        // TaxableTotal + GstTotal

    /// <summary>
    /// Computes the discount amount for a single line, given its pre-discount subtotal.
    /// Clamped so a discount can never exceed the line's own subtotal or go negative.
    /// </summary>
    public static decimal CalculateLineDiscountAmount(
        decimal lineSubtotal,
        DiscountType? discountType,
        decimal? discountValue)
    {
        if (discountType is null || discountValue is null || discountValue <= 0)
            return 0m;

        var amount = discountType == DiscountType.Percentage
            ? lineSubtotal * (Math.Clamp(discountValue.Value, 0, 100) / 100m)
            : discountValue.Value;

        return Math.Clamp(amount, 0, lineSubtotal);
    }

    /// <summary>
    /// Computes full sale totals: per-line subtotal/discount/taxable/GST, and
    /// invoice-wide subtotal/discount/taxable/GST/grand totals.
    /// </summary>
    public static SaleCalculationResult CalculateSale(
        List<SaleLineCalcInput> lines,
        DiscountType? invoiceDiscountType,
        decimal? invoiceDiscountValue)
    {
        // Step 1: per-line subtotal and line-level discount
        var lineSubtotals = lines.ToDictionary(
            l => l.ProductVariantId,
            l => l.Quantity * l.UnitPrice);

        var lineDiscounts = lines.ToDictionary(
            l => l.ProductVariantId,
            l => CalculateLineDiscountAmount(lineSubtotals[l.ProductVariantId], l.LineDiscountType, l.LineDiscountValue));

        var lineTaxableBeforeInvoiceDiscount = lines.ToDictionary(
            l => l.ProductVariantId,
            l => lineSubtotals[l.ProductVariantId] - lineDiscounts[l.ProductVariantId]);

        var subTotal = lineSubtotals.Values.Sum();
        var itemDiscountTotal = lineDiscounts.Values.Sum();
        var preInvoiceDiscountTaxable = lineTaxableBeforeInvoiceDiscount.Values.Sum();

        // Step 2: invoice-level discount, clamped against what's left after item discounts
        var invoiceDiscountAmount = CalculateLineDiscountAmount(
            preInvoiceDiscountTaxable, invoiceDiscountType, invoiceDiscountValue);

        // Step 3: allocate the invoice discount proportionally across lines,
        // then compute GST per line on the final, fully-discounted taxable amount.
        var results = new List<SaleLineCalcResult>();
        foreach (var line in lines)
        {
            var lineTaxableBefore = lineTaxableBeforeInvoiceDiscount[line.ProductVariantId];

            var proportionalShare = preInvoiceDiscountTaxable > 0
                ? lineTaxableBefore / preInvoiceDiscountTaxable
                : 0m;

            var allocatedInvoiceDiscount = invoiceDiscountAmount * proportionalShare;
            var finalTaxable = Math.Round(lineTaxableBefore - allocatedInvoiceDiscount, 2);

            var gstAmount = Math.Round(finalTaxable * (line.GstRate / 100m), 2);

            results.Add(new SaleLineCalcResult(
                line.ProductVariantId,
                lineSubtotals[line.ProductVariantId],
                lineDiscounts[line.ProductVariantId],
                finalTaxable,
                line.GstRate,
                gstAmount,
                finalTaxable + gstAmount));
        }

        var taxableTotal = Math.Round(subTotal - itemDiscountTotal - invoiceDiscountAmount, 2);
        var gstTotal = Math.Round(results.Sum(r => r.GstAmount), 2);
        var grandTotal = Math.Round(taxableTotal + gstTotal, 2);

        return new SaleCalculationResult(
            results,
            Math.Round(subTotal, 2),
            Math.Round(itemDiscountTotal, 2),
            Math.Round(invoiceDiscountAmount, 2),
            taxableTotal,
            gstTotal,
            grandTotal);
    }
}
