using BoutiquePOS.Application.Common;
using BoutiquePOS.Application.Common.Billing;
using BoutiquePOS.Domain.Entities.Billing;
using BoutiquePOS.Domain.Entities.Finance;
using BoutiquePOS.Domain.Entities.Inventory;
using BoutiquePOS.Domain.Entities.Production;
using BoutiquePOS.Domain.Enums;
using BoutiquePOS.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BoutiquePOS.Application.Features.NoshDeskSales.Complete;

public class NoshDeskSale_Complete_Handler
    : IRequestHandler<NoshDeskSale_Complete_Command, Result<NoshDeskSale_Complete_Response>>
{
    private static readonly TimeZoneInfo IstZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");

    private readonly IAppDbContext _context;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUserContext _currentUserContext;
    private readonly IInvoiceNumberGenerator _invoiceNumberGenerator;

    public NoshDeskSale_Complete_Handler(
        IAppDbContext context, ITenantContext tenantContext, ICurrentUserContext currentUserContext,
        IInvoiceNumberGenerator invoiceNumberGenerator)
    {
        _context = context;
        _tenantContext = tenantContext;
        _currentUserContext = currentUserContext;
        _invoiceNumberGenerator = invoiceNumberGenerator;
    }

    public async Task<Result<NoshDeskSale_Complete_Response>> Handle(
        NoshDeskSale_Complete_Command request, CancellationToken cancellationToken)
    {
        var tenantId = _tenantContext.TenantId;

        var terminal = await _context.Terminals
            .FirstOrDefaultAsync(t => t.Id == request.TerminalId && t.TenantId == tenantId, cancellationToken);
        if (terminal is null)
            return Result<NoshDeskSale_Complete_Response>.Failure("Terminal not found.");

        var istNow = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, IstZone);
        var businessDate = DateOnly.FromDateTime(istNow);
        var isPhysicalTerminal = terminal.Type != TerminalType.CentralWarehouse && terminal.Type != TerminalType.Online;

        // Spec §5: "Until the physical terminal is opened, POS should clearly indicate that
        // the selling day has not started." A Central/Online sale doesn't require a cash
        // session (there's no physical till to reconcile).
        TerminalSession? session = null;
        if (isPhysicalTerminal)
        {
            session = await _context.TerminalSessions
                .FirstOrDefaultAsync(s => s.TenantId == tenantId && s.TerminalId == terminal.Id
                                        && s.BusinessDate == businessDate && s.Status == TerminalSessionStatus.Open,
                    cancellationToken);
            if (session is null)
                return Result<NoshDeskSale_Complete_Response>.Failure(
                    $"The selling day has not started at {terminal.Name} — open a terminal session before selling.");
        }

        var productIds = request.Items.Select(i => i.ProductId).Distinct().ToList();
        var products = await _context.Products
            .Where(p => p.TenantId == tenantId && productIds.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id, cancellationToken);

        foreach (var item in request.Items)
        {
            if (!products.TryGetValue(item.ProductId, out var p) || !p.IsActive)
                return Result<NoshDeskSale_Complete_Response>.Failure($"Product {item.ProductId} not found or inactive.");
        }

        // ── Step 1: validate stock availability BEFORE touching anything ────────────
        // Same "fail clean, no partial writes" discipline as ProductionBatch_Create_Handler.
        // Physical terminal: consume from this terminal's StockAllocationLine.QuantityAtTerminal.
        // Central/Online: consume directly from ProductionBatch.QuantityAvailable.
        var insufficient = new List<string>();

        var allocationLinesByProduct = new Dictionary<Guid, List<StockAllocationLine>>();
        var centralBatchesByProduct = new Dictionary<Guid, List<ProductionBatch>>();

        foreach (var productId in productIds)
        {
            var requiredQty = request.Items.Where(i => i.ProductId == productId).Sum(i => i.Quantity);
            var productName = products[productId].Name;

            if (isPhysicalTerminal)
            {
                var lines = await _context.StockAllocationLines
                    .Include(l => l.ProductionBatch)
                    .Include(l => l.StockAllocation)
                    .Where(l => l.TenantId == tenantId && l.StockAllocation.TerminalId == terminal.Id
                             && l.ProductionBatch.ProductId == productId && l.QuantityAtTerminal > 0)
                    .OrderBy(l => l.ProductionBatch.ExpiryDate == null)
                    .ThenBy(l => l.ProductionBatch.ExpiryDate)
                    .ToListAsync(cancellationToken);

                allocationLinesByProduct[productId] = lines;
                var available = lines.Sum(l => l.QuantityAtTerminal);
                if (available < requiredQty)
                    insufficient.Add($"{productName}: needs {requiredQty:0.###} at {terminal.Name}, has {available:0.###}");
            }
            else
            {
                var batches = await _context.ProductionBatches
                    .Where(b => b.TenantId == tenantId && b.ProductId == productId && b.QuantityAvailable > 0)
                    .OrderBy(b => b.ExpiryDate == null)
                    .ThenBy(b => b.ExpiryDate)
                    .ToListAsync(cancellationToken);

                centralBatchesByProduct[productId] = batches;
                var available = batches.Sum(b => b.QuantityAvailable);
                if (available < requiredQty)
                    insufficient.Add($"{productName}: needs {requiredQty:0.###} at Central, has {available:0.###}");
            }
        }

        if (insufficient.Count > 0)
            return Result<NoshDeskSale_Complete_Response>.Failure(
                "Insufficient stock for this sale — nothing was sold, no stock was changed: " + string.Join("; ", insufficient));

        // ── Step 2: everything below only runs once every check above has passed ────
        var sale = new Sale
        {
            TenantId = tenantId,
            CashierUserId = _currentUserContext.UserId,
            SellerUserId = _currentUserContext.UserId,
            CustomerReference = request.CustomerReference?.Trim(),
            TerminalId = terminal.Id,
            SaleMode = request.SaleMode,
            CreditDays = request.SaleMode == SaleMode.Credit ? request.CreditDays : null,
            DueDate = request.SaleMode == SaleMode.Credit ? DateTime.UtcNow.AddDays(request.CreditDays!.Value) : null,
            DeliveryCharge = request.DeliveryCharge,
            ExtraCharge = request.ExtraCharge,
            Status = SaleStatus.Completed
        };
        _context.Sales.Add(sale);

        var ledgerEntries = new List<InventoryLedger>();
        var saleItemResponses = new List<NoshDeskSaleItemResponse>();
        decimal subTotal = 0m, itemDiscountTotal = 0m;

        foreach (var item in request.Items)
        {
            var product = products[item.ProductId];
            var remainingToConsume = item.Quantity;
            decimal lineCostTotal = 0m;
            Guid? primaryBatchId = null;

            var candidateBatches = isPhysicalTerminal
                ? allocationLinesByProduct[item.ProductId].Select(l => (Line: (StockAllocationLine?)l, Batch: l.ProductionBatch)).ToList()
                : centralBatchesByProduct[item.ProductId].Select(b => (Line: (StockAllocationLine?)null, Batch: b)).ToList();

            foreach (var (line, batch) in candidateBatches)
            {
                if (remainingToConsume <= 0) break;

                var availableHere = isPhysicalTerminal ? line!.QuantityAtTerminal : batch.QuantityAvailable;
                var takeHere = Math.Min(availableHere, remainingToConsume);
                if (takeHere <= 0) continue;

                primaryBatchId ??= batch.Id;
                lineCostTotal += takeHere * batch.UnitCostSnapshot;
                remainingToConsume -= takeHere;

                if (isPhysicalTerminal)
                {
                    var before = line!.QuantityAtTerminal;
                    line.QuantitySold += takeHere;
                    line.QuantityAtTerminal -= takeHere;

                    ledgerEntries.Add(new InventoryLedger
                    {
                        TenantId = tenantId,
                        ProductId = item.ProductId,
                        BatchId = batch.Id,
                        TerminalId = terminal.Id,
                        MovementType = MovementType.Sale,
                        ReferenceId = sale.Id,
                        ReferenceType = nameof(Sale),
                        QuantityBefore = (int)Math.Round(before),
                        QuantityChange = -(int)Math.Round(takeHere),
                        QuantityAfter = (int)Math.Round(line.QuantityAtTerminal),
                        Reason = $"Sold at {terminal.Name}" + (item.IsGift ? " (Gift)" : item.IsSample ? " (Sample)" : ""),
                        CreatedByUserId = _currentUserContext.UserId,
                        OccurredAt = DateTime.UtcNow
                    });
                }
                else
                {
                    var before = batch.QuantityAvailable;
                    batch.QuantityAvailable -= takeHere;

                    ledgerEntries.Add(new InventoryLedger
                    {
                        TenantId = tenantId,
                        ProductId = item.ProductId,
                        BatchId = batch.Id,
                        MovementType = MovementType.Sale,
                        ReferenceId = sale.Id,
                        ReferenceType = nameof(Sale),
                        QuantityBefore = (int)Math.Round(before),
                        QuantityChange = -(int)Math.Round(takeHere),
                        QuantityAfter = (int)Math.Round(batch.QuantityAvailable),
                        Reason = "Sold at Central/Online" + (item.IsGift ? " (Gift)" : item.IsSample ? " (Sample)" : ""),
                        CreatedByUserId = _currentUserContext.UserId,
                        OccurredAt = DateTime.UtcNow
                    });
                }
            }

            // Spec §7: Gift/Sample => price becomes zero for the line, but stock still
            // reduces (done above, unconditionally) and cost still attaches to the sale item.
            var isFree = item.IsGift || item.IsSample;
            var grossLine = isFree ? 0m : product.SellingPrice * item.Quantity;
            var lineDiscount = isFree ? 0m : Math.Min(item.LineDiscountAmount, grossLine);
            var lineTotal = grossLine - lineDiscount;

            subTotal += grossLine;
            itemDiscountTotal += lineDiscount;

            var saleItem = new SaleItem
            {
                TenantId = tenantId,
                SaleId = sale.Id,
                ProductId = item.ProductId,
                ProductionBatchId = primaryBatchId,
                Quantity = (int)Math.Round(item.Quantity),
                UnitPrice = isFree ? 0m : product.SellingPrice,
                LineDiscountAmount = lineDiscount,
                GstRate = 0m,
                TaxableAmount = lineTotal,
                GstAmount = 0m,
                LineTotal = lineTotal,
                IsGift = item.IsGift,
                IsSample = item.IsSample,
                CostSnapshot = Math.Round(lineCostTotal, 4)
            };
            _context.SaleItems.Add(saleItem);

            saleItemResponses.Add(new NoshDeskSaleItemResponse
            {
                ProductName = product.Name,
                Quantity = item.Quantity,
                UnitPrice = saleItem.UnitPrice,
                LineDiscountAmount = saleItem.LineDiscountAmount,
                LineTotal = saleItem.LineTotal,
                IsGift = item.IsGift,
                IsSample = item.IsSample,
                CostSnapshot = saleItem.CostSnapshot
            });
        }

        _context.InventoryLedger.AddRange(ledgerEntries);

        var grandTotal = Math.Round(subTotal - itemDiscountTotal + request.DeliveryCharge + request.ExtraCharge, 2);
        sale.SubTotal = subTotal;
        sale.ItemDiscountTotal = itemDiscountTotal;
        sale.TaxableTotal = subTotal - itemDiscountTotal;
        sale.GstTotal = 0m;
        sale.GrandTotal = grandTotal;

        decimal amountPaid = 0m;

        if (request.SaleMode == SaleMode.PaidNow)
        {
            var paymentInputs = request.Payments
                .Select(p => new PaymentValidator.PaymentSplitInput(p.PaymentMode, p.Amount, p.ReferenceNumber))
                .ToList();
            var reconciliationError = PaymentValidator.GetReconciliationError(grandTotal, paymentInputs);
            if (reconciliationError != null)
                return Result<NoshDeskSale_Complete_Response>.Failure(reconciliationError);

            var payment = new Payment { TenantId = tenantId, SaleId = sale.Id, TotalAmount = grandTotal };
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

            amountPaid = grandTotal;

            // Feeds Terminal Session close reconciliation (spec §12): only CASH payments at a
            // physical terminal increase what should physically be in the till.
            if (session is not null)
            {
                var cashAmount = request.Payments.Where(p => p.PaymentMode == PaymentMode.Cash).Sum(p => p.Amount);
                session.CashIn += cashAmount;
            }
        }
        else
        {
            // Credit: no payment now — the full grand total becomes a CreditReceivable.
            _context.CreditReceivables.Add(new CreditReceivable
            {
                TenantId = tenantId,
                SaleId = sale.Id,
                OriginalAmount = grandTotal,
                CollectedAmount = 0m,
                Balance = grandTotal,
                DueDate = sale.DueDate,
                Status = CreditReceivableStatus.Open
            });
        }

        var invoiceNumber = await _invoiceNumberGenerator.GenerateNextInvoiceNumberAsync(cancellationToken);
        var invoice = new Invoice
        {
            TenantId = tenantId,
            SaleId = sale.Id,
            InvoiceNumber = invoiceNumber,
            InvoiceDate = businessDate,
            GrandTotal = grandTotal
        };
        _context.Invoices.Add(invoice);

        // Explicit transaction — same defense-in-depth used for ProductionBatch creation,
        // since this is the other Day 2/3 operation the spec calls out as needing atomicity.
        await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }

        return Result<NoshDeskSale_Complete_Response>.Success(new NoshDeskSale_Complete_Response
        {
            SaleId = sale.Id,
            InvoiceNumber = invoiceNumber,
            InvoiceDate = invoice.InvoiceDate.ToDateTime(TimeOnly.MinValue),
            TerminalName = terminal.Name,
            SaleMode = sale.SaleMode.ToString(),
            Items = saleItemResponses,
            SubTotal = subTotal,
            ItemDiscountTotal = itemDiscountTotal,
            DeliveryCharge = request.DeliveryCharge,
            ExtraCharge = request.ExtraCharge,
            GrandTotal = grandTotal,
            AmountPaid = amountPaid,
            AmountOutstanding = grandTotal - amountPaid,
            CreditDueDate = sale.DueDate
        });
    }
}
