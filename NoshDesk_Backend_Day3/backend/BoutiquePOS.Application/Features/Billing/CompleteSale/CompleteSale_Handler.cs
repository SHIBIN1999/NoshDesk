using BoutiquePOS.Application.Common;
using BoutiquePOS.Application.Common.Billing;
using BoutiquePOS.Domain.Entities.Billing;
using BoutiquePOS.Domain.Entities.Inventory;
using BoutiquePOS.Domain.Enums;
using BoutiquePOS.Domain.Interfaces;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BoutiquePOS.Application.Features.Billing.CompleteSale;

// ── Request shapes ───────────────────────────────────────────────────────────
public class CompleteSaleLineInput
{
    public Guid ProductVariantId { get; set; }
    public int Quantity { get; set; }
    public DiscountType? LineDiscountType { get; set; }
    public decimal? LineDiscountValue { get; set; }
}

public class CompleteSalePaymentInput
{
    public PaymentMode PaymentMode { get; set; }
    public decimal Amount { get; set; }
    public string? ReferenceNumber { get; set; }
}

public class CompleteSale_Command : IRequest<Result<CompleteSale_Response>>
{
    /// <summary>Phase 4 — optional link to a Customer profile. Null = walk-in customer.</summary>
    public Guid? CustomerId { get; set; }

    /// <summary>Retained from Phase 3 for walk-in free-text reference.</summary>
    public string? CustomerReference { get; set; }

    public List<CompleteSaleLineInput> Items { get; set; } = new();
    public DiscountType? InvoiceDiscountType { get; set; }
    public decimal? InvoiceDiscountValue { get; set; }
    public List<CompleteSalePaymentInput> Payments { get; set; } = new();
}

// ── Response shapes ──────────────────────────────────────────────────────────
public class CompleteSaleItemResponse
{
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineDiscountAmount { get; set; }
    public decimal TaxableAmount { get; set; }
    public decimal GstRate { get; set; }
    public decimal GstAmount { get; set; }
    public decimal LineTotal { get; set; }
}

public class CompleteSalePaymentResponse
{
    public PaymentMode PaymentMode { get; set; }
    public decimal Amount { get; set; }
    public string? ReferenceNumber { get; set; }
}

public class CompleteSale_Response
{
    public Guid SaleId { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public DateTime InvoiceDate { get; set; }
    public Guid? CustomerId { get; set; }
    public string? CustomerName { get; set; }
    public List<CompleteSaleItemResponse> Items { get; set; } = new();
    public decimal SubTotal { get; set; }
    public decimal ItemDiscountTotal { get; set; }
    public decimal InvoiceDiscountAmount { get; set; }
    public decimal TaxableTotal { get; set; }
    public decimal GstTotal { get; set; }
    public decimal GrandTotal { get; set; }
    public List<CompleteSalePaymentResponse> Payments { get; set; } = new();
}

// ── Validator ────────────────────────────────────────────────────────────────
public class CompleteSale_Validator : AbstractValidator<CompleteSale_Command>
{
    public CompleteSale_Validator()
    {
        RuleFor(x => x.Items).NotEmpty().WithMessage("At least one item is required.");
        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.Quantity).GreaterThan(0).WithMessage("Quantity must be greater than zero.");
        });
        RuleFor(x => x.Payments).NotEmpty().WithMessage("At least one payment is required.");
        RuleFor(x => x.CustomerReference)
            .MaximumLength(200).WithMessage("Customer reference must not exceed 200 characters.")
            .When(x => x.CustomerReference != null);
    }
}

// ── Handler ───────────────────────────────────────────────────────────────────
public class CompleteSale_Handler : IRequestHandler<CompleteSale_Command, Result<CompleteSale_Response>>
{
    private readonly IAppDbContext _context;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUserContext _currentUserContext;
    private readonly IInvoiceNumberGenerator _invoiceNumberGenerator;

    // IST timezone — used for invoice date so dashboard Today's Sales matches India date
    private static readonly TimeZoneInfo IstZone =
        TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");

    public CompleteSale_Handler(
        IAppDbContext context,
        ITenantContext tenantContext,
        ICurrentUserContext currentUserContext,
        IInvoiceNumberGenerator invoiceNumberGenerator)
    {
        _context = context;
        _tenantContext = tenantContext;
        _currentUserContext = currentUserContext;
        _invoiceNumberGenerator = invoiceNumberGenerator;
    }

    public async Task<Result<CompleteSale_Response>> Handle(
        CompleteSale_Command request,
        CancellationToken cancellationToken)
    {
        var tenantId = _tenantContext.TenantId;

        // Phase 4 — validate CustomerId if provided
        Domain.Entities.Customer.Customer? customer = null;
        if (request.CustomerId.HasValue)
        {
            customer = await _context.Customers
                .FirstOrDefaultAsync(c => c.Id == request.CustomerId.Value
                                       && c.TenantId == tenantId
                                       && c.IsActive,
                                     cancellationToken);

            if (customer is null)
                return Result<CompleteSale_Response>.Failure(
                    "Selected customer not found or does not belong to this store.");
        }

        // 1. Load all requested variants (with Product for GstRate, InventoryStock for availability)
        var variantIds = request.Items.Select(i => i.ProductVariantId).Distinct().ToList();

        var variants = await _context.ProductVariants
            .Include(v => v.Product)
            .Include(v => v.InventoryStock)
            .Where(v => v.TenantId == tenantId && variantIds.Contains(v.Id))
            .ToListAsync(cancellationToken);

        var variantMap = variants.ToDictionary(v => v.Id);

        foreach (var item in request.Items)
        {
            if (!variantMap.TryGetValue(item.ProductVariantId, out var variant) || !variant.IsActive || !variant.Product.IsActive)
                return Result<CompleteSale_Response>.Failure(
                    $"Product variant {item.ProductVariantId} not found or is inactive.");

            var available = variant.InventoryStock?.QuantityOnHand ?? 0;
            if (available < item.Quantity)
                return Result<CompleteSale_Response>.Failure(
                    $"Insufficient stock for {variant.Product.Name} ({variant.Sku}): requested {item.Quantity}, only {available} available.");
        }

        // 2. Run the same calculation engine used for the live cart preview
        var calcLines = request.Items.Select(i =>
        {
            var v = variantMap[i.ProductVariantId];
            return new SaleCalculator.SaleLineCalcInput(
                v.Id, i.Quantity, v.SellingPrice, v.Product.GstRate, i.LineDiscountType, i.LineDiscountValue);
        }).ToList();

        var calc = SaleCalculator.CalculateSale(calcLines, request.InvoiceDiscountType, request.InvoiceDiscountValue);

        // 3. Validate payment reconciliation
        var paymentInputs = request.Payments
            .Select(p => new PaymentValidator.PaymentSplitInput(p.PaymentMode, p.Amount, p.ReferenceNumber))
            .ToList();

        var reconciliationError = PaymentValidator.GetReconciliationError(calc.GrandTotal, paymentInputs);
        if (reconciliationError != null)
            return Result<CompleteSale_Response>.Failure(reconciliationError);

        // 4. Build the Sale + SaleItems
        var sale = new Sale
        {
            TenantId = tenantId,
            CashierUserId = _currentUserContext.UserId,
            SellerUserId = _currentUserContext.UserId, // NoshDesk Day 1: kept in sync with CashierUserId
            CustomerId = request.CustomerId,
            CustomerReference = request.CustomerReference?.Trim(),
            SubTotal = calc.SubTotal,
            ItemDiscountTotal = calc.ItemDiscountTotal,
            InvoiceDiscountType = request.InvoiceDiscountType,
            InvoiceDiscountValue = request.InvoiceDiscountValue,
            InvoiceDiscountAmount = calc.InvoiceDiscountAmount,
            TaxableTotal = calc.TaxableTotal,
            GstTotal = calc.GstTotal,
            GrandTotal = calc.GrandTotal
        };
        _context.Sales.Add(sale);

        var saleItems = new List<SaleItem>();
        foreach (var line in calc.Lines)
        {
            var requestItem = request.Items.First(i => i.ProductVariantId == line.ProductVariantId);
            var saleItem = new SaleItem
            {
                TenantId = tenantId,
                SaleId = sale.Id,
                ProductVariantId = line.ProductVariantId,
                Quantity = requestItem.Quantity,
                UnitPrice = variantMap[line.ProductVariantId].SellingPrice,
                LineDiscountType = requestItem.LineDiscountType,
                LineDiscountValue = requestItem.LineDiscountValue,
                LineDiscountAmount = line.LineDiscountAmount,
                GstRate = line.GstRate,
                TaxableAmount = line.TaxableAmount,
                GstAmount = line.GstAmount,
                LineTotal = line.LineTotal
            };
            saleItems.Add(saleItem);
            _context.SaleItems.Add(saleItem);
        }

        // 5. Payment + PaymentSplits
        var payment = new Payment
        {
            TenantId = tenantId,
            SaleId = sale.Id,
            TotalAmount = calc.GrandTotal
        };
        _context.Payments.Add(payment);

        foreach (var p in request.Payments)
        {
            _context.PaymentSplits.Add(new PaymentSplit
            {
                TenantId = tenantId,
                PaymentId = payment.Id,
                PaymentMode = p.PaymentMode,
                Amount = p.Amount,
                ReferenceNumber = p.ReferenceNumber?.Trim()
            });
        }

        // 6. Invoice — use IST date so dashboard Today's Sales matches India date
        var invoiceNumber = await _invoiceNumberGenerator.GenerateNextInvoiceNumberAsync(cancellationToken);
        var istNow = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, IstZone);
        var invoice = new Invoice
        {
            TenantId = tenantId,
            SaleId = sale.Id,
            InvoiceNumber = invoiceNumber,
            InvoiceDate = DateOnly.FromDateTime(istNow),  // ← IST date, not UTC
            GrandTotal = calc.GrandTotal
        };
        _context.Invoices.Add(invoice);

        // 7. Inventory synchronization — deduct stock and write the ledger
        foreach (var saleItem in saleItems)
        {
            var variant = variantMap[saleItem.ProductVariantId!.Value];
            var inventoryStock = variant.InventoryStock!;

            var quantityBefore = inventoryStock.QuantityOnHand;
            inventoryStock.QuantityOnHand -= saleItem.Quantity;
            inventoryStock.LastUpdatedAt = DateTime.UtcNow;
            inventoryStock.UpdatedAt = DateTime.UtcNow;

            var ledgerEntry = new InventoryLedger
            {
                TenantId = tenantId,
                ProductVariantId = saleItem.ProductVariantId!.Value,
                MovementType = MovementType.Sale,
                ReferenceId = sale.Id,
                QuantityBefore = quantityBefore,
                QuantityChange = -saleItem.Quantity,
                QuantityAfter = inventoryStock.QuantityOnHand,
                Reason = $"Sale — {saleItem.Quantity} units sold (Invoice {invoiceNumber})",
                CreatedByUserId = _currentUserContext.UserId,
                OccurredAt = DateTime.UtcNow
            };
            _context.InventoryLedger.Add(ledgerEntry);

            _context.SalesInventoryMovements.Add(new SalesInventoryMovement
            {
                TenantId = tenantId,
                SaleId = sale.Id,
                SaleItemId = saleItem.Id,
                ProductVariantId = saleItem.ProductVariantId!.Value,
                QuantityDeducted = saleItem.Quantity,
                InventoryLedgerId = ledgerEntry.Id
            });
        }

        // 8. One single SaveChangesAsync — atomic commit
        await _context.SaveChangesAsync(cancellationToken);

        // 9. Build response
        return Result<CompleteSale_Response>.Success(new CompleteSale_Response
        {
            SaleId = sale.Id,
            InvoiceNumber = invoiceNumber,
            InvoiceDate = invoice.InvoiceDate.ToDateTime(TimeOnly.MinValue),
            CustomerId = request.CustomerId,
            CustomerName = customer?.Name,
            Items = saleItems.Select(si => new CompleteSaleItemResponse
            {
                ProductName = variantMap[si.ProductVariantId!.Value].Product.Name,
                Sku = variantMap[si.ProductVariantId!.Value].Sku,
                Quantity = si.Quantity,
                UnitPrice = si.UnitPrice,
                LineDiscountAmount = si.LineDiscountAmount,
                TaxableAmount = si.TaxableAmount,
                GstRate = si.GstRate,
                GstAmount = si.GstAmount,
                LineTotal = si.LineTotal
            }).ToList(),
            SubTotal = calc.SubTotal,
            ItemDiscountTotal = calc.ItemDiscountTotal,
            InvoiceDiscountAmount = calc.InvoiceDiscountAmount,
            TaxableTotal = calc.TaxableTotal,
            GstTotal = calc.GstTotal,
            GrandTotal = calc.GrandTotal,
            Payments = request.Payments.Select(p => new CompleteSalePaymentResponse
            {
                PaymentMode = p.PaymentMode,
                Amount = p.Amount,
                ReferenceNumber = p.ReferenceNumber
            }).ToList()
        });
    }
}
