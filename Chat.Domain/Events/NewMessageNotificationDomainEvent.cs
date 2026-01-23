using Shared.Events;

namespace Chat.Domain.Events;

public class NewMessageNotificationDomainEvent : IDomainEvent
{
    public Guid ChatId { get; set; }
    public Guid ReceiverId { get; set; }
    public string ChatTitle { get; set; }
    public bool IsMustPlayNotificationSound { get; set; }
    public int UnreadCount { get; set; }

    public NewMessageNotificationDomainEvent(Guid chatId, Guid receiverId, string chatTitle, bool isMustPlayNotificationSound, int unreadCount)
    {
        ChatId = chatId;
        ReceiverId = receiverId;
        ChatTitle = chatTitle;
        IsMustPlayNotificationSound = isMustPlayNotificationSound;
        UnreadCount = unreadCount;
    }
}