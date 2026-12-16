using BoutiquePOS.Domain.Enums;

namespace BoutiquePOS.Application.Common.Billing;

/// <summary>
/// Pure validation logic for payment reconciliation. No database access, no MediatR —
/// used directly inside CompleteSale_Validator in Module 3.7, and also usable by the
/// frontend's mirrored TypeScript version for an instant UX check before submission.
/// The server-side check here is the one that's ever authoritative.
/// </summary>
public static class PaymentValidator
{
    public record PaymentSplitInput(PaymentMode PaymentMode, decimal Amount, string? ReferenceNumber);

    /// <summary>
    /// True if the sum of all payment splits matches the grand total, within a
    /// small tolerance (1 paisa) to absorb rounding noise from decimal math.
    /// </summary>
    public static bool IsReconciled(decimal grandTotal, List<PaymentSplitInput> splits, decimal tolerance = 0.01m)
    {
        var sum = splits.Sum(s => s.Amount);
        return Math.Abs(sum - grandTotal) <= tolerance;
    }

    /// <summary>
    /// Returns a human-readable reason the payment doesn't reconcile, or null if it does.
    /// Used to surface a clear validation error instead of a generic failure.
    /// </summary>
    public static string? GetReconciliationError(decimal grandTotal, List<PaymentSplitInput> splits)
    {
        if (splits.Count == 0)
            return "At least one payment is required.";

        if (splits.Any(s => s.Amount <= 0))
            return "Each payment split must be a positive amount.";

        var sum = splits.Sum(s => s.Amount);
        var diff = sum - grandTotal;

        if (diff > 0.01m)
            return $"Payment total (₹{sum:F2}) exceeds the grand total (₹{grandTotal:F2}) by ₹{diff:F2}.";

        if (diff < -0.01m)
            return $"Payment total (₹{sum:F2}) is short of the grand total (₹{grandTotal:F2}) by ₹{Math.Abs(diff):F2}.";

        return null;
    }
}
