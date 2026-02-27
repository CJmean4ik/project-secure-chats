using Microsoft.AspNetCore.SignalR;
using Shared.Hubs;

namespace Chat.Infrastructure.Notifications;

public sealed class ChatNotifier : INotifier
{
    private readonly IHubContext<ChatHub> _hubContext;

    public ChatNotifier(IHubContext<ChatHub> hubContext)
    {
        _hubContext = hubContext;
    }

    public async Task NotifyAsync<TData>(NotificationCode code, string group, TData data)
    { 
        await _hubContext.Clients.Group(group).SendAsync("Notification", code.ToString(), data);
    }
}