using MediaTR.Abstractions;

namespace MediaTR.WebApi.Features.Products.Commands;

/// <summary>
/// Command to update an existing product.
/// </summary>
public record UpdateProductCommand(int Id, UpdateProductDto Product) : IRequest<ProductDto?>;
