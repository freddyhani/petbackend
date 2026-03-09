namespace PetLife.Application.DTOs.Shop;

public record CreateProductDto(
    string Name,
    string Description,
    string Category,
    decimal Price,
    int StockQuantity
);

public record UpdateProductDto(
    string? Name,
    string? Description,
    string? Category,
    decimal? Price,
    int? StockQuantity,
    bool? IsActive
);

public record ProductResponseDto(
    Guid Id,
    Guid ShopOwnerId,
    string ShopName,
    string Name,
    string Description,
    string Category,
    string? ImageUrl,
    decimal Price,
    int StockQuantity,
    bool IsActive,
    double Rating
);

public record AddToCartDto(
    Guid ProductId,
    int Quantity
);

public record CartResponseDto(
    Guid CartId,
    IEnumerable<CartItemDto> Items,
    decimal TotalAmount
);

public record CartItemDto(
    Guid ProductId,
    string ProductName,
    string? ImageUrl,
    decimal UnitPrice,
    int Quantity,
    decimal SubTotal
);

public record CheckoutDto(
    Guid DeliveryAddressId,
    string PaymentMethod
);
