using System.Collections.Concurrent;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using Notification.Contracts.Dtos;
using Serilog;

namespace Notification.Hubs;

public class MessageNotificationHub(ILogger<MessageNotificationHub> logger) : Hub
{
    private const int HistorySize = 10;
    private const int MaxTitleLength = 100;
    private const int MaxMessageLength = 500;
    // Connection id -> user id, because one user can have several tabs open.
    private static readonly ConcurrentDictionary<string, string> Connections = new();
    private static readonly List<NotificationMessageDto> NotificationMessages = [];
    
    public override async Task OnConnectedAsync()
    {
        logger.LogInformation("New user connected to NotificationHub");
        await base.OnConnectedAsync();
        Connections[Context.ConnectionId] = Context.User?.FindFirst("userId")?.Value ?? Context.ConnectionId;
        await Clients.Caller.SendAsync("notificationHistory", GetHistory());
        await Clients.All.SendAsync("liveUserUpdater", CountLiveUsers());
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        logger.LogInformation("User disconnected from NotificationHub");
        Connections.TryRemove(Context.ConnectionId, out _);
        await Clients.All.SendAsync("liveUserUpdater", CountLiveUsers());
    }

    [Authorize(Policy = "PublisherPolicy")]
    public async Task PublishNotification(NotificationMessageDto message)
    {
        message.Title = message.Title?.Trim() ?? string.Empty;
        message.Message = message.Message?.Trim() ?? string.Empty;
        if (message.Title.Length is 0 or > MaxTitleLength || message.Message.Length is 0 or > MaxMessageLength)
        {
            throw new HubException($"A title (up to {MaxTitleLength} characters) and a message (up to {MaxMessageLength} characters) are required.");
        }

        // Taken from the login and the server clock, so a client cannot pretend to be someone else.
        message.User = Context.User?.FindFirst("userName")?.Value ?? string.Empty;
        message.PublishedAt = DateTime.UtcNow;

        lock (NotificationMessages)
        {
            NotificationMessages.Add(message);
            if (NotificationMessages.Count > HistorySize)
            {
                NotificationMessages.RemoveAt(0);
            }
        }
        await Clients.All.SendAsync("notificationMessageUpdater", message);
    }

    private static int CountLiveUsers() => Connections.Values.Distinct().Count();

    private static NotificationMessageDto[] GetHistory()
    {
        lock (NotificationMessages)
        {
            return [.. NotificationMessages];
        }
    }
}