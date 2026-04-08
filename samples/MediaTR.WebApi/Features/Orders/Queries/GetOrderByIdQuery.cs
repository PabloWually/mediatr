using MediaTR.Abstractions;

namespace MediaTR.WebApi.Features.Orders.Queries;

/// <summary>
/// Query to retrieve a single order by its ID.
/// </summary>
public record GetOrderByIdQuery(int Id) : IRequest<OrderDto?>;
