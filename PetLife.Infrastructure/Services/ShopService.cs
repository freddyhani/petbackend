using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using PetLife.Application.DTOs.Order;
using PetLife.Application.DTOs.Shop;
using PetLife.Application.Interfaces.Repositories;
using PetLife.Application.Interfaces.Services;
using PetLife.Domain.Entities;
using PetLife.Domain.Enums;
using PetLife.Infrastructure.Persistence;

namespace PetLife.Infrastructure.Services;

public class ShopService : IShopService
{
    private readonly IShopRepository _products;
    private readonly IOrderRepository _orders;
    private readonly IImageService _images;
    private readonly IMapper _mapper;
    private readonly AppDbContext _db;

    public ShopService(IShopRepository products, IOrderRepository orders,
        IImageService images, IMapper mapper, AppDbContext db)
    {
        _products = products;
        _orders = orders;
        _images = images;
        _mapper = mapper;
        _db = db;
    }

    // ─── Products ───────────────────────────────────────────────────────────────

    public async Task<ProductResponseDto> CreateProductAsync(Guid shopOwnerId, CreateProductDto dto)
    {
        var shop = await _db.ShopOwners.FirstOrDefaultAsync(s => s.UserId == shopOwnerId)
            ?? throw new KeyNotFoundException("Shop profile not found.");

        var product = new Product
        {
            ShopOwnerId = shop.Id,
            Name = dto.Name,
            Description = dto.Description,
            Category = dto.Category,
            Price = dto.Price,
            StockQuantity = dto.StockQuantity
        };
        await _products.AddAsync(product);
        await _products.SaveChangesAsync();
        return _mapper.Map<ProductResponseDto>(product);
    }

    public async Task<ProductResponseDto> UpdateProductAsync(Guid productId, Guid shopOwnerId, UpdateProductDto dto)
    {
        var product = await _products.GetByIdAsync(productId) ?? throw new KeyNotFoundException();
        var shop = await _db.ShopOwners.FirstOrDefaultAsync(s => s.UserId == shopOwnerId);
        if (shop == null || product.ShopOwnerId != shop.Id) throw new UnauthorizedAccessException();

        if (dto.Name != null) product.Name = dto.Name;
        if (dto.Description != null) product.Description = dto.Description;
        if (dto.Category != null) product.Category = dto.Category;
        if (dto.Price.HasValue) product.Price = dto.Price.Value;
        if (dto.StockQuantity.HasValue) product.StockQuantity = dto.StockQuantity.Value;
        if (dto.IsActive.HasValue) product.IsActive = dto.IsActive.Value;
        product.UpdatedAt = DateTime.UtcNow;

        _products.Update(product);
        await _products.SaveChangesAsync();
        return _mapper.Map<ProductResponseDto>(product);
    }

    public async Task DeleteProductAsync(Guid productId, Guid shopOwnerId)
    {
        var product = await _products.GetByIdAsync(productId) ?? throw new KeyNotFoundException();
        var shop = await _db.ShopOwners.FirstOrDefaultAsync(s => s.UserId == shopOwnerId);
        if (shop == null || product.ShopOwnerId != shop.Id) throw new UnauthorizedAccessException();
        product.IsDeleted = true;
        _products.Update(product);
        await _products.SaveChangesAsync();
    }

    public async Task<ProductResponseDto> GetProductAsync(Guid productId)
    {
        var product = await _products.GetProductWithDetailsAsync(productId) ?? throw new KeyNotFoundException();
        return _mapper.Map<ProductResponseDto>(product);
    }

    public async Task<IEnumerable<ProductResponseDto>> GetProductsAsync(string? category, string? keyword, decimal? maxPrice)
    {
        var products = await _products.SearchProductsAsync(category, keyword, maxPrice);
        return _mapper.Map<IEnumerable<ProductResponseDto>>(products);
    }

    public async Task<IEnumerable<ProductResponseDto>> GetShopProductsAsync(Guid shopOwnerId)
    {
        var shop = await _db.ShopOwners.FirstOrDefaultAsync(s => s.UserId == shopOwnerId);
        if (shop == null) return [];
        var products = await _products.GetProductsByShopAsync(shop.Id);
        return _mapper.Map<IEnumerable<ProductResponseDto>>(products);
    }

    public async Task<string> UploadProductImageAsync(Guid productId, Guid shopOwnerId, Stream imageStream, string fileName)
    {
        var product = await _products.GetByIdAsync(productId) ?? throw new KeyNotFoundException();
        var ext = Path.GetExtension(fileName);
        var url = await _images.UploadImageAsync(imageStream, "products", $"{productId}{ext}");
        product.ImageUrl = url;
        _products.Update(product);
        await _products.SaveChangesAsync();
        return url;
    }

    // ─── Cart ───────────────────────────────────────────────────────────────────

    public async Task<CartResponseDto> GetCartAsync(Guid userId)
    {
        var cart = await _db.Carts.Include(c => c.Items).ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(c => c.UserId == userId);
        if (cart == null) return new CartResponseDto(Guid.Empty, [], 0);
        return MapCart(cart);
    }

    public async Task<CartResponseDto> AddToCartAsync(Guid userId, AddToCartDto dto)
    {
        var cart = await _db.Carts.Include(c => c.Items)
            .FirstOrDefaultAsync(c => c.UserId == userId);
        if (cart == null)
        {
            cart = new Cart { UserId = userId };
            await _db.Carts.AddAsync(cart);
        }

        var existing = cart.Items.FirstOrDefault(i => i.ProductId == dto.ProductId);
        if (existing != null)
            existing.Quantity += dto.Quantity;
        else
            cart.Items.Add(new CartItem { CartId = cart.Id, ProductId = dto.ProductId, Quantity = dto.Quantity });

        await _db.SaveChangesAsync();

        var refreshed = await _db.Carts.Include(c => c.Items).ThenInclude(i => i.Product)
            .FirstAsync(c => c.UserId == userId);
        return MapCart(refreshed);
    }

    public async Task<CartResponseDto> UpdateCartItemAsync(Guid userId, Guid cartItemId, int quantity)
    {
        var item = await _db.CartItems.Include(i => i.Cart)
            .FirstOrDefaultAsync(i => i.Id == cartItemId && i.Cart.UserId == userId)
            ?? throw new KeyNotFoundException();
        if (quantity <= 0)
            _db.CartItems.Remove(item);
        else
            item.Quantity = quantity;
        await _db.SaveChangesAsync();
        return await GetCartAsync(userId);
    }

    public async Task RemoveFromCartAsync(Guid userId, Guid cartItemId)
    {
        var item = await _db.CartItems.Include(i => i.Cart)
            .FirstOrDefaultAsync(i => i.Id == cartItemId && i.Cart.UserId == userId)
            ?? throw new KeyNotFoundException();
        _db.CartItems.Remove(item);
        await _db.SaveChangesAsync();
    }

    // ─── Checkout ───────────────────────────────────────────────────────────────

    public async Task<OrderResponseDto> CheckoutAsync(Guid userId, CheckoutDto dto)
    {
        var cart = await _db.Carts.Include(c => c.Items).ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(c => c.UserId == userId)
            ?? throw new InvalidOperationException("Cart is empty.");

        if (!cart.Items.Any()) throw new InvalidOperationException("Cart is empty.");

        // Group by shop – create one order per shop
        var grouped = cart.Items.GroupBy(i => i.Product.ShopOwnerId);
        Order? lastOrder = null;

        foreach (var group in grouped)
        {
            var order = new Order
            {
                UserId = userId,
                ShopOwnerId = group.Key,
                DeliveryAddressId = dto.DeliveryAddressId,
                TotalAmount = group.Sum(i => i.Product.Price * i.Quantity)
            };

            order.OrderItems = group.Select(i => new OrderItem
            {
                OrderId = order.Id,
                ProductId = i.ProductId,
                Quantity = i.Quantity,
                UnitPrice = i.Product.Price
            }).ToList();

            order.Payment = new PaymentTransaction
            {
                OrderId = order.Id,
                UserId = userId,
                PaymentMethod = dto.PaymentMethod,
                Amount = order.TotalAmount,
                Status = PaymentStatus.Pending
            };

            // Decrement stock
            foreach (var item in group)
            {
                item.Product.StockQuantity = Math.Max(0, item.Product.StockQuantity - item.Quantity);
            }

            await _db.Orders.AddAsync(order);
            lastOrder = order;
        }

        _db.CartItems.RemoveRange(cart.Items);
        await _db.SaveChangesAsync();

        var full = await _orders.GetOrderWithDetailsAsync(lastOrder!.Id);
        return _mapper.Map<OrderResponseDto>(full!);
    }

    private CartResponseDto MapCart(Cart cart)
    {
        var items = _mapper.Map<IList<CartItemDto>>(cart.Items);
        var total = items.Sum(i => i.SubTotal);
        return new CartResponseDto(cart.Id, items, total);
    }
}

// ─── InventoryService ────────────────────────────────────────────────────────────
public class InventoryService : IInventoryService
{
    private readonly IShopRepository _products;
    private readonly IMapper _mapper;
    private readonly AppDbContext _db;

    public InventoryService(IShopRepository products, IMapper mapper, AppDbContext db)
    { _products = products; _mapper = mapper; _db = db; }

    public async Task<ProductResponseDto> UpdateStockAsync(Guid productId, Guid shopOwnerId, int newQuantity)
    {
        var product = await _products.GetByIdAsync(productId) ?? throw new KeyNotFoundException();
        var shop = await _db.ShopOwners.FirstOrDefaultAsync(s => s.UserId == shopOwnerId);
        if (shop == null || product.ShopOwnerId != shop.Id) throw new UnauthorizedAccessException();
        product.StockQuantity = newQuantity;
        product.UpdatedAt = DateTime.UtcNow;
        _products.Update(product);
        await _products.SaveChangesAsync();
        return _mapper.Map<ProductResponseDto>(product);
    }

    public async Task<IEnumerable<ProductResponseDto>> GetLowStockProductsAsync(Guid shopOwnerId, int threshold = 5)
    {
        var shop = await _db.ShopOwners.FirstOrDefaultAsync(s => s.UserId == shopOwnerId);
        if (shop == null) return [];
        var products = await _products.FindAsync(p => p.ShopOwnerId == shop.Id && p.StockQuantity <= threshold);
        return _mapper.Map<IEnumerable<ProductResponseDto>>(products);
    }
}

// ─── OrderService ────────────────────────────────────────────────────────────────
public class OrderService : IOrderService
{
    private readonly IOrderRepository _orders;
    private readonly IMapper _mapper;
    private readonly AppDbContext _db;

    public OrderService(IOrderRepository orders, IMapper mapper, AppDbContext db)
    { _orders = orders; _mapper = mapper; _db = db; }

    public async Task<IEnumerable<OrderResponseDto>> GetMyOrdersAsync(Guid userId)
        => _mapper.Map<IEnumerable<OrderResponseDto>>(await _orders.GetOrdersByUserAsync(userId));

    public async Task<IEnumerable<OrderResponseDto>> GetShopOrdersAsync(Guid shopOwnerId)
    {
        var shop = await _db.ShopOwners.FirstOrDefaultAsync(s => s.UserId == shopOwnerId);
        if (shop == null) return [];
        return _mapper.Map<IEnumerable<OrderResponseDto>>(await _orders.GetOrdersByShopAsync(shop.Id));
    }

    public async Task<OrderResponseDto> GetOrderByIdAsync(Guid orderId)
        => _mapper.Map<OrderResponseDto>(await _orders.GetOrderWithDetailsAsync(orderId)
            ?? throw new KeyNotFoundException());

    public async Task<OrderResponseDto> UpdateOrderStatusAsync(Guid orderId, Guid shopOwnerId, UpdateOrderStatusDto dto)
    {
        var order = await _orders.GetByIdAsync(orderId) ?? throw new KeyNotFoundException();
        var shop = await _db.ShopOwners.FirstOrDefaultAsync(s => s.UserId == shopOwnerId);
        if (shop == null || order.ShopOwnerId != shop.Id) throw new UnauthorizedAccessException();

        if (Enum.TryParse<Domain.Enums.OrderStatus>(dto.Status, true, out var status))
            order.Status = status;
        if (dto.TrackingNumber != null) order.TrackingNumber = dto.TrackingNumber;
        order.UpdatedAt = DateTime.UtcNow;
        _orders.Update(order);
        await _orders.SaveChangesAsync();
        return _mapper.Map<OrderResponseDto>(order);
    }

    public async Task<OrderResponseDto> AssignDeliveryAsync(Guid orderId, Guid shopOwnerId, AssignDeliveryDto dto)
    {
        var order = await _orders.GetByIdAsync(orderId) ?? throw new KeyNotFoundException();
        var shop = await _db.ShopOwners.FirstOrDefaultAsync(s => s.UserId == shopOwnerId);
        if (shop == null || order.ShopOwnerId != shop.Id) throw new UnauthorizedAccessException();

        order.TrackingNumber = dto.TrackingNumber;
        order.ExpectedDeliveryDate = dto.ExpectedDeliveryDate;
        order.Status = Domain.Enums.OrderStatus.Shipped;
        order.UpdatedAt = DateTime.UtcNow;
        _orders.Update(order);
        await _orders.SaveChangesAsync();
        return _mapper.Map<OrderResponseDto>(order);
    }
}
