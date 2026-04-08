using MediaTR.Abstractions;
using MediaTR.WebApi.Infrastructure.Repositories;

namespace MediaTR.WebApi.Features.Orders.Queries;

/// <summary>
/// Handler for GetAllOrdersQuery.
/// </summary>
public class GetAllOrdersQueryHandler : IRequestHandler<GetAllOrdersQuery, List<OrderDto>>
{
    private readonly IOrderRepository _repository;

    public GetAllOrdersQueryHandler(IOrderRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<OrderDto>> Handle(GetAllOrdersQuery request, CancellationToken cancellationToken)
    {
        var orders = await _repository.GetAllAsync();
        
        return orders
            .Select(o => new OrderDto(
                o.Id,
                o.CustomerName,
                o.Items.Select(i => new OrderItemDto(i.ProductId, i.ProductName, i.Quantity, i.UnitPrice)).ToList(),
                o.TotalAmount,
                o.OrderDate))
            .ToList();
    }
}
