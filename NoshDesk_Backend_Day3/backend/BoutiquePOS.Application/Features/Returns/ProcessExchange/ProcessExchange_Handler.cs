using BoutiquePOS.Application.Common;
using BoutiquePOS.Application.Features.Returns.ProcessReturn;
using BoutiquePOS.Domain.Entities.Inventory;
using BoutiquePOS.Domain.Entities.Returns;
using BoutiquePOS.Domain.Enums;
using BoutiquePOS.Domain.Interfaces;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BoutiquePOS.Application.Features.Returns.ProcessExchange;

// ── Input shape ───────────────────────────────────────────────────────────────

public class ProcessExchange_Command : IRequest<Result<ProcessExchange_Response>>
{
    public Guid OriginalSaleId { get; set; }

    /// <summary>Items from the original sale being returned as part of this exchange.</summary>
    public List<ReturnItemInput> ReturnItems { get; set; } = new();

    /// <summary>The replacement product variant the customer is receiving.</summary>
    public Guid ReplacementProductVariantId { get; set; }
    public int ReplacementQuantity { get; set; }

    public string ReturnReason { get; set; } = string.Empty;
    public string? Notes { get; set; }
}

// ── Response shape ────────────────────────────────────────────────────────────

public class ProcessExchange_Response
{
    public Guid SaleReturnId { get; set; }
    public Guid ExchangeTransactionId { get; set; }
    public Guid OriginalSaleId { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public DateTime ReturnDate { get; set; }
    public ReturnStatus Status { get; set; }

    public decimal ReturnedItemsValue { get; set; }
    public decimal ReplacementItemValue { get; set; }

    /// <summary>
    /// Positive = customer owes more. Negative = store owes customer.
    /// </summary>
    public decimal DifferenceAmount { get; set; }

    public string ReplacementSku { get; set; } = string.Empty;
    public string ReplacementProductName { get; set; } = string.Empty;
    public int ReplacementQuantity { get; set; }
    public decimal ReplacementUnitPrice { get; set; }

    public List<ProcessReturn_ItemResponse> ReturnedItems { get; set; } = new();
}

// ── Validator ─────────────────────────────────────────────────────────────────

public class ProcessExchange_Validator : AbstractValidator<ProcessExchange_Command>
{
    public ProcessExchange_Validator()
    {
        RuleFor(x => x.OriginalSaleId).NotEmpty();
        RuleFor(x => x.ReturnItems).NotEmpty().WithMessage("At least one item must be returned in an exchange.");
        RuleForEach(x => x.ReturnItems).ChildRules(item =>
        {
            item.RuleFor(i => i.SaleItemId).NotEmpty();
            item.RuleFor(i => i.ReturnQuantity).GreaterThan(0);
        });
        RuleFor(x => x.ReplacementProductVariantId).NotEmpty().WithMessage("Replacement product variant is required.");
        RuleFor(x => x.ReplacementQuantity).GreaterThan(0).WithMessage("Replacement quantity must be greater than zero.");
        RuleFor(x => x.ReturnReason).NotEmpty().MaximumLength(500);
        RuleFor(x => x.Notes).MaximumLength(1000).When(x => x.Notes != null);
    }
}

// ── Handler ───────────────────────────────────────────────────────────────────

public class ProcessExchange_Handler : IRequestHandler<ProcessExchange_Command, Result<ProcessExchange_Response>>
{
    private readonly IAppDbContext _context;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUserContext _currentUserContext;

    public ProcessExchange_Handler(
        IAppDbContext context,
        ITenantContext tenantContext,
        ICurrentUserContext currentUserContext)
    {
        _context = context;
        _tenantContext = tenantContext;
        _currentUserContext = currentUserContext;
    }

    public async Task<Result<ProcessExchange_Response>> Handle(
        ProcessExchange_Command request,
        CancellationToken cancellationToken)
    {
        var tenantId = _tenantContext.TenantId;
        var userId   = _currentUserContext.UserId;

        // 1. Load original sale
        var sale = await _context.Sales
            .Include(s => s.Items)
                .ThenInclude(i => i.ProductVariant)
                    .ThenInclude(v => v.Product)
            .Include(s => s.Invoice)
            .FirstOrDefaultAsync(s => s.Id == request.OriginalSaleId
                                   && s.TenantId == tenantId,
                                 cancellationToken);

        if (sale is null)
            return Result<ProcessExchange_Response>.Failure("Sale not found or does not belong to this store.");

        // 2. Load replacement variant with stock
        var replacementVariant = await _context.ProductVariants
            .Include(v => v.Product)
            .Include(v => v.InventoryStock)
            .FirstOrDefaultAsync(v => v.Id == request.ReplacementProductVariantId
                                   && v.TenantId == tenantId
                                   && v.IsActive,
                                 cancellationToken);

        if (replacementVariant is null)
            return Result<ProcessExchange_Response>.Failure("Replacement product variant not found or is inactive.");

        // 3. Validate replacement stock availability
        var replacementAvailable = replacementVariant.InventoryStock?.QuantityOnHand ?? 0;
        if (replacementAvailable < request.ReplacementQuantity)
            return Result<ProcessExchange_Response>.Failure(
                $"Insufficient stock for replacement item {replacementVariant.Sku}. " +
                $"Available: {replacementAvailable}, requested: {request.ReplacementQuantity}.");

        // 4. Validate return items (same logic as ProcessReturn)
        var existingReturnItems = await _context.SaleReturnItems
            .Where(ri => ri.TenantId == tenantId
                      && sale.Items.Select(i => i.Id).Contains(ri.OriginalSaleItemId))
            .GroupBy(ri => ri.OriginalSaleItemId)
            .Select(g => new { SaleItemId = g.Key, AlreadyReturned = g.Sum(ri => ri.ReturnQuantity) })
            .ToListAsync(cancellationToken);

        var alreadyReturnedMap = existingReturnItems.ToDictionary(x => x.SaleItemId, x => x.AlreadyReturned);
        var saleItemMap        = sale.Items.ToDictionary(i => i.Id);

        foreach (var requestItem in request.ReturnItems)
        {
            if (!saleItemMap.TryGetValue(requestItem.SaleItemId, out var saleItem))
                return Result<ProcessExchange_Response>.Failure(
                    $"Sale item {requestItem.SaleItemId} does not belong to this invoice.");

            var returnableQty = saleItem.Quantity - alreadyReturnedMap.GetValueOrDefault(requestItem.SaleItemId, 0);
            if (requestItem.ReturnQuantity > returnableQty)
                return Result<ProcessExchange_Response>.Failure(
                    $"Cannot return {requestItem.ReturnQuantity} units of {saleItem.ProductVariant.Sku}. " +
                    $"Maximum returnable quantity is {returnableQty}.");
        }

        // 5. Calculate values and difference
        var returnedValue    = request.ReturnItems.Sum(ri => ri.ReturnQuantity * saleItemMap[ri.SaleItemId].UnitPrice);
        var replacementValue = request.ReplacementQuantity * replacementVariant.SellingPrice;
        var differenceAmount = replacementValue - returnedValue; // positive = customer pays more

        // 6. Create SaleReturn header
        var saleReturn = new SaleReturn
        {
            TenantId              = tenantId,
            OriginalSaleId        = request.OriginalSaleId,
            ReturnDate            = DateTime.UtcNow,
            ReturnReason          = request.ReturnReason.Trim(),
            Status                = ReturnStatus.Approved, // Exchange is auto-approved
            TotalRefundableAmount = returnedValue,
            ProcessedByUserId     = userId,
            Notes                 = request.Notes?.Trim()
        };
        _context.SaleReturns.Add(saleReturn);

        var returnItemResponses = new List<ProcessReturn_ItemResponse>();

        // 7. Process each returned item — reverse stock, write ledger
        foreach (var requestItem in request.ReturnItems)
        {
            var saleItem  = saleItemMap[requestItem.SaleItemId];
            var lineTotal = requestItem.ReturnQuantity * saleItem.UnitPrice;

            _context.SaleReturnItems.Add(new SaleReturnItem
            {
                TenantId           = tenantId,
                SaleReturnId       = saleReturn.Id,
                OriginalSaleItemId = requestItem.SaleItemId,
                ProductVariantId   = saleItem.ProductVariantId!.Value,
                ReturnQuantity     = requestItem.ReturnQuantity,
                UnitPrice          = saleItem.UnitPrice,
                LineTotal          = lineTotal
            });

            // Increment returned item stock
            var returnStock = await _context.InventoryStocks
                .FirstOrDefaultAsync(s => s.TenantId == tenantId
                                       && s.ProductVariantId == saleItem.ProductVariantId!.Value,
                                     cancellationToken);

            int returnQtyBefore;
            if (returnStock is null)
            {
                returnQtyBefore = 0;
                returnStock = new InventoryStock
                {
                    TenantId = tenantId, ProductVariantId = saleItem.ProductVariantId!.Value,
                    QuantityOnHand = requestItem.ReturnQuantity, LastUpdatedAt = DateTime.UtcNow
                };
                _context.InventoryStocks.Add(returnStock);
            }
            else
            {
                returnQtyBefore               = returnStock.QuantityOnHand;
                returnStock.QuantityOnHand   += requestItem.ReturnQuantity;
                returnStock.LastUpdatedAt     = DateTime.UtcNow;
                returnStock.UpdatedAt         = DateTime.UtcNow;
            }

            var returnLedgerEntry = new InventoryLedger
            {
                TenantId = tenantId, ProductVariantId = saleItem.ProductVariantId!.Value,
                MovementType = MovementType.SaleReturn, ReferenceId = saleReturn.Id,
                QuantityBefore = returnQtyBefore, QuantityChange = requestItem.ReturnQuantity,
                QuantityAfter = returnStock.QuantityOnHand,
                Reason = $"Exchange return — {requestItem.ReturnQuantity} units (Invoice {sale.Invoice?.InvoiceNumber})",
                CreatedByUserId = userId, OccurredAt = DateTime.UtcNow
            };
            _context.InventoryLedger.Add(returnLedgerEntry);

            _context.ReturnLedger.Add(new ReturnLedger
            {
                TenantId = tenantId, SaleReturnId = saleReturn.Id, OriginalSaleId = request.OriginalSaleId,
                ProductVariantId = saleItem.ProductVariantId!.Value, ReturnQuantity = requestItem.ReturnQuantity,
                UnitPrice = saleItem.UnitPrice, LineRefundAmount = lineTotal,
                ReturnReason = request.ReturnReason.Trim(), InventoryLedgerId = returnLedgerEntry.Id,
                MovementType = MovementType.SaleReturn, ProcessedByUserId = userId, OccurredAt = DateTime.UtcNow
            });

            returnItemResponses.Add(new ProcessReturn_ItemResponse
            {
                SaleReturnItemId = Guid.NewGuid(), ProductVariantId = saleItem.ProductVariantId!.Value,
                ProductName = saleItem.ProductVariant.Product.Name, Sku = saleItem.ProductVariant.Sku,
                ReturnQuantity = requestItem.ReturnQuantity, UnitPrice = saleItem.UnitPrice, LineTotal = lineTotal
            });
        }

        // 8. Decrement replacement item stock
        var repStock     = replacementVariant.InventoryStock!;
        var repQtyBefore = repStock.QuantityOnHand;
        repStock.QuantityOnHand  -= request.ReplacementQuantity;
        repStock.LastUpdatedAt    = DateTime.UtcNow;
        repStock.UpdatedAt        = DateTime.UtcNow;

        var repLedgerEntry = new InventoryLedger
        {
            TenantId = tenantId, ProductVariantId = request.ReplacementProductVariantId,
            MovementType = MovementType.Exchange, ReferenceId = saleReturn.Id,
            QuantityBefore = repQtyBefore, QuantityChange = -request.ReplacementQuantity,
            QuantityAfter = repStock.QuantityOnHand,
            Reason = $"Exchange issue — {request.ReplacementQuantity} units issued (Invoice {sale.Invoice?.InvoiceNumber})",
            CreatedByUserId = userId, OccurredAt = DateTime.UtcNow
        };
        _context.InventoryLedger.Add(repLedgerEntry);

        _context.ReturnLedger.Add(new ReturnLedger
        {
            TenantId = tenantId, SaleReturnId = saleReturn.Id, OriginalSaleId = request.OriginalSaleId,
            ProductVariantId = request.ReplacementProductVariantId,
            ReturnQuantity = request.ReplacementQuantity,
            UnitPrice = replacementVariant.SellingPrice,
            LineRefundAmount = -replacementValue, // outgoing stock is a negative refund
            ReturnReason = $"Exchange issue: {request.ReturnReason.Trim()}",
            InventoryLedgerId = repLedgerEntry.Id,
            MovementType = MovementType.Exchange, ProcessedByUserId = userId, OccurredAt = DateTime.UtcNow
        });

        // 9. Create ExchangeTransaction record
        var exchangeTx = new ExchangeTransaction
        {
            TenantId = tenantId, SaleReturnId = saleReturn.Id,
            ReplacementProductVariantId = request.ReplacementProductVariantId,
            ReplacementQuantity = request.ReplacementQuantity,
            ReplacementUnitPrice = replacementVariant.SellingPrice,
            DifferenceAmount = differenceAmount,
            ProcessedByUserId = userId
        };
        _context.ExchangeTransactions.Add(exchangeTx);

        // 10. Single atomic commit
        await _context.SaveChangesAsync(cancellationToken);

        return Result<ProcessExchange_Response>.Success(new ProcessExchange_Response
        {
            SaleReturnId          = saleReturn.Id,
            ExchangeTransactionId = exchangeTx.Id,
            OriginalSaleId        = request.OriginalSaleId,
            InvoiceNumber         = sale.Invoice?.InvoiceNumber ?? string.Empty,
            ReturnDate            = saleReturn.ReturnDate,
            Status                = saleReturn.Status,
            ReturnedItemsValue    = returnedValue,
            ReplacementItemValue  = replacementValue,
            DifferenceAmount      = differenceAmount,
            ReplacementSku           = replacementVariant.Sku,
            ReplacementProductName   = replacementVariant.Product.Name,
            ReplacementQuantity      = request.ReplacementQuantity,
            ReplacementUnitPrice     = replacementVariant.SellingPrice,
            ReturnedItems            = returnItemResponses
        });
    }
}
