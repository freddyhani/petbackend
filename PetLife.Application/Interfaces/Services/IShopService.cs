using PetLife.Application.DTOs.Shop;
using PetLife.Application.DTOs.Order;

namespace PetLife.Application.Interfaces.Services;

public interface IShopService
{
    // Products
    Task<ProductResponseDto> CreateProductAsync(Guid shopOwnerId, CreateProductDto dto);
    Task<ProductResponseDto> UpdateProductAsync(Guid productId, Guid shopOwnerId, UpdateProductDto dto);
    Task DeleteProductAsync(Guid productId, Guid shopOwnerId);
    Task<ProductResponseDto> GetProductAsync(Guid productId);
    Task<IEnumerable<ProductResponseDto>> GetProductsAsync(string? category, string? keyword, decimal? maxPrice);
    Task<IEnumerable<ProductResponseDto>> GetShopProductsAsync(Guid shopOwnerId);
    Task<string> UploadProductImageAsync(Guid productId, Guid shopOwnerId, Stream imageStream, string fileName);

    // Cart
    Task<CartResponseDto> GetCartAsync(Guid userId);
    Task<CartResponseDto> AddToCartAsync(Guid userId, AddToCartDto dto);
    Task<CartResponseDto> UpdateCartItemAsync(Guid userId, Guid cartItemId, int quantity);
    Task RemoveFromCartAsync(Guid userId, Guid cartItemId);

    // Checkout
    Task<OrderResponseDto> CheckoutAsync(Guid userId, CheckoutDto dto);
}

public interface IInventoryService
{
    Task<ProductResponseDto> UpdateStockAsync(Guid productId, Guid shopOwnerId, int newQuantity);
    Task<IEnumerable<ProductResponseDto>> GetLowStockProductsAsync(Guid shopOwnerId, int threshold = 5);
}

public interface IOrderService
{
    Task<IEnumerable<OrderResponseDto>> GetMyOrdersAsync(Guid userId);
    Task<IEnumerable<OrderResponseDto>> GetShopOrdersAsync(Guid shopOwnerId);
    Task<OrderResponseDto> GetOrderByIdAsync(Guid orderId);
    Task<OrderResponseDto> UpdateOrderStatusAsync(Guid orderId, Guid shopOwnerId, UpdateOrderStatusDto dto);
    Task<OrderResponseDto> AssignDeliveryAsync(Guid orderId, Guid shopOwnerId, AssignDeliveryDto dto);
}
