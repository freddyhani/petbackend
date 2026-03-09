namespace PetLife.Application.DTOs.Order;

public record OrderResponseDto(
    Guid Id,
    Guid UserId,
    string ShopName,
    string Status,
    decimal TotalAmount,
    string? TrackingNumber,
    DateTime CreatedAt,
    IEnumerable<OrderItemDto> Items
);

public record OrderItemDto(
    Guid ProductId,
    string ProductName,
    int Quantity,
    decimal UnitPrice,
    decimal SubTotal
);

public record UpdateOrderStatusDto(
    string Status,
    string? TrackingNumber
);

public record AssignDeliveryDto(
    string TrackingNumber,
    DateTime ExpectedDeliveryDate
);
