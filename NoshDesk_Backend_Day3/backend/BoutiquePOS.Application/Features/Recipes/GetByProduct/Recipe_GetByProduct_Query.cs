using BoutiquePOS.Application.Common;
using MediatR;

namespace BoutiquePOS.Application.Features.Recipes.GetByProduct;

/// <summary>Fetches the active Recipe (if any) for a Product, for the Product -> Recipe tab.</summary>
public class Recipe_GetByProduct_Query : IRequest<Result<Recipe_GetByProduct_Response?>>
{
    public Guid ProductId { get; set; }
}
