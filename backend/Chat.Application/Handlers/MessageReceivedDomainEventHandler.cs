using Chat.Application.DTO;
using Chat.Domain.Events;
using Chat.Infrastructure.Notifications;
using MediatR;

namespace Chat.Application.Handlers;

public class MessageReceivedDomainEventHandler : INotificationHandler<MessageReceivedDomainEvent>
{
    private readonly INotifier _notifier;

    public MessageReceivedDomainEventHandler(INotifier notifier)
    {
        _notifier = notifier;
    }

    public async Task Handle(MessageReceivedDomainEvent notification, CancellationToken cancellationToken)
    {
        var message = notification.Message;
        var messageDto = MessageDto.MapFrom(message);
        
        await _notifier.NotifyAsync(NotificationCode.MessageReceived, message.ReceiverId.ToString(), messageDto);
    }
}