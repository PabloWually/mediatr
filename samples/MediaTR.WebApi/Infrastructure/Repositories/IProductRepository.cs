using MediaTR.WebApi.Domain;

namespace MediaTR.WebApi.Infrastructure.Repositories;

/// <summary>
/// Repository interface for Product entity.
/// </summary>
public interface IProductRepository
{
    Task<List<Product>> GetAllAsync();
    Task<Product?> GetByIdAsync(int id);
    Task<Product> AddAsync(Product product);
    Task UpdateAsync(Product product);
    Task DeleteAsync(int id);
}
