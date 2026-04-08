using MediaTR.Abstractions;

namespace MediaTR.WebApi.Features.Products.Commands;

/// <summary>
/// Command to delete a product.
/// </summary>
public record DeleteProductCommand(int Id) : IRequest;
