using Shared.Events;

namespace Chat.Domain.Events;

public class MessageCreatedDomainEvent : IDomainEvent
{
    public Guid ChatId { get; set; }
    public Guid MessageId { get; set; }
    public Guid SenderId { get; set; }
    public Guid ReceiverId { get; set; }
    
    public string CipherText { get; set; }
    public string Nonce { get; set; }
    public string Signature  { get; set; }

    public DateTime CreatedOn { get; set; }

    public MessageCreatedDomainEvent(Guid chatId, Guid messageId, Guid senderId, Guid receiverId, string cipherText, string nonce, string signature, DateTime createdOn)
    {
        ChatId = chatId;
        MessageId = messageId;
        SenderId = senderId;
        ReceiverId = receiverId;
        CipherText = cipherText;
        Nonce = nonce;
        Signature = signature;
        CreatedOn = createdOn;
    }
}