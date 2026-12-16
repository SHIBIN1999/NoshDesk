using BoutiquePOS.Application.Common;
using BoutiquePOS.Domain.Enums;
using BoutiquePOS.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BoutiquePOS.Application.Features.Reports.GetDailyReport;

public class GetDailyReport_Handler : IRequestHandler<GetDailyReport_Query, Result<GetDailyReport_Response>>
{
    private static readonly TimeZoneInfo IstZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
    private static readonly string[] ProfitVisibleRoles = { "Board", "Owner", "SuperAdmin" };

    private readonly IAppDbContext _context;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUserContext _currentUserContext;

    public GetDailyReport_Handler(IAppDbContext context, ITenantContext tenantContext, ICurrentUserContext currentUserContext)
    {
        _context = context;
        _tenantContext = tenantContext;
        _currentUserContext = currentUserContext;
    }

    public async Task<Result<GetDailyReport_Response>> Handle(
        GetDailyReport_Query request, CancellationToken cancellationToken)
    {
        var tenantId = _tenantContext.TenantId;

        var dayStart = TimeZoneInfo.ConvertTimeToUtc(request.Date.ToDateTime(TimeOnly.MinValue), IstZone);
        var dayEnd = dayStart.AddDays(1);

        var salesQuery = _context.Sales
            .Include(s => s.Terminal)
            .Include(s => s.Invoice)
            .Where(s => s.TenantId == tenantId && s.TerminalId != null
                     && s.CreatedAt >= dayStart && s.CreatedAt < dayEnd);

        if (request.TerminalId.HasValue)
            salesQuery = salesQuery.Where(s => s.TerminalId == request.TerminalId.Value);

        var sales = await salesQuery.ToListAsync(cancellationToken);
        var saleIds = sales.Select(s => s.Id).ToList();

        var sellerIds = sales.Where(s => s.SellerUserId.HasValue).Select(s => s.SellerUserId!.Value).Distinct().ToList();
        var sellers = await _context.Users
            .Where(u => u.TenantId == tenantId && sellerIds.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, u => u.FullName, cancellationToken);

        var paymentSplits = await _context.PaymentSplits
            .Where(ps => ps.TenantId == tenantId && saleIds.Contains(ps.Payment.SaleId))
            .Select(ps => new { ps.Payment.SaleId, ps.PaymentMode, ps.Amount })
            .ToListAsync(cancellationToken);

        var revenue = sales.Sum(s => s.GrandTotal);
        var discounts = sales.Sum(s => s.ItemDiscountTotal);
        var creditTotal = sales.Where(s => s.SaleMode == SaleMode.Credit).Sum(s => s.GrandTotal);
        var cashTotal = paymentSplits.Where(p => p.PaymentMode == PaymentMode.Cash).Sum(p => p.Amount);
        var eWalletTotal = paymentSplits.Where(p => p.PaymentMode == PaymentMode.EWallet).Sum(p => p.Amount);
        var bankTotal = paymentSplits.Where(p => p.PaymentMode == PaymentMode.BankTransfer).Sum(p => p.Amount);

        decimal? grossProfit = null;
        if (ProfitVisibleRoles.Contains(_currentUserContext.Role))
        {
            var cost = await _context.SaleItems
                .Where(si => si.TenantId == tenantId && si.CostSnapshot != null && saleIds.Contains(si.SaleId))
                .SumAsync(si => (decimal?)si.CostSnapshot!.Value, cancellationToken) ?? 0m;
            grossProfit = revenue - cost;
        }

        var salesLog = sales
            .OrderByDescending(s => s.CreatedAt)
            .Select(s => new DailyReportSaleRow
            {
                SaleId = s.Id,
                InvoiceNumber = s.Invoice?.InvoiceNumber ?? "—",
                Time = s.CreatedAt,
                TerminalName = s.Terminal?.Name ?? "—",
                SellerName = s.SellerUserId.HasValue && sellers.TryGetValue(s.SellerUserId.Value, out var name) ? name : "—",
                SaleMode = s.SaleMode.ToString(),
                GrandTotal = s.GrandTotal,
                CustomerReference = s.CustomerReference
            })
            .ToList();

        return Result<GetDailyReport_Response>.Success(new GetDailyReport_Response
        {
            Date = request.Date,
            Revenue = revenue,
            Transactions = sales.Count,
            AverageInvoice = sales.Count > 0 ? Math.Round(revenue / sales.Count, 2) : 0m,
            Discounts = discounts,
            CashTotal = cashTotal,
            EWalletTotal = eWalletTotal,
            BankTotal = bankTotal,
            CreditTotal = creditTotal,
            GrossProfitEstimate = grossProfit,
            SalesLog = salesLog
        });
    }
}
