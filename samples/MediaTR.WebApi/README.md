# MediaTR Web API Demo

A complete ASP.NET Core Web API (.NET 10) demonstration project showcasing the **MediaTR** library - a high-performance, zero-allocation Mediator pattern implementation using Source Generators.

## Features Demonstrated

- ✨ **MediaTR Integration** - Compile-time code generation with no reflection
- 🎯 **CQRS Pattern** - Clean separation of Commands and Queries
- 📦 **Repository Pattern** - In-memory repositories with sample data
- 🌐 **REST API** - Full CRUD operations with proper HTTP status codes
- 📚 **Swagger/OpenAPI** - Interactive API documentation
- 🏗️ **Vertical Slice Architecture** - Features organized by domain

## Project Structure

```
MediaTR.WebApi/
├── Controllers/              # API Controllers
│   ├── ProductsController.cs
│   └── OrdersController.cs
├── Features/                 # Vertical slices by feature
│   ├── Products/
│   │   ├── ProductDto.cs
│   │   ├── Queries/          # Query handlers
│   │   │   ├── GetAllProductsQuery.cs
│   │   │   ├── GetAllProductsQueryHandler.cs
│   │   │   ├── GetProductByIdQuery.cs
│   │   │   └── GetProductByIdQueryHandler.cs
│   │   └── Commands/         # Command handlers
│   │       ├── CreateProductCommand.cs
│   │       ├── CreateProductCommandHandler.cs
│   │       ├── UpdateProductCommand.cs
│   │       ├── UpdateProductCommandHandler.cs
│   │       ├── DeleteProductCommand.cs
│   │       └── DeleteProductCommandHandler.cs
│   └── Orders/
│       ├── OrderDto.cs
│       ├── Queries/
│       └── Commands/
├── Domain/                   # Domain entities
│   ├── Product.cs
│   └── Order.cs
├── Infrastructure/           # Data access
│   └── Repositories/
│       ├── IProductRepository.cs
│       ├── InMemoryProductRepository.cs
│       ├── IOrderRepository.cs
│       └── InMemoryOrderRepository.cs
└── Program.cs               # Application entry point
```

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) or later
- Any IDE (Visual Studio, VS Code, Rider, etc.)

## Getting Started

### 1. Build the Project

```bash
cd samples/MediaTR.WebApi
dotnet build
```

### 2. Run the Application

```bash
dotnet run
```

The application will start at:
- HTTP: `http://localhost:5000`
- HTTPS: `https://localhost:5001`

### 3. Access Swagger UI

Open your browser and navigate to:

```
https://localhost:5001/
```

or

```
https://localhost:5001/swagger
```

## API Endpoints

### Products

| Method | Endpoint              | Description              |
|--------|-----------------------|--------------------------|
| GET    | `/api/products`       | Get all products         |
| GET    | `/api/products/{id}`  | Get product by ID        |
| POST   | `/api/products`       | Create a new product     |
| PUT    | `/api/products/{id}`  | Update existing product  |
| DELETE | `/api/products/{id}`  | Delete a product         |

### Orders

| Method | Endpoint           | Description          |
|--------|--------------------|----------------------|
| GET    | `/api/orders`      | Get all orders       |
| GET    | `/api/orders/{id}` | Get order by ID      |
| POST   | `/api/orders`      | Create a new order   |

## Example Requests

### Get All Products

```bash
curl -X GET https://localhost:5001/api/products
```

### Get Product by ID

```bash
curl -X GET https://localhost:5001/api/products/1
```

### Create a Product

```bash
curl -X POST https://localhost:5001/api/products \
  -H "Content-Type: application/json" \
  -d '{
    "name": "USB Cable",
    "description": "USB-C to USB-C cable, 2m length",
    "price": 14.99,
    "stock": 100
  }'
```

### Update a Product

```bash
curl -X PUT https://localhost:5001/api/products/1 \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Laptop (Updated)",
    "description": "High-performance laptop with 32GB RAM",
    "price": 1499.99,
    "stock": 10
  }'
```

### Delete a Product

```bash
curl -X DELETE https://localhost:5001/api/products/1
```

### Create an Order

```bash
curl -X POST https://localhost:5001/api/orders \
  -H "Content-Type: application/json" \
  -d '{
    "customerName": "Alice Williams",
    "items": [
      {
        "productId": 2,
        "quantity": 3
      },
      {
        "productId": 3,
        "quantity": 1
      }
    ]
  }'
```

## Sample Data

The application comes pre-loaded with sample data:

### Products (5 items)
1. Laptop - $1,299.99 (15 in stock)
2. Mouse - $29.99 (50 in stock)
3. Keyboard - $89.99 (30 in stock)
4. Monitor - $399.99 (20 in stock)
5. Headphones - $199.99 (25 in stock)

### Orders (3 existing orders)
- John Doe's order (1 Laptop)
- Jane Smith's order (2 Mice + 1 Keyboard)
- Bob Johnson's order (1 Monitor + 1 Headphones)

## How MediaTR Works in this Project

### 1. Define a Request

```csharp
// Query with response
public record GetAllProductsQuery : IRequest<List<ProductDto>>;

// Command with response
public record CreateProductCommand(CreateProductDto Product) : IRequest<ProductDto>;

// Command without response (void)
public record DeleteProductCommand(int Id) : IRequest;
```

### 2. Implement a Handler

```csharp
public class GetAllProductsQueryHandler : IRequestHandler<GetAllProductsQuery, List<ProductDto>>
{
    private readonly IProductRepository _repository;
    
    public GetAllProductsQueryHandler(IProductRepository repository)
    {
        _repository = repository;
    }
    
    public async Task<List<ProductDto>> Handle(GetAllProductsQuery request, CancellationToken cancellationToken)
    {
        var products = await _repository.GetAllAsync();
        return products.Select(p => new ProductDto(p.Id, p.Name, p.Description, p.Price, p.Stock)).ToList();
    }
}
```

### 3. Register MediaTR (Program.cs)

```csharp
// MediaTR - Source Generator automatically registers all handlers
builder.Services.AddMediaTR();
```

### 4. Use in Controllers

```csharp
[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IMediator _mediator;
    
    public ProductsController(IMediator mediator)
    {
        _mediator = mediator;
    }
    
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _mediator.Send(new GetAllProductsQuery());
        return Ok(result);
    }
}
```

## Key Concepts

### CQRS (Command Query Responsibility Segregation)

- **Queries** - Read operations that return data without side effects
- **Commands** - Write operations that modify state

### Mediator Pattern

- **Decouples** controllers from business logic
- **Single Responsibility** - Each handler does one thing
- **Easy Testing** - Handlers can be tested in isolation
- **Flexibility** - Easy to add new features without modifying existing code

### Source Generation Benefits

- **Zero Runtime Overhead** - Code generated at compile-time
- **No Reflection** - Fast startup and execution
- **AOT Compatible** - Works with Native AOT compilation
- **Type Safe** - Compile-time verification

## Business Logic Examples

### Order Creation with Stock Management

The `CreateOrderCommandHandler` demonstrates:
1. Validating product availability
2. Checking stock levels
3. Calculating order totals
4. Updating product stock
5. Creating the order

```csharp
// Automatic stock deduction when creating an order
// Validation for insufficient stock
// Real-time price calculation
```

## Architecture Benefits

### Vertical Slice Architecture

Each feature (Products, Orders) is self-contained with:
- DTOs
- Queries and handlers
- Commands and handlers

This makes it easy to:
- Add new features without touching existing code
- Test features in isolation
- Understand the codebase by feature, not by layer

### Testability

All handlers:
- Take dependencies via constructor injection
- Have a single responsibility
- Are easy to mock and test

## Next Steps

1. **Add Authentication** - Secure endpoints with JWT
2. **Add Database** - Replace in-memory repositories with EF Core
3. **Add Validation** - Use FluentValidation with MediaTR pipeline behaviors
4. **Add Logging** - Implement logging pipeline behavior
5. **Add Caching** - Implement caching for query results

## Learn More

- [MediaTR Library Documentation](../../README.md)
- [MediatR (inspiration)](https://github.com/jbogard/MediatR)
- [CQRS Pattern](https://martinfowler.com/bliki/CQRS.html)
- [Vertical Slice Architecture](https://jimmybogard.com/vertical-slice-architecture/)

## License

This sample project is part of the MediaTR library and is licensed under the MIT License.
