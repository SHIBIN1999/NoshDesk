namespace BoutiquePOS.API.Authorization;

public static class PolicyNames
{
    public const string RequireSuperAdmin = "RequireSuperAdmin";
    public const string RequireBoard      = "RequireBoard";      // NoshDesk Day 1
    public const string RequireOwner      = "RequireOwner";
    public const string RequireManager    = "RequireManager";
    public const string RequireCashier    = "RequireCashier";    // kept as-is (policy meaning: "Salesperson and above")

    // Phase 8 — Supplier Management
    public const string OwnerOrManager    = "OwnerOrManager";
}
