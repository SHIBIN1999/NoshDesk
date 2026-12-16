using BoutiquePOS.Application.Common;
using MediatR;

namespace BoutiquePOS.Application.Features.Reports.GetDailyReport;

/// <summary>NoshDesk Day 3 — "Reports -> Daily Report" (spec §14).</summary>
public class GetDailyReport_Query : IRequest<Result<GetDailyReport_Response>>
{
    public DateOnly Date { get; set; }
    public Guid? TerminalId { get; set; }
}

public class GetDailyReport_Response
{
    public DateOnly Date { get; set; }
    public decimal Revenue { get; set; }
    public int Transactions { get; set; }
    public decimal AverageInvoice { get; set; }
    public decimal Discounts { get; set; }
    public decimal CashTotal { get; set; }
    public decimal EWalletTotal { get; set; }
    public decimal BankTotal { get; set; }
    public decimal CreditTotal { get; set; }

    /// <summary>Null for Manager/Salesperson — only Board/Owner see this (spec §14).</summary>
    public decimal? GrossProfitEstimate { get; set; }

    public List<DailyReportSaleRow> SalesLog { get; set; } = new();
}

public class DailyReportSaleRow
{
    public Guid SaleId { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public DateTime Time { get; set; }
    public string TerminalName { get; set; } = string.Empty;
    public string SellerName { get; set; } = string.Empty;
    public string SaleMode { get; set; } = string.Empty;
    public decimal GrandTotal { get; set; }
    public string? CustomerReference { get; set; }
}
