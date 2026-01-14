using Chat.Application.DTO;
using Chat.Infrastructure.Repositories.Chat;
using Chat.Infrastructure.UnitOfWork;
using Identity.Application.Contracts;
using Shared.Commands;
using Shared.Extensions;
using Shared.Result;

namespace Chat.Application.Commands.CreateChat;

public sealed class CreateChatCommandHandler : ICommandHandler<CreateChatCommand, Result<ChatDto>>
{
    private readonly IUserGuardContext _guardContext;
    private readonly IChatUnitOfWork  _unitOfWork;
    private readonly IChatRepository _chatRepository;

    public CreateChatCommandHandler(IUserGuardContext guardContext, IChatRepository chatRepository, IChatUnitOfWork  unitOfWork)
    {
        _guardContext = guardContext;
        _chatRepository = chatRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<ChatDto>> Handle(CreateChatCommand request, CancellationToken cancellationToken)
    {
        var currentUserIdResult = _guardContext.GetCurrentUserId();
        if (currentUserIdResult.IsFailure) return currentUserIdResult.MapTo<ChatDto>();
        
        var currentUserId = currentUserIdResult.Value;
        var chatResult = Domain.Aggregates.Chat.Create(currentUserId, request.RecipientId, request.CreatorName, request.RecipientName);
        if(chatResult.IsFailure) return chatResult.MapTo<ChatDto>();

        var chat = chatResult.Value!;
        await _chatRepository.AddChatAsync(chat, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var personalChatSettingResult = chat.GetPersonalChatSetting(currentUserId);
        if(personalChatSettingResult.IsFailure) return personalChatSettingResult.MapTo<ChatDto>();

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
        
        return Result<ChatDto>.Success(chatDto);
    }
}