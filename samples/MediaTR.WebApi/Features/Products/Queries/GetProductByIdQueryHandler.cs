using MediaTR.Abstractions;
using MediaTR.WebApi.Infrastructure.Repositories;

namespace MediaTR.WebApi.Features.Products.Queries;

/// <summary>
/// Handler for GetProductByIdQuery.
/// </summary>
public class GetProductByIdQueryHandler : IRequestHandler<GetProductByIdQuery, ProductDto?>
{
    private readonly IProductRepository _repository;

    public GetProductByIdQueryHandler(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<ProductDto?> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        var product = await _repository.GetByIdAsync(request.Id);
        
        if (product == null)
            return null;

        return new ProductDto(product.Id, product.Name, product.Description, product.Price, product.Stock);
    }
}
