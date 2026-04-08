using MediaTR.Abstractions;

namespace MediaTR.WebApi.Features.Orders.Queries;

/// <summary>
/// Query to retrieve all orders.
/// </summary>
public record GetAllOrdersQuery : IRequest<List<OrderDto>>;
