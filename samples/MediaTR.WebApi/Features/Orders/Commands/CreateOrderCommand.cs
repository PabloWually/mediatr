using MediaTR.Abstractions;

namespace MediaTR.WebApi.Features.Orders.Commands;

/// <summary>
/// Command to create a new order.
/// </summary>
public record CreateOrderCommand(CreateOrderDto Order) : IRequest<OrderDto>;
