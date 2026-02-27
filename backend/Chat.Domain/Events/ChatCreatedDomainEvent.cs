using Shared.Events;

namespace Chat.Domain.Events;

public class ChatCreatedDomainEvent : IDomainEvent
{
    public string CreatorName { get; set; }
    public DateTime CreatedOn { get; set; }
    public Guid ToWhomToSend { get; set; }
    public Aggregates.Chat Chat { get; set; }
    
    public ChatCreatedDomainEvent(Aggregates.Chat chat, string creatorName)
    {
        Chat = chat;
        CreatorName = creatorName;
        CreatedOn = chat.CreatedOn;
        ToWhomToSend = chat.RecipientId;
    }
}