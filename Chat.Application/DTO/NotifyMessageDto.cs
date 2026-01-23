namespace Chat.Application.DTO;

public class NotifyMessageDto
{
    public Guid ChatId { get; set; }
    public Guid ReceiverId { get; set; }
    public string ChatTitle { get; set; }
    public bool IsMustPlayNotificationSound { get; set; }
    public int UnreadCount { get; set; }
}