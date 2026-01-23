using Chat.Application.DTO;
using Chat.Domain.Events;
using Chat.Infrastructure.Notifications;
using MediatR;

namespace Chat.Application.Handlers;

public class NewMessageNotificationDomainEventHandler : INotificationHandler<NewMessageNotificationDomainEvent>
{
    private readonly INotifier _notifier;

    public NewMessageNotificationDomainEventHandler(INotifier notifier)
    {
        _notifier = notifier;
    }

    public async Task Handle(NewMessageNotificationDomainEvent notification, CancellationToken cancellationToken)
    {
        var dto = new NotifyMessageDto
        {
            ChatId = notification.ChatId,
            ReceiverId = notification.ReceiverId,
            ChatTitle = notification.ChatTitle,
            IsMustPlayNotificationSound = notification.IsMustPlayNotificationSound,
            UnreadCount = notification.UnreadCount
        };
        
        await _notifier.NotifyAsync(NotificationCode.NewMessageNotification, notification.ReceiverId.ToString(), dto);
    }
}