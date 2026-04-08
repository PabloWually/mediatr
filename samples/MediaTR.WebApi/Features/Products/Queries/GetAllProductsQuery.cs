using MediaTR.Abstractions;

namespace MediaTR.WebApi.Features.Products.Queries;

/// <summary>
/// Query to retrieve all products from the catalog.
/// </summary>
public record GetAllProductsQuery : IRequest<List<ProductDto>>;
