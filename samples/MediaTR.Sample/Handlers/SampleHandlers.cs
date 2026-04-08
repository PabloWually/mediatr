using MediaTR.Abstractions;
using MediaTR.Sample.Requests;

namespace MediaTR.Sample.Handlers;

// Handler for GetUserQuery
public class GetUserQueryHandler : IRequestHandler<GetUserQuery, UserDto>
{
    public Task<UserDto> Handle(GetUserQuery request, CancellationToken cancellationToken)
    {
        // Simulate database lookup
        var user = new UserDto(
            Id: request.UserId,
            Name: "John Doe",
            Email: "john.doe@example.com"
        );
        
        return Task.FromResult(user);
    }
}

// Handler for CreateOrderCommand
public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, int>
{
    private static int _orderIdCounter = 1000;
    
    public Task<int> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        // Simulate order creation
        var orderId = Interlocked.Increment(ref _orderIdCounter);
        
        Console.WriteLine($"   [Handler] Creating order: User={request.UserId}, Product={request.ProductId}, Qty={request.Quantity}");
        
        return Task.FromResult(orderId);
    }
}

// Handler for SendEmailCommand (void response)
public class SendEmailCommandHandler : IRequestHandler<SendEmailCommand>
{
    public Task<Unit> Handle(SendEmailCommand request, CancellationToken cancellationToken)
    {
        // Simulate sending email
        Console.WriteLine($"   [Handler] Sending email to {request.To}");
        Console.WriteLine($"   [Handler] Subject: {request.Subject}");
        
        return Task.FromResult(Unit.Value);
    }
}

// Handler for GetOrderDetailsQuery
public class GetOrderDetailsQueryHandler : IRequestHandler<GetOrderDetailsQuery, OrderDetailsDto>
{
    public Task<OrderDetailsDto> Handle(GetOrderDetailsQuery request, CancellationToken cancellationToken)
    {
        // Simulate fetching order details from database
        var orderDetails = new OrderDetailsDto(
            OrderId: request.OrderId,
            UserName: "John Doe",
            ProductName: "Premium Subscription",
            Quantity: 2,
            TotalAmount: 99.98m
        );
        
        return Task.FromResult(orderDetails);
    }
}
