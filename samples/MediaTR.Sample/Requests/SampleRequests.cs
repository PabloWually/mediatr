using MediaTR.Abstractions;

namespace MediaTR.Sample.Requests;

// Query: Get user by ID (returns UserDto)
public record GetUserQuery(int UserId) : IRequest<UserDto>;

public record UserDto(int Id, string Name, string Email);

// Command: Create an order (returns order ID)
public record CreateOrderCommand(int UserId, int ProductId, int Quantity) : IRequest<int>;

// Command: Send email (no response - void)
public record SendEmailCommand(string To, string Subject, string Body) : IRequest;

// Query: Get order details (returns complex DTO)
public record GetOrderDetailsQuery(int OrderId) : IRequest<OrderDetailsDto>;

public record OrderDetailsDto(
    int OrderId,
    string UserName,
    string ProductName,
    int Quantity,
    decimal TotalAmount
);
