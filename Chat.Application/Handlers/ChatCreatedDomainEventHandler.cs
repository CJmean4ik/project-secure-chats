using Chat.Application.DTO;
using Chat.Domain.Events;
using Chat.Infrastructure.Notifications;
using MediatR;

namespace Chat.Application.Handlers;

public sealed class ChatCreatedDomainEventHandler : INotificationHandler<ChatCreatedDomainEvent>
{
    private readonly INotifier _notifier;

    public ChatCreatedDomainEventHandler(INotifier notifier)
    {
        _notifier = notifier;
    }

    public async Task Handle(ChatCreatedDomainEvent notification, CancellationToken cancellationToken)
    {
        var chat = notification.Chat;
        var personalChatSettingResult = chat.GetPersonalChatSetting(notification.ToWhomToSend);
        if (personalChatSettingResult.IsFailure) return;
        
        var personalChatSetting = personalChatSettingResult.Value!;
        var chatDto = new ChatDto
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
        
        var chatCreatedDto = new ChatCreatedDto
        {
            Chat = chatDto,
            CreatedOn = notification.CreatedOn,
            CreatorName = notification.CreatorName,
        };
        
        await _notifier.NotifyAsync(NotificationCode.ChatCreated, notification.ToWhomToSend.ToString(), chatCreatedDto);
    }
}