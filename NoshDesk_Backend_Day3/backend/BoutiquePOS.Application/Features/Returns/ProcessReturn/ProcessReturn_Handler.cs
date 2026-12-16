using BoutiquePOS.Application.Common;
using BoutiquePOS.Domain.Entities.Inventory;
using BoutiquePOS.Domain.Entities.Returns;
using BoutiquePOS.Domain.Enums;
using BoutiquePOS.Domain.Interfaces;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BoutiquePOS.Application.Features.Returns.ProcessReturn;

// ── Input shapes ──────────────────────────────────────────────────────────────

public class ReturnItemInput
{
    public Guid SaleItemId { get; set; }
    public int ReturnQuantity { get; set; }
}

public class ProcessReturn_Command : IRequest<Result<ProcessReturn_Response>>
{
    public Guid OriginalSaleId { get; set; }
    public List<ReturnItemInput> Items { get; set; } = new();
    public string ReturnReason { get; set; } = string.Empty;
    public string? Notes { get; set; }
}

// ── Response shape ────────────────────────────────────────────────────────────

public class ProcessReturn_ItemResponse
{
    public Guid SaleReturnItemId { get; set; }
    public Guid ProductVariantId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public int ReturnQuantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineTotal { get; set; }
}

public class ProcessReturn_Response
{
    public Guid SaleReturnId { get; set; }
    public Guid OriginalSaleId { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public DateTime ReturnDate { get; set; }
    public ReturnStatus Status { get; set; }
    public decimal TotalRefundableAmount { get; set; }
    public string ReturnReason { get; set; } = string.Empty;
    public List<ProcessReturn_ItemResponse> Items { get; set; } = new();
}

// ── Validator ─────────────────────────────────────────────────────────────────

public class ProcessReturn_Validator : AbstractValidator<ProcessReturn_Command>
{
    public ProcessReturn_Validator()
    {
        RuleFor(x => x.OriginalSaleId).NotEmpty().WithMessage("Original sale ID is required.");
        RuleFor(x => x.ReturnReason).NotEmpty().MaximumLength(500).WithMessage("Return reason is required.");
        RuleFor(x => x.Notes).MaximumLength(1000).When(x => x.Notes != null);
        RuleFor(x => x.Items).NotEmpty().WithMessage("At least one item is required for a return.");
        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.SaleItemId).NotEmpty();
            item.RuleFor(i => i.ReturnQuantity).GreaterThan(0).WithMessage("Return quantity must be greater than zero.");
        });
    }
}

// ── Handler ───────────────────────────────────────────────────────────────────

public class ProcessReturn_Handler : IRequestHandler<ProcessReturn_Command, Result<ProcessReturn_Response>>
{
    private readonly IAppDbContext _context;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUserContext _currentUserContext;

    public ProcessReturn_Handler(
        IAppDbContext context,
        ITenantContext tenantContext,
        ICurrentUserContext currentUserContext)
    {
        _context = context;
        _tenantContext = tenantContext;
        _currentUserContext = currentUserContext;
    }

    public async Task<Result<ProcessReturn_Response>> Handle(
        ProcessReturn_Command request,
        CancellationToken cancellationToken)
    {
        var tenantId = _tenantContext.TenantId;
        var userId   = _currentUserContext.UserId;

        // 1. Load the original sale with its invoice and items (tenant-scoped)
        var sale = await _context.Sales
            .Include(s => s.Items)
                .ThenInclude(i => i.ProductVariant)
                    .ThenInclude(v => v.Product)
            .Include(s => s.Invoice)
            .FirstOrDefaultAsync(s => s.Id == request.OriginalSaleId
                                   && s.TenantId == tenantId,
                                 cancellationToken);

        if (sale is null)
            return Result<ProcessReturn_Response>.Failure("Sale not found or does not belong to this store.");

        // 2. Load all previously returned quantities for this sale
        var existingReturnItems = await _context.SaleReturnItems
            .Where(ri => ri.TenantId == tenantId
                      && sale.Items.Select(i => i.Id).Contains(ri.OriginalSaleItemId))
            .GroupBy(ri => ri.OriginalSaleItemId)
            .Select(g => new { SaleItemId = g.Key, AlreadyReturned = g.Sum(ri => ri.ReturnQuantity) })
            .ToListAsync(cancellationToken);

        var alreadyReturnedMap = existingReturnItems.ToDictionary(x => x.SaleItemId, x => x.AlreadyReturned);

        // 3. Build a lookup of original sale items
        var saleItemMap = sale.Items.ToDictionary(i => i.Id);

        // 4. Validate each requested return line
        foreach (var requestItem in request.Items)
        {
            if (!saleItemMap.TryGetValue(requestItem.SaleItemId, out var saleItem))
                return Result<ProcessReturn_Response>.Failure(
                    $"Sale item {requestItem.SaleItemId} does not belong to this invoice.");

            var alreadyReturned = alreadyReturnedMap.GetValueOrDefault(requestItem.SaleItemId, 0);
            var returnableQty   = saleItem.Quantity - alreadyReturned;

            if (requestItem.ReturnQuantity > returnableQty)
                return Result<ProcessReturn_Response>.Failure(
                    $"Cannot return {requestItem.ReturnQuantity} units of {saleItem.ProductVariant.Sku}. " +
                    $"Maximum returnable quantity is {returnableQty}.");
        }

        // 5. Create SaleReturn header
        var totalRefundable = request.Items.Sum(ri =>
        {
            var saleItem = saleItemMap[ri.SaleItemId];
            return ri.ReturnQuantity * saleItem.UnitPrice;
        });

        var saleReturn = new SaleReturn
        {
            TenantId             = tenantId,
            OriginalSaleId       = request.OriginalSaleId,
            ReturnDate           = DateTime.UtcNow,
            ReturnReason         = request.ReturnReason.Trim(),
            Status               = ReturnStatus.Pending,
            TotalRefundableAmount = totalRefundable,
            ProcessedByUserId    = userId,
            Notes                = request.Notes?.Trim()
        };
        _context.SaleReturns.Add(saleReturn);

        // 6. Create SaleReturnItems + inventory reversal for each line
        var returnItemResponses = new List<ProcessReturn_ItemResponse>();

        foreach (var requestItem in request.Items)
        {
            var saleItem  = saleItemMap[requestItem.SaleItemId];
            var lineTotal = requestItem.ReturnQuantity * saleItem.UnitPrice;

            var returnItem = new SaleReturnItem
            {
                TenantId           = tenantId,
                SaleReturnId       = saleReturn.Id,
                OriginalSaleItemId = requestItem.SaleItemId,
                ProductVariantId   = saleItem.ProductVariantId!.Value,
                ReturnQuantity     = requestItem.ReturnQuantity,
                UnitPrice          = saleItem.UnitPrice,
                LineTotal          = lineTotal
            };
            _context.SaleReturnItems.Add(returnItem);

            // 7. Reverse inventory: increment stock
            var inventoryStock = await _context.InventoryStocks
                .FirstOrDefaultAsync(s => s.TenantId == tenantId
                                       && s.ProductVariantId == saleItem.ProductVariantId!.Value,
                                     cancellationToken);

            int quantityBefore;

            if (inventoryStock is null)
            {
                // Edge case: stock row was never created (shouldn't happen in normal flow, but be safe)
                quantityBefore = 0;
                inventoryStock = new InventoryStock
                {
                    TenantId         = tenantId,
                    ProductVariantId = saleItem.ProductVariantId!.Value,
                    QuantityOnHand   = requestItem.ReturnQuantity,
                    LastUpdatedAt    = DateTime.UtcNow
                };
                _context.InventoryStocks.Add(inventoryStock);
            }
            else
            {
                quantityBefore                  = inventoryStock.QuantityOnHand;
                inventoryStock.QuantityOnHand  += requestItem.ReturnQuantity;
                inventoryStock.LastUpdatedAt    = DateTime.UtcNow;
                inventoryStock.UpdatedAt        = DateTime.UtcNow;
            }

            // 8. Write InventoryLedger row
            var ledgerEntry = new InventoryLedger
            {
                TenantId         = tenantId,
                ProductVariantId = saleItem.ProductVariantId!.Value,
                MovementType     = MovementType.SaleReturn,
                ReferenceId      = saleReturn.Id,
                QuantityBefore   = quantityBefore,
                QuantityChange   = requestItem.ReturnQuantity,
                QuantityAfter    = inventoryStock.QuantityOnHand,
                Reason           = $"Return — {requestItem.ReturnQuantity} units returned (Invoice {sale.Invoice?.InvoiceNumber})",
                CreatedByUserId  = userId,
                OccurredAt       = DateTime.UtcNow
            };
            _context.InventoryLedger.Add(ledgerEntry);

            // 9. Write ReturnLedger row
            _context.ReturnLedger.Add(new ReturnLedger
            {
                TenantId           = tenantId,
                SaleReturnId       = saleReturn.Id,
                OriginalSaleId     = request.OriginalSaleId,
                ProductVariantId   = saleItem.ProductVariantId!.Value,
                ReturnQuantity     = requestItem.ReturnQuantity,
                UnitPrice          = saleItem.UnitPrice,
                LineRefundAmount   = lineTotal,
                ReturnReason       = request.ReturnReason.Trim(),
                InventoryLedgerId  = ledgerEntry.Id,
                MovementType       = MovementType.SaleReturn,
                ProcessedByUserId  = userId,
                OccurredAt         = DateTime.UtcNow
            });

            returnItemResponses.Add(new ProcessReturn_ItemResponse
            {
                SaleReturnItemId = returnItem.Id,
                ProductVariantId = saleItem.ProductVariantId!.Value,
                ProductName      = saleItem.ProductVariant.Product.Name,
                Sku              = saleItem.ProductVariant.Sku,
                ReturnQuantity   = requestItem.ReturnQuantity,
                UnitPrice        = saleItem.UnitPrice,
                LineTotal        = lineTotal
            });
        }

        // 10. Single atomic commit
        await _context.SaveChangesAsync(cancellationToken);

        return Result<ProcessReturn_Response>.Success(new ProcessReturn_Response
        {
            SaleReturnId          = saleReturn.Id,
            OriginalSaleId        = request.OriginalSaleId,
            InvoiceNumber         = sale.Invoice?.InvoiceNumber ?? string.Empty,
            ReturnDate            = saleReturn.ReturnDate,
            Status                = saleReturn.Status,
            TotalRefundableAmount = totalRefundable,
            ReturnReason          = saleReturn.ReturnReason,
            Items                 = returnItemResponses
        });
    }
}
