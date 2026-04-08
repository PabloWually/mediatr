using MediaTR.Abstractions;

namespace MediaTR.WebApi.Features.Products.Queries;

/// <summary>
/// Query to retrieve a single product by its ID.
/// </summary>
public record GetProductByIdQuery(int Id) : IRequest<ProductDto?>;
