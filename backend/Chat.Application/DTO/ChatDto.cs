using Chat.Domain.Entities;

namespace Chat.Application.DTO;

public class ChatDto
{
    public Guid ChatId { get; set; }
    public string Title { get; set; }
    public Guid CreatorId { get; set; }
    public Guid RecipientId { get; set; }
    public bool IsMuted { get; set; }
    public bool IsPinned { get; set; }
    public int UnreadCount { get; set; }
    public DateTime LastMessageAt { get; set; }
    public Guid LastMessageBy { get; set; }


    public static ChatDto MapFrom(Domain.Aggregates.Chat chat, PersonalChatSetting personalChatSetting)
    { 
        return new ChatDto
        {
            ChatId = chat!.Id,
            LastMessageAt = chat.LastMessageAt ?? DateTime.MinValue,
            LastMessageBy = chat.LastMessageBy ?? Guid.Empty,
            Title = personalChatSetting.Title,
            CreatorId = chat.CreatorId,
            RecipientId = chat.RecipientId,
            IsMuted = personalChatSetting.IsMuted,
            IsPinned = personalChatSetting.IsPinned,
            UnreadCount = personalChatSetting.UnreadCount,
        };
    }
}