namespace MediaTR.WebApi.Features.Orders;

/// <summary>
/// Data transfer object for Order.
/// </summary>
public record OrderDto(
    int Id,
    string CustomerName,
    List<OrderItemDto> Items,
    decimal TotalAmount,
    DateTime OrderDate
);

/// <summary>
/// Data transfer object for OrderItem.
/// </summary>
public record OrderItemDto(
    int ProductId,
    string ProductName,
    int Quantity,
    decimal UnitPrice
);

/// <summary>
/// DTO for creating a new order.
/// </summary>
public record CreateOrderDto(
    string CustomerName,
    List<CreateOrderItemDto> Items
);

/// <summary>
/// DTO for creating an order item.
/// </summary>
public record CreateOrderItemDto(
    int ProductId,
    int Quantity
);
