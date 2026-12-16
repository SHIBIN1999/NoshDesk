using BoutiquePOS.Application.Common;
using BoutiquePOS.Domain.Enums;
using BoutiquePOS.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BoutiquePOS.Application.Features.Dashboard.GetNoshDeskDashboard;

public class GetNoshDeskDashboard_Handler
    : IRequestHandler<GetNoshDeskDashboard_Query, Result<GetNoshDeskDashboard_Response>>
{
    private static readonly TimeZoneInfo IstZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
    private static readonly string[] ProfitVisibleRoles = { "Board", "Owner", "SuperAdmin" };

    private readonly IAppDbContext _context;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUserContext _currentUserContext;

    public GetNoshDeskDashboard_Handler(IAppDbContext context, ITenantContext tenantContext, ICurrentUserContext currentUserContext)
    {
        _context = context;
        _tenantContext = tenantContext;
        _currentUserContext = currentUserContext;
    }

    public async Task<Result<GetNoshDeskDashboard_Response>> Handle(
        GetNoshDeskDashboard_Query request, CancellationToken cancellationToken)
    {
        var tenantId = _tenantContext.TenantId;

        var istNow = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, IstZone);
        var todayStart = TimeZoneInfo.ConvertTimeToUtc(istNow.Date, IstZone);
        var todayEnd = todayStart.AddDays(1);
        var yesterdayStart = todayStart.AddDays(-1);
        var weekStart = todayStart.AddDays(-(int)istNow.DayOfWeek);

        // NoshDesk sales only — TerminalId is always set by NoshDeskSale_Complete_Handler,
        // never by the boutique CompleteSale_Handler, so this cleanly separates the two.
        var noshDeskSales = _context.Sales.Where(s => s.TenantId == tenantId && s.TerminalId != null);

        var todayRevenue = await noshDeskSales
            .Where(s => s.CreatedAt >= todayStart && s.CreatedAt < todayEnd)
            .SumAsync(s => (decimal?)s.GrandTotal, cancellationToken) ?? 0m;

        var yesterdayRevenue = await noshDeskSales
            .Where(s => s.CreatedAt >= yesterdayStart && s.CreatedAt < todayStart)
            .SumAsync(s => (decimal?)s.GrandTotal, cancellationToken) ?? 0m;

        var weekRevenue = await noshDeskSales
            .Where(s => s.CreatedAt >= weekStart && s.CreatedAt < todayEnd)
            .SumAsync(s => (decimal?)s.GrandTotal, cancellationToken) ?? 0m;

        var transactionsToday = await noshDeskSales
            .CountAsync(s => s.CreatedAt >= todayStart && s.CreatedAt < todayEnd, cancellationToken);

        var paymentSplitsToday = await _context.PaymentSplits
            .Where(ps => ps.TenantId == tenantId
                      && ps.Payment.Sale.TerminalId != null
                      && ps.CreatedAt >= todayStart && ps.CreatedAt < todayEnd)
            .Select(ps => new { ps.PaymentMode, ps.Amount })
            .ToListAsync(cancellationToken);

        var cashToday = paymentSplitsToday.Where(p => p.PaymentMode == PaymentMode.Cash).Sum(p => p.Amount);
        var eWalletToday = paymentSplitsToday.Where(p => p.PaymentMode == PaymentMode.EWallet).Sum(p => p.Amount);
        var bankToday = paymentSplitsToday.Where(p => p.PaymentMode == PaymentMode.BankTransfer).Sum(p => p.Amount);

        decimal? grossProfitToday = null;
        if (ProfitVisibleRoles.Contains(_currentUserContext.Role))
        {
            var costToday = await _context.SaleItems
                .Where(si => si.TenantId == tenantId && si.CostSnapshot != null
                          && si.Sale.TerminalId != null
                          && si.Sale.CreatedAt >= todayStart && si.Sale.CreatedAt < todayEnd)
                .SumAsync(si => (decimal?)si.CostSnapshot!.Value, cancellationToken) ?? 0m;
            grossProfitToday = todayRevenue - costToday;
        }

        var alerts = new List<DashboardAlert>();

        // NoshDesk Day 3: same "fetch aggregates separately, combine in C#" pattern already
        // proven in Day 2's GetCentralProductStock_Handler, rather than a single deeply
        // nested LINQ query with correlated subqueries that EF Core may not translate cleanly.
        var trackedProducts = await _context.Products
            .Where(p => p.TenantId == tenantId && p.IsActive && p.ProductType != ProductType.Standard)
            .Select(p => new { p.Id, p.LowStockThreshold })
            .ToListAsync(cancellationToken);
        var trackedProductIds = trackedProducts.Select(p => p.Id).ToList();

        var centralByProduct = await _context.ProductionBatches
            .Where(b => b.TenantId == tenantId && trackedProductIds.Contains(b.ProductId))
            .GroupBy(b => b.ProductId)
            .Select(g => new { ProductId = g.Key, Stock = g.Sum(b => b.QuantityAvailable) })
            .ToDictionaryAsync(x => x.ProductId, x => x.Stock, cancellationToken);

        var allocatedByProduct = await _context.StockAllocationLines
            .Where(l => l.TenantId == tenantId && trackedProductIds.Contains(l.ProductionBatch.ProductId))
            .GroupBy(l => l.ProductionBatch.ProductId)
            .Select(g => new { ProductId = g.Key, Stock = g.Sum(l => l.QuantityAtTerminal) })
            .ToDictionaryAsync(x => x.ProductId, x => x.Stock, cancellationToken);

        var outOfStockCount = 0;
        var lowProductStockCount = 0;
        foreach (var p in trackedProducts)
        {
            var total = (centralByProduct.TryGetValue(p.Id, out var c) ? c : 0m)
                      + (allocatedByProduct.TryGetValue(p.Id, out var a) ? a : 0m);
            if (total <= 0) outOfStockCount++;
            else if (p.LowStockThreshold > 0 && total <= p.LowStockThreshold) lowProductStockCount++;
        }
        if (outOfStockCount > 0)
            alerts.Add(new DashboardAlert { Type = "OutOfStock", Message = $"{outOfStockCount} product(s) out of stock", Count = outOfStockCount });
        if (lowProductStockCount > 0)
            alerts.Add(new DashboardAlert { Type = "LowProductStock", Message = $"{lowProductStockCount} product(s) low on stock", Count = lowProductStockCount });

        var rawMaterials = await _context.RawMaterials
            .Where(r => r.TenantId == tenantId && r.IsActive)
            .Select(r => new { r.Id, r.ReorderLevel })
            .ToListAsync(cancellationToken);
        var rawMaterialIds = rawMaterials.Select(r => r.Id).ToList();
        var rawMaterialStock = await _context.PurchaseLotItems
            .Where(i => i.TenantId == tenantId && rawMaterialIds.Contains(i.RawMaterialId))
            .GroupBy(i => i.RawMaterialId)
            .Select(g => new { RawMaterialId = g.Key, Stock = g.Sum(i => i.QuantityRemaining) })
            .ToDictionaryAsync(x => x.RawMaterialId, x => x.Stock, cancellationToken);

        var lowRawMaterialCount = rawMaterials.Count(r =>
            (rawMaterialStock.TryGetValue(r.Id, out var s) ? s : 0m) <= r.ReorderLevel);
        if (lowRawMaterialCount > 0)
            alerts.Add(new DashboardAlert { Type = "LowRawMaterials", Message = $"{lowRawMaterialCount} raw material(s) at/below reorder level", Count = lowRawMaterialCount });

        var overdueCreditCount = await _context.CreditReceivables
            .CountAsync(c => c.TenantId == tenantId && c.Balance > 0 && c.DueDate != null && c.DueDate < DateTime.UtcNow, cancellationToken);
        if (overdueCreditCount > 0)
            alerts.Add(new DashboardAlert { Type = "OverdueCredit", Message = $"{overdueCreditCount} overdue credit account(s)", Count = overdueCreditCount });

        var openSessionCount = await _context.TerminalSessions
            .CountAsync(s => s.TenantId == tenantId && s.Status == TerminalSessionStatus.Open, cancellationToken);
        if (openSessionCount > 0)
            alerts.Add(new DashboardAlert { Type = "OpenSessions", Message = $"{openSessionCount} terminal session(s) still open", Count = openSessionCount });

        return Result<GetNoshDeskDashboard_Response>.Success(new GetNoshDeskDashboard_Response
        {
            TodayRevenue = todayRevenue,
            YesterdayRevenue = yesterdayRevenue,
            ThisWeekRevenue = weekRevenue,
            TransactionsToday = transactionsToday,
            CashToday = cashToday,
            EWalletToday = eWalletToday,
            BankToday = bankToday,
            GrossProfitEstimateToday = grossProfitToday,
            Alerts = alerts
        });
    }
}
