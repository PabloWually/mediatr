using MediaTR.WebApi.Domain;

namespace MediaTR.WebApi.Infrastructure.Repositories;

/// <summary>
/// In-memory implementation of IOrderRepository for demo purposes.
/// </summary>
public class InMemoryOrderRepository : IOrderRepository
{
    private readonly List<Order> _orders = new();
    private int _nextId = 1;
    private readonly object _lock = new();

    public InMemoryOrderRepository()
    {
        // Seed with sample data
        _orders.AddRange(new[]
        {
            new Order
            {
                Id = _nextId++,
                CustomerName = "John Doe",
                Items = new List<OrderItem>
                {
                    new OrderItem { ProductId = 1, ProductName = "Laptop", Quantity = 1, UnitPrice = 1299.99m }
                },
                TotalAmount = 1299.99m,
                OrderDate = DateTime.UtcNow.AddDays(-5)
            },
            new Order
            {
                Id = _nextId++,
                CustomerName = "Jane Smith",
                Items = new List<OrderItem>
                {
                    new OrderItem { ProductId = 2, ProductName = "Mouse", Quantity = 2, UnitPrice = 29.99m },
                    new OrderItem { ProductId = 3, ProductName = "Keyboard", Quantity = 1, UnitPrice = 89.99m }
                },
                TotalAmount = 149.97m,
                OrderDate = DateTime.UtcNow.AddDays(-3)
            },
            new Order
            {
                Id = _nextId++,
                CustomerName = "Bob Johnson",
                Items = new List<OrderItem>
                {
                    new OrderItem { ProductId = 4, ProductName = "Monitor", Quantity = 1, UnitPrice = 399.99m },
                    new OrderItem { ProductId = 5, ProductName = "Headphones", Quantity = 1, UnitPrice = 199.99m }
                },
                TotalAmount = 599.98m,
                OrderDate = DateTime.UtcNow.AddDays(-1)
            }
        });
    }

    public Task<List<Order>> GetAllAsync()
    {
        lock (_lock)
        {
            return Task.FromResult(_orders.ToList());
        }
    }

    public Task<Order?> GetByIdAsync(int id)
    {
        lock (_lock)
        {
            var order = _orders.FirstOrDefault(o => o.Id == id);
            return Task.FromResult(order);
        }
    }

    public Task<Order> AddAsync(Order order)
    {
        lock (_lock)
        {
            order.Id = _nextId++;
            _orders.Add(order);
            return Task.FromResult(order);
        }
    }
}
