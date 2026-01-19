using Chat.Domain.Events;
using MediatR;

namespace Chat.Application.Handlers;

public sealed class ChatCreatedDomainEventHandler : INotificationHandler<ChatCreatedDomainEvent>
{
    public Task Handle(ChatCreatedDomainEvent notification, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}