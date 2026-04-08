using MediaTR.WebApi.Domain;

namespace MediaTR.WebApi.Infrastructure.Repositories;

/// <summary>
/// Repository interface for Order entity.
/// </summary>
public interface IOrderRepository
{
    Task<List<Order>> GetAllAsync();
    Task<Order?> GetByIdAsync(int id);
    Task<Order> AddAsync(Order order);
}
