using BoutiquePOS.Application.Common;
using MediatR;

namespace BoutiquePOS.Application.Features.PurchaseLots.Create;

/// <summary>
/// NoshDesk Day 2 — "Operations -> Finance -> Purchases -> + Record Purchase".
/// Saving this command creates the PurchaseLot + PurchaseLotItems, increases raw-material
/// stock (via PurchaseLotItem.QuantityRemaining), and writes one PurchaseReceipt
/// InventoryLedger entry per line. It deliberately does NOT create an Expense record
/// (Day 2 spec §2: "Do not also create an Operating Expense for the raw-material purchase").
/// </summary>
public class PurchaseLot_Create_Command : IRequest<Result<PurchaseLot_Create_Response>>
{
    public Guid SupplierId { get; set; }
    public DateTime PurchaseDate { get; set; } = DateTime.UtcNow;
    public string? InvoiceNumber { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal DeliveryCharge { get; set; }
    public string? PaidBy { get; set; }
    public string? Notes { get; set; }
    public List<PurchaseLot_Create_ItemCommand> Items { get; set; } = new();
}

public class PurchaseLot_Create_ItemCommand
{
    public Guid RawMaterialId { get; set; }
    public decimal Quantity { get; set; }
    public string Unit { get; set; } = string.Empty;
    public decimal LineAmount { get; set; }
    public DateTime? ExpiryDate { get; set; }
}
