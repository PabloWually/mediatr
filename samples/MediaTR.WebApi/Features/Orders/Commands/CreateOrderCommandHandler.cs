using MediaTR.Abstractions;
using MediaTR.WebApi.Domain;
using MediaTR.WebApi.Infrastructure.Repositories;

namespace MediaTR.WebApi.Features.Orders.Commands;

/// <summary>
/// Handler for CreateOrderCommand.
/// </summary>
public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, OrderDto>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IProductRepository _productRepository;

    public CreateOrderCommandHandler(IOrderRepository orderRepository, IProductRepository productRepository)
    {
        _orderRepository = orderRepository;
        _productRepository = productRepository;
    }

    public async Task<OrderDto> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        var orderItems = new List<OrderItem>();
        decimal totalAmount = 0;

        // Process each item in the order
        foreach (var item in request.Order.Items)
        {
            var product = await _productRepository.GetByIdAsync(item.ProductId);
            if (product == null)
            {
                throw new InvalidOperationException($"Product with ID {item.ProductId} not found.");
            }

            if (product.Stock < item.Quantity)
            {
                throw new InvalidOperationException($"Insufficient stock for product {product.Name}. Available: {product.Stock}, Requested: {item.Quantity}");
            }

            var orderItem = new OrderItem
            {
                ProductId = product.Id,
                ProductName = product.Name,
                Quantity = item.Quantity,
                UnitPrice = product.Price
            };

            orderItems.Add(orderItem);
            totalAmount += orderItem.Quantity * orderItem.UnitPrice;

            // Update product stock
            product.Stock -= item.Quantity;
            await _productRepository.UpdateAsync(product);
        }

        var order = new Order
        {
            CustomerName = request.Order.CustomerName,
            Items = orderItems,
            TotalAmount = totalAmount,
            OrderDate = DateTime.UtcNow
        };

        var created = await _orderRepository.AddAsync(order);

        return new OrderDto(
            created.Id,
            created.CustomerName,
            created.Items.Select(i => new OrderItemDto(i.ProductId, i.ProductName, i.Quantity, i.UnitPrice)).ToList(),
            created.TotalAmount,
            created.OrderDate);
    }
}
