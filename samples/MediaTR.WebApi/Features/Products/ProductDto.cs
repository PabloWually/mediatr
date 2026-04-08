namespace MediaTR.WebApi.Features.Products;

/// <summary>
/// Data transfer object for Product.
/// </summary>
public record ProductDto(
    int Id,
    string Name,
    string Description,
    decimal Price,
    int Stock
);

/// <summary>
/// DTO for creating a new product.
/// </summary>
public record CreateProductDto(
    string Name,
    string Description,
    decimal Price,
    int Stock
);

/// <summary>
/// DTO for updating an existing product.
/// </summary>
public record UpdateProductDto(
    string Name,
    string Description,
    decimal Price,
    int Stock
);
