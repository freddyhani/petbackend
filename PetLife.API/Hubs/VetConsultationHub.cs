using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace PetLife.API.Hubs;

/// <summary>
/// Real-time hub for veterinarian consultations.
/// Clients join a room identified by consultationId.
/// </summary>
[Authorize]
public class VetConsultationHub : Hub
{
    /// <summary>Join the consultation room to start receiving messages.</summary>
    public async Task JoinConsultation(string consultationId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, consultationId);
        await Clients.Group(consultationId).SendAsync("UserJoined", Context.UserIdentifier);
    }

    /// <summary>Send a chat message within the consultation room.</summary>
    public async Task SendMessage(string consultationId, string message)
    {
        var senderId = Context.UserIdentifier ?? "unknown";
        await Clients.Group(consultationId).SendAsync("ReceiveMessage", new
        {
            SenderId = senderId,
            Message = message,
            SentAt = DateTime.UtcNow
        });
    }

    /// <summary>Leave the consultation room.</summary>
    public async Task LeaveConsultation(string consultationId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, consultationId);
        await Clients.Group(consultationId).SendAsync("UserLeft", Context.UserIdentifier);
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        await base.OnDisconnectedAsync(exception);
    }
}
