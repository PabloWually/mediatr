# MediaTR

A high-performance, zero-allocation Mediator pattern implementation for .NET 10 with compile-time code generation using Incremental Source Generators.

## Features

- ✨ **Zero Runtime Allocation** - All dispatch logic is generated at compile-time
- 🚀 **Native AOT Compatible** - No reflection, fully trim-safe
- ⚡ **Incremental Source Generators** - Fast builds, only regenerates when needed
- 🎯 **Type-Safe** - Compile-time verification of handler registrations
- 🔧 **Simple API** - Clean, intuitive interface similar to MediatR
- 📦 **Lightweight** - Minimal dependencies, small binary footprint

## Installation

```bash
dotnet add package MediaTR
dotnet add package MediaTR.SourceGenerator
```

## Quick Start

### 1. Define a Request and Response

```csharp
using MediaTR.Abstractions;

// Query with response
public record GetUserQuery(int UserId) : IRequest<UserDto>;

public record UserDto(int Id, string Name, string Email);

// Command with response
public record CreateOrderCommand(int UserId, int ProductId) : IRequest<int>;

// Command without response (void)
public record SendEmailCommand(string To, string Subject) : IRequest;
```

### 2. Implement a Handler

```csharp
using MediaTR.Abstractions;

public class GetUserQueryHandler : IRequestHandler<GetUserQuery, UserDto>
{
    public async Task<UserDto> Handle(GetUserQuery request, CancellationToken cancellationToken)
    {
        // Your business logic here
        return new UserDto(request.UserId, "John Doe", "john@example.com");
    }
}
```

### 3. Register MediaTR in DI

```csharp
using MediaTR.Generated;
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();

// This extension method is auto-generated and registers all handlers
services.AddMediaTR();

var serviceProvider = services.BuildServiceProvider();
```

### 4. Send Requests

```csharp
var mediator = serviceProvider.GetRequiredService<IMediator>();

// Query
var user = await mediator.Send(new GetUserQuery(123));

// Command with response
var orderId = await mediator.Send(new CreateOrderCommand(123, 456));

// Command without response
await mediator.Send(new SendEmailCommand("user@example.com", "Hello"));
```

## How It Works

MediaTR uses Incremental Source Generators to analyze your code at compile-time and generate:

1. **Optimized Mediator Implementation** - Direct dispatch using pattern matching (no reflection)
2. **DI Registration Extension** - Automatic handler registration

### Generated Code Example

For the handlers above, MediaTR generates:

```csharp
internal sealed class GeneratedMediator : IMediator
{
    private readonly IServiceProvider _serviceProvider;
    
    public Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken ct)
    {
        return request switch
        {
            GetUserQuery query => CastResult<TResponse>(HandleGetUserQuery(query, ct)),
            CreateOrderCommand cmd => CastResult<TResponse>(HandleCreateOrderCommand(cmd, ct)),
            SendEmailCommand cmd => CastResult<TResponse>(HandleSendEmailCommand(cmd, ct)),
            _ => throw new InvalidOperationException($"No handler for {request.GetType()}")
        };
    }
    
    // Individual handler methods...
}
```

## Performance

MediaTR is designed for maximum performance:

- **Zero reflection** - All type information resolved at compile-time
- **Direct dispatch** - Pattern matching to the correct handler
- **No boxing** - Generic constraints preserve value types
- **Minimal allocations** - Struct-based Unit type for void responses
- **Native AOT ready** - Fully compatible with .NET Native AOT compilation

## Advanced Usage

### Ignoring Handlers

Use `[MediaTRIgnore]` to exclude handlers from code generation:

```csharp
[MediaTRIgnore]
public class ManuallyRegisteredHandler : IRequestHandler<MyRequest, MyResponse>
{
    // This won't be auto-registered
}
```

### Pipeline Behaviors (Coming Soon)

```csharp
public class LoggingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        Console.WriteLine($"Handling {typeof(TRequest).Name}");
        var response = await next();
        Console.WriteLine($"Handled {typeof(TRequest).Name}");
        return response;
    }
}
```

## Project Structure

```
MediaTR/
├── src/
│   ├── MediaTR/                      # Core abstractions
│   │   └── Abstractions/
│   │       ├── IRequest.cs
│   │       ├── IRequestHandler.cs
│   │       ├── IMediator.cs
│   │       ├── IPipelineBehavior.cs
│   │       └── Unit.cs
│   └── MediaTR.SourceGenerator/      # Incremental generator
│       ├── MediaTRGenerator.cs
│       └── MediaTRSourceBuilder.cs
└── samples/
    └── MediaTR.Sample/               # Example usage
```

## Building from Source

```bash
# Clone the repository
git clone https://github.com/yourusername/mediatr.git
cd mediatr

# Build the solution
dotnet build

# Run the sample
dotnet run --project samples/MediaTR.Sample/MediaTR.Sample.csproj
```

## Requirements

- .NET 10.0 SDK or later
- C# 13 or later

## License

MIT License - see LICENSE file for details

## Contributing

Contributions are welcome! Please feel free to submit a Pull Request.

## Roadmap

- [x] Core mediator implementation
- [x] Incremental source generator
- [x] DI registration generation
- [ ] Pipeline behaviors support
- [ ] Notification pattern (pub/sub)
- [ ] Stream requests
- [ ] Benchmarks vs MediatR
- [ ] NuGet packages

## Acknowledgments

Inspired by [MediatR](https://github.com/jbogard/MediatR) by Jimmy Bogard, reimagined with modern .NET capabilities.
