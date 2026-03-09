using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace PetLife.API.Hubs;

/// <summary>
/// Real-time hub for pet matchmaking chat between owners.
/// Room is identified by matchRequestId.
/// </summary>
[Authorize]
public class PetMatchHub : Hub
{
    public async Task JoinMatchRoom(string matchRequestId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, matchRequestId);
        await Clients.Group(matchRequestId).SendAsync("UserJoined", Context.UserIdentifier);
    }

    public async Task SendMessage(string matchRequestId, string message)
    {
        await Clients.Group(matchRequestId).SendAsync("ReceiveMessage", new
        {
            SenderId = Context.UserIdentifier,
            Message = message,
            SentAt = DateTime.UtcNow
        });
    }

    public async Task SendMatchNotification(string targetUserId, string message)
        => await Clients.User(targetUserId).SendAsync("MatchNotification", message);

    public async Task LeaveMatchRoom(string matchRequestId)
        => await Groups.RemoveFromGroupAsync(Context.ConnectionId, matchRequestId);
}
