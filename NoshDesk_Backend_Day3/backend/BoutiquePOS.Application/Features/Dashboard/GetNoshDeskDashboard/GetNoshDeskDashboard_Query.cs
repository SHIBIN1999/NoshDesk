using BoutiquePOS.Application.Common;
using MediatR;

namespace BoutiquePOS.Application.Features.Dashboard.GetNoshDeskDashboard;

/// <summary>NoshDesk Day 3 — Dashboard (spec §13). Scoped to NoshDesk sales only
/// (Sale.TerminalId != null) so this never mixes with boutique retail activity.</summary>
public class GetNoshDeskDashboard_Query : IRequest<Result<GetNoshDeskDashboard_Response>> { }

public class GetNoshDeskDashboard_Response
{
    public decimal TodayRevenue { get; set; }
    public decimal YesterdayRevenue { get; set; }
    public decimal ThisWeekRevenue { get; set; }
    public int TransactionsToday { get; set; }
    public decimal CashToday { get; set; }
    public decimal EWalletToday { get; set; }
    public decimal BankToday { get; set; }

    /// <summary>Null for Manager/Salesperson — only Board/Owner see this (spec §3, §13).</summary>
    public decimal? GrossProfitEstimateToday { get; set; }

    public List<DashboardAlert> Alerts { get; set; } = new();
}

public class DashboardAlert
{
    public string Type { get; set; } = string.Empty; // OutOfStock | LowProductStock | LowRawMaterials | OverdueCredit | OpenSessions
    public string Message { get; set; } = string.Empty;
    public int Count { get; set; }
}
