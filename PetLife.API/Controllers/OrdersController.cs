using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PetLife.Application.DTOs.Common;
using PetLife.Application.DTOs.Order;
using PetLife.Application.Interfaces.Services;
using System.Security.Claims;

namespace PetLife.API.Controllers;

[ApiController]
[Route("api/orders")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orders;
    public OrdersController(IOrderService orders) => _orders = orders;
    private Guid CurrentUserId => Guid.Parse(
        User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub") ?? throw new Exception());

    [HttpGet("my")]
    public async Task<ActionResult<ApiResponse<IEnumerable<OrderResponseDto>>>> GetMyOrders()
        => Ok(ApiResponse<IEnumerable<OrderResponseDto>>.Ok(await _orders.GetMyOrdersAsync(CurrentUserId)));

    [HttpGet("shop")]
    [Authorize(Roles = "ShopOwner")]
    public async Task<ActionResult<ApiResponse<IEnumerable<OrderResponseDto>>>> GetShopOrders()
        => Ok(ApiResponse<IEnumerable<OrderResponseDto>>.Ok(await _orders.GetShopOrdersAsync(CurrentUserId)));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ApiResponse<OrderResponseDto>>> GetOrder(Guid id)
        => Ok(ApiResponse<OrderResponseDto>.Ok(await _orders.GetOrderByIdAsync(id)));

    [HttpPatch("{id:guid}/status")]
    [Authorize(Roles = "ShopOwner")]
    public async Task<ActionResult<ApiResponse<OrderResponseDto>>> UpdateStatus(Guid id, [FromBody] UpdateOrderStatusDto dto)
        => Ok(ApiResponse<OrderResponseDto>.Ok(await _orders.UpdateOrderStatusAsync(id, CurrentUserId, dto)));

    [HttpPost("{id:guid}/assign-delivery")]
    [Authorize(Roles = "ShopOwner")]
    public async Task<ActionResult<ApiResponse<OrderResponseDto>>> AssignDelivery(Guid id, [FromBody] AssignDeliveryDto dto)
        => Ok(ApiResponse<OrderResponseDto>.Ok(await _orders.AssignDeliveryAsync(id, CurrentUserId, dto)));
}
