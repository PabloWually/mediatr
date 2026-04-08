using MediaTR.Abstractions;
using MediaTR.WebApi.Infrastructure.Repositories;

namespace MediaTR.WebApi.Features.Products.Commands;

/// <summary>
/// Handler for UpdateProductCommand.
/// </summary>
public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, ProductDto?>
{
    private readonly IProductRepository _repository;

    public UpdateProductCommandHandler(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<ProductDto?> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        var existing = await _repository.GetByIdAsync(request.Id);
        
        if (existing == null)
            return null;

        existing.Name = request.Product.Name;
        existing.Description = request.Product.Description;
        existing.Price = request.Product.Price;
        existing.Stock = request.Product.Stock;

        await _repository.UpdateAsync(existing);

        return new ProductDto(existing.Id, existing.Name, existing.Description, existing.Price, existing.Stock);
    }
}
