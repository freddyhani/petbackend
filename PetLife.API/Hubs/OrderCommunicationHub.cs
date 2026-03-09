using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace PetLife.API.Hubs;

/// <summary>
/// Real-time hub for order status updates.
/// Shops push status events; customers receive them in their personal channel.
/// </summary>
[Authorize]
public class OrderCommunicationHub : Hub
{
    /// <summary>Subscribe to order updates for a specific order.</summary>
    public async Task SubscribeToOrder(string orderId)
        => await Groups.AddToGroupAsync(Context.ConnectionId, $"order-{orderId}");

    /// <summary>Shop owner broadcasts order status update.</summary>
    public async Task BroadcastOrderStatus(string orderId, string status, string? trackingNumber)
        => await Clients.Group($"order-{orderId}").SendAsync("OrderStatusUpdated", new
        {
            OrderId = orderId,
            Status = status,
            TrackingNumber = trackingNumber,
            UpdatedAt = DateTime.UtcNow
        });

    /// <summary>Send a direct message to a customer about their order.</summary>
    public async Task ContactCustomer(string customerId, string message)
        => await Clients.User(customerId).SendAsync("ShopMessage", message);
}
