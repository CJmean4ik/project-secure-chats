using Chat.Domain.Entities;
using Shared.Events;

namespace Chat.Domain.Events;

public class MessageReceivedDomainEvent : IDomainEvent
{
    public Message Message { get; set; }
    
    public MessageReceivedDomainEvent(Message message)
    {
        Message = message;
    }
}