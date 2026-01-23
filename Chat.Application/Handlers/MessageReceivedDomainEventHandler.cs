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
        var messageDto = new MessageDto
        {
            Id = message.Id,
            CreatedOn = message.CreatedOn,
            SenderId = message.SenderId,
            ReceiverId = message.ReceiverId,
            ChatId = message.ChatId,
            CipherText = message.CipherText,
            Nonce = message.Nonce,
            Signature = message.Signature
        };
        
        await _notifier.NotifyAsync(NotificationCode.MessageReceived, message.ReceiverId.ToString(), messageDto);
    }
}