using BoutiquePOS.Application.Common;
using BoutiquePOS.Domain.Enums;
using BoutiquePOS.Domain.Interfaces;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BoutiquePOS.Application.Features.Products.Update;

public class Product_Update_Command : IRequest<Result<Product_Update_Response>>
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ProductCode { get; set; } = string.Empty;
    public Guid CategoryId { get; set; }
    public Guid? BrandId { get; set; }
    public string? Description { get; set; }
    public string? HsnCode { get; set; }
    public decimal GstRate { get; set; } = 0m;

    // NoshDesk Day 1 additions
    public ProductType ProductType { get; set; } = ProductType.Standard;
    public SellingUnit SellingUnit { get; set; } = SellingUnit.Piece;
    public decimal SellingPrice { get; set; } = 0m;
    public decimal? ManualCost { get; set; }
    public decimal? NetWeight { get; set; }
    public decimal LowStockThreshold { get; set; } = 0m;
    public bool HasExpiry { get; set; } = false;
    public int? DefaultShelfLifeDays { get; set; }
    public string? ImageUrl { get; set; }
}

public class Product_Update_Response
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ProductCode { get; set; } = string.Empty;
    public Guid CategoryId { get; set; }
    public Guid? BrandId { get; set; }
    public string? Description { get; set; }
    public string? HsnCode { get; set; }
    public decimal GstRate { get; set; }
    public bool IsActive { get; set; }
    public DateTime? UpdatedAt { get; set; }

    // NoshDesk Day 1 additions
    public string ProductType { get; set; } = string.Empty;
    public string SellingUnit { get; set; } = string.Empty;
    public decimal SellingPrice { get; set; }
    public decimal? ManualCost { get; set; }
    public decimal? NetWeight { get; set; }
    public decimal LowStockThreshold { get; set; }
    public bool HasExpiry { get; set; }
    public int? DefaultShelfLifeDays { get; set; }
    public string? ImageUrl { get; set; }
}

public class Product_Update_Validator : AbstractValidator<Product_Update_Command>
{
    public Product_Update_Validator()
    {
        RuleFor(x => x.Id).NotEmpty().WithMessage("Product ID is required.");
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Product name is required.")
            .MaximumLength(200).WithMessage("Product name must not exceed 200 characters.");
        RuleFor(x => x.ProductCode)
            .NotEmpty().WithMessage("Product code is required.")
            .MaximumLength(50).WithMessage("Product code must not exceed 50 characters.");
        RuleFor(x => x.CategoryId).NotEmpty().WithMessage("Category is required.");
        RuleFor(x => x.Description)
            .MaximumLength(1000).WithMessage("Description must not exceed 1000 characters.")
            .When(x => x.Description != null);
        RuleFor(x => x.HsnCode)
            .MaximumLength(20).WithMessage("HSN code must not exceed 20 characters.")
            .When(x => x.HsnCode != null);
        RuleFor(x => x.GstRate)
            .InclusiveBetween(0, 100).WithMessage("GST rate must be between 0 and 100.");
        RuleFor(x => x.SellingPrice)
            .GreaterThanOrEqualTo(0).WithMessage("Selling price cannot be negative.");
        RuleFor(x => x.LowStockThreshold)
            .GreaterThanOrEqualTo(0).WithMessage("Low stock threshold cannot be negative.");
        RuleFor(x => x.DefaultShelfLifeDays)
            .GreaterThan(0).When(x => x.HasExpiry)
            .WithMessage("Default shelf life (days) is required and must be positive when this product has an expiry.");
    }
}

public class Product_Update_Handler : IRequestHandler<Product_Update_Command, Result<Product_Update_Response>>
{
    private readonly IAppDbContext _context;
    private readonly ITenantContext _tenantContext;

    public Product_Update_Handler(IAppDbContext context, ITenantContext tenantContext)
    {
        _context = context;
        _tenantContext = tenantContext;
    }

    public async Task<Result<Product_Update_Response>> Handle(
        Product_Update_Command request,
        CancellationToken cancellationToken)
    {
        var tenantId = _tenantContext.TenantId;

        var product = await _context.Products
            .FirstOrDefaultAsync(p => p.Id == request.Id && p.TenantId == tenantId, cancellationToken);

        if (product is null)
            return Result<Product_Update_Response>.Failure("Product not found.");

        var categoryExists = await _context.Categories
            .AnyAsync(c => c.Id == request.CategoryId && c.TenantId == tenantId && c.IsActive, cancellationToken);

        if (!categoryExists)
            return Result<Product_Update_Response>.Failure("Category not found or inactive.");

        if (request.BrandId.HasValue)
        {
            var brandExists = await _context.Brands
                .AnyAsync(b => b.Id == request.BrandId && b.TenantId == tenantId && b.IsActive, cancellationToken);
            if (!brandExists)
                return Result<Product_Update_Response>.Failure("Brand not found or inactive.");
        }

        var codeConflict = await _context.Products
            .AnyAsync(p => p.TenantId == tenantId &&
                           p.ProductCode == request.ProductCode &&
                           p.Id != request.Id,
                      cancellationToken);

        if (codeConflict)
            return Result<Product_Update_Response>.Failure($"Product code '{request.ProductCode}' is already in use.");

        product.Name = request.Name.Trim();
        product.ProductCode = request.ProductCode.Trim().ToUpperInvariant();
        product.CategoryId = request.CategoryId;
        product.BrandId = request.BrandId;
        product.Description = request.Description?.Trim();
        product.HsnCode = request.HsnCode?.Trim();
        product.GstRate = request.GstRate;
        product.ProductType = request.ProductType;
        product.SellingUnit = request.SellingUnit;
        product.SellingPrice = request.SellingPrice;
        product.ManualCost = request.ManualCost;
        product.NetWeight = request.NetWeight;
        product.LowStockThreshold = request.LowStockThreshold;
        product.HasExpiry = request.HasExpiry;
        product.DefaultShelfLifeDays = request.DefaultShelfLifeDays;
        product.ImageUrl = request.ImageUrl;
        product.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return Result<Product_Update_Response>.Success(new Product_Update_Response
        {
            Id = product.Id,
            Name = product.Name,
            ProductCode = product.ProductCode,
            CategoryId = product.CategoryId,
            BrandId = product.BrandId,
            Description = product.Description,
            HsnCode = product.HsnCode,
            GstRate = product.GstRate,
            IsActive = product.IsActive,
            UpdatedAt = product.UpdatedAt,
            ProductType = product.ProductType.ToString(),
            SellingUnit = product.SellingUnit.ToString(),
            SellingPrice = product.SellingPrice,
            ManualCost = product.ManualCost,
            NetWeight = product.NetWeight,
            LowStockThreshold = product.LowStockThreshold,
            HasExpiry = product.HasExpiry,
            DefaultShelfLifeDays = product.DefaultShelfLifeDays,
            ImageUrl = product.ImageUrl
        });
    }
}
