using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PetLife.Application.DTOs.Common;
using PetLife.Application.DTOs.Order;
using PetLife.Application.DTOs.Shop;
using PetLife.Application.Interfaces.Services;
using System.Security.Claims;

namespace PetLife.API.Controllers;

[ApiController]
[Route("api/shop")]
public class ShopController : ControllerBase
{
    private readonly IShopService _shop;
    private readonly IInventoryService _inventory;
    public ShopController(IShopService shop, IInventoryService inventory)
    { _shop = shop; _inventory = inventory; }

    private Guid CurrentUserId => Guid.Parse(
        User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub") ?? throw new Exception());

    // ─── Product Catalog (public) ────────────────────────────────────────────────

    [HttpGet("products")]
    public async Task<ActionResult<ApiResponse<IEnumerable<ProductResponseDto>>>> GetProducts(
        [FromQuery] string? category, [FromQuery] string? keyword, [FromQuery] decimal? maxPrice)
    {
        var result = await _shop.GetProductsAsync(category, keyword, maxPrice);
        return Ok(ApiResponse<IEnumerable<ProductResponseDto>>.Ok(result));
    }

    [HttpGet("products/{id:guid}")]
    public async Task<ActionResult<ApiResponse<ProductResponseDto>>> GetProduct(Guid id)
        => Ok(ApiResponse<ProductResponseDto>.Ok(await _shop.GetProductAsync(id)));

    // ─── Shop Owner Product Management ───────────────────────────────────────────

    [HttpPost("products")]
    [Authorize(Roles = "ShopOwner")]
    public async Task<ActionResult<ApiResponse<ProductResponseDto>>> CreateProduct([FromBody] CreateProductDto dto)
        => Ok(ApiResponse<ProductResponseDto>.Ok(await _shop.CreateProductAsync(CurrentUserId, dto)));

    [HttpPut("products/{id:guid}")]
    [Authorize(Roles = "ShopOwner")]
    public async Task<ActionResult<ApiResponse<ProductResponseDto>>> UpdateProduct(Guid id, [FromBody] UpdateProductDto dto)
        => Ok(ApiResponse<ProductResponseDto>.Ok(await _shop.UpdateProductAsync(id, CurrentUserId, dto)));

    [HttpDelete("products/{id:guid}")]
    [Authorize(Roles = "ShopOwner")]
    public async Task<ActionResult<ApiResponse<string>>> DeleteProduct(Guid id)
    {
        await _shop.DeleteProductAsync(id, CurrentUserId);
        return Ok(ApiResponse<string>.Ok("Product deleted."));
    }

    [HttpPost("products/{id:guid}/image")]
    [Authorize(Roles = "ShopOwner")]
    public async Task<ActionResult<ApiResponse<string>>> UploadImage(Guid id, IFormFile image)
    {
        using var stream = image.OpenReadStream();
        return Ok(ApiResponse<string>.Ok(await _shop.UploadProductImageAsync(id, CurrentUserId, stream, image.FileName)));
    }

    [HttpGet("my-products")]
    [Authorize(Roles = "ShopOwner")]
    public async Task<ActionResult<ApiResponse<IEnumerable<ProductResponseDto>>>> GetMyProducts()
        => Ok(ApiResponse<IEnumerable<ProductResponseDto>>.Ok(await _shop.GetShopProductsAsync(CurrentUserId)));

    // ─── Inventory ───────────────────────────────────────────────────────────────

    [HttpPatch("inventory/{productId:guid}/stock")]
    [Authorize(Roles = "ShopOwner")]
    public async Task<ActionResult<ApiResponse<ProductResponseDto>>> UpdateStock(Guid productId, [FromQuery] int quantity)
        => Ok(ApiResponse<ProductResponseDto>.Ok(await _inventory.UpdateStockAsync(productId, CurrentUserId, quantity)));

    [HttpGet("inventory/low-stock")]
    [Authorize(Roles = "ShopOwner")]
    public async Task<ActionResult<ApiResponse<IEnumerable<ProductResponseDto>>>> LowStock([FromQuery] int threshold = 5)
        => Ok(ApiResponse<IEnumerable<ProductResponseDto>>.Ok(await _inventory.GetLowStockProductsAsync(CurrentUserId, threshold)));

    // ─── Cart ────────────────────────────────────────────────────────────────────

    [HttpGet("cart")]
    [Authorize]
    public async Task<ActionResult<ApiResponse<CartResponseDto>>> GetCart()
        => Ok(ApiResponse<CartResponseDto>.Ok(await _shop.GetCartAsync(CurrentUserId)));

    [HttpPost("cart")]
    [Authorize]
    public async Task<ActionResult<ApiResponse<CartResponseDto>>> AddToCart([FromBody] AddToCartDto dto)
        => Ok(ApiResponse<CartResponseDto>.Ok(await _shop.AddToCartAsync(CurrentUserId, dto)));

    [HttpPatch("cart/{itemId:guid}")]
    [Authorize]
    public async Task<ActionResult<ApiResponse<CartResponseDto>>> UpdateCartItem(Guid itemId, [FromQuery] int quantity)
        => Ok(ApiResponse<CartResponseDto>.Ok(await _shop.UpdateCartItemAsync(CurrentUserId, itemId, quantity)));

    [HttpDelete("cart/{itemId:guid}")]
    [Authorize]
    public async Task<ActionResult<ApiResponse<string>>> RemoveFromCart(Guid itemId)
    {
        await _shop.RemoveFromCartAsync(CurrentUserId, itemId);
        return Ok(ApiResponse<string>.Ok("Item removed."));
    }

    // ─── Checkout ────────────────────────────────────────────────────────────────

    [HttpPost("checkout")]
    [Authorize]
    public async Task<ActionResult<ApiResponse<OrderResponseDto>>> Checkout([FromBody] CheckoutDto dto)
        => Ok(ApiResponse<OrderResponseDto>.Ok(await _shop.CheckoutAsync(CurrentUserId, dto), "Order placed."));
}
