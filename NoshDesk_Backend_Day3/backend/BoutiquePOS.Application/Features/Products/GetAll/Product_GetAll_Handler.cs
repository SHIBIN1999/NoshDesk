using BoutiquePOS.Application.Common;
using BoutiquePOS.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BoutiquePOS.Application.Features.Products.GetAll;

public class Product_GetAll_Query : IRequest<Result<List<Product_GetAll_Response>>>
{
    public bool? IsActive { get; set; } = true;
    public Guid? CategoryId { get; set; }
    public Guid? BrandId { get; set; }
}

public class Product_GetAll_Response
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ProductCode { get; set; } = string.Empty;
    public Guid CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public Guid? BrandId { get; set; }
    public string? BrandName { get; set; }
    public string? Description { get; set; }
    public string? HsnCode { get; set; }
    public decimal GstRate { get; set; }
    public bool IsActive { get; set; }
    public int VariantCount { get; set; }
    public DateTime CreatedAt { get; set; }

    // ── NoshDesk Day 1 additions ────────────────────────────────────────────
    public string ProductType { get; set; } = string.Empty;
    public string SellingUnit { get; set; } = string.Empty;
    public decimal SellingPrice { get; set; }
    public decimal? ManualCost { get; set; }
    public decimal? NetWeight { get; set; }
    public decimal LowStockThreshold { get; set; }
    public bool HasExpiry { get; set; }
    public int? DefaultShelfLifeDays { get; set; }
    public string? ImageUrl { get; set; }
    public bool HasActiveRecipe { get; set; }
}

public class Product_GetAll_Handler : IRequestHandler<Product_GetAll_Query, Result<List<Product_GetAll_Response>>>
{
    private readonly IAppDbContext _context;
    private readonly ITenantContext _tenantContext;

    public Product_GetAll_Handler(IAppDbContext context, ITenantContext tenantContext)
    {
        _context = context;
        _tenantContext = tenantContext;
    }

    public async Task<Result<List<Product_GetAll_Response>>> Handle(
        Product_GetAll_Query request,
        CancellationToken cancellationToken)
    {
        var tenantId = _tenantContext.TenantId;

        var query = _context.Products
            .Include(p => p.Category)
            .Include(p => p.Brand)
            .Include(p => p.Variants)
            .Include(p => p.Recipes)
            .Where(p => p.TenantId == tenantId);

        if (request.IsActive.HasValue)
            query = query.Where(p => p.IsActive == request.IsActive.Value);

        if (request.CategoryId.HasValue)
            query = query.Where(p => p.CategoryId == request.CategoryId.Value);

        if (request.BrandId.HasValue)
            query = query.Where(p => p.BrandId == request.BrandId.Value);

        var products = await query
            .OrderBy(p => p.Name)
            .Select(p => new Product_GetAll_Response
            {
                Id = p.Id,
                Name = p.Name,
                ProductCode = p.ProductCode,
                CategoryId = p.CategoryId,
                CategoryName = p.Category.Name,
                BrandId = p.BrandId,
                BrandName = p.Brand != null ? p.Brand.Name : null,
                Description = p.Description,
                HsnCode = p.HsnCode,
                GstRate = p.GstRate,
                IsActive = p.IsActive,
                VariantCount = p.Variants.Count(v => v.IsActive),
                CreatedAt = p.CreatedAt,
                ProductType = p.ProductType.ToString(),
                SellingUnit = p.SellingUnit.ToString(),
                SellingPrice = p.SellingPrice,
                ManualCost = p.ManualCost,
                NetWeight = p.NetWeight,
                LowStockThreshold = p.LowStockThreshold,
                HasExpiry = p.HasExpiry,
                DefaultShelfLifeDays = p.DefaultShelfLifeDays,
                ImageUrl = p.ImageUrl,
                HasActiveRecipe = p.Recipes.Any(r => r.IsActiveVersion)
            })
            .ToListAsync(cancellationToken);

        return Result<List<Product_GetAll_Response>>.Success(products);
    }
}
