using MediaTR.WebApi.Domain;

namespace MediaTR.WebApi.Infrastructure.Repositories;

/// <summary>
/// In-memory implementation of IProductRepository for demo purposes.
/// </summary>
public class InMemoryProductRepository : IProductRepository
{
    private readonly List<Product> _products = new();
    private int _nextId = 1;
    private readonly object _lock = new();

    public InMemoryProductRepository()
    {
        // Seed with sample data
        _products.AddRange(new[]
        {
            new Product { Id = _nextId++, Name = "Laptop", Description = "High-performance laptop with 16GB RAM", Price = 1299.99m, Stock = 15 },
            new Product { Id = _nextId++, Name = "Mouse", Description = "Wireless ergonomic mouse", Price = 29.99m, Stock = 50 },
            new Product { Id = _nextId++, Name = "Keyboard", Description = "Mechanical keyboard with RGB lighting", Price = 89.99m, Stock = 30 },
            new Product { Id = _nextId++, Name = "Monitor", Description = "27-inch 4K monitor", Price = 399.99m, Stock = 20 },
            new Product { Id = _nextId++, Name = "Headphones", Description = "Noise-cancelling over-ear headphones", Price = 199.99m, Stock = 25 }
        });
    }

    public Task<List<Product>> GetAllAsync()
    {
        lock (_lock)
        {
            return Task.FromResult(_products.ToList());
        }
    }

    public Task<Product?> GetByIdAsync(int id)
    {
        lock (_lock)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            return Task.FromResult(product);
        }
    }

    public Task<Product> AddAsync(Product product)
    {
        lock (_lock)
        {
            product.Id = _nextId++;
            _products.Add(product);
            return Task.FromResult(product);
        }
    }

    public Task UpdateAsync(Product product)
    {
        lock (_lock)
        {
            var existing = _products.FirstOrDefault(p => p.Id == product.Id);
            if (existing != null)
            {
                existing.Name = product.Name;
                existing.Description = product.Description;
                existing.Price = product.Price;
                existing.Stock = product.Stock;
            }
            return Task.CompletedTask;
        }
    }

    public Task DeleteAsync(int id)
    {
        lock (_lock)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product != null)
            {
                _products.Remove(product);
            }
            return Task.CompletedTask;
        }
    }
}
