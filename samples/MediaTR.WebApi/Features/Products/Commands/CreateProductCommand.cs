using MediaTR.Abstractions;

namespace MediaTR.WebApi.Features.Products.Commands;

/// <summary>
/// Command to create a new product.
/// </summary>
public record CreateProductCommand(CreateProductDto Product) : IRequest<ProductDto>;
