using Chat.Application.DTO;
using Chat.Infrastructure.Repositories.Chat;
using Identity.Application.Contracts;
using Shared.Abstractions;
using Shared.Extensions;
using Shared.Queries;
using Shared.Result;

namespace Chat.Application.Queries.GetChat;

public class GetChatQueryHandler : IQueryHandler<GetChatQuery, Result<PaginationList<ChatDto>>>
{
    private readonly IChatRepository _chatRepository;
    private readonly IUserGuardContext _userGuardContext;

    public GetChatQueryHandler(IChatRepository chatRepository, IUserGuardContext userGuardContext)
    {
        _chatRepository = chatRepository;
        _userGuardContext = userGuardContext;
    }

    public async Task<Result<PaginationList<ChatDto>>> Handle(GetChatQuery request, CancellationToken cancellationToken)
    {
        var userIdResult = _userGuardContext.GetCurrentUserId();
        if (userIdResult.IsFailure) return userIdResult.MapTo<PaginationList<ChatDto>>();
        
        var userId = userIdResult.Value;
        var spec = Domain.Aggregates.Chat.Specs.GetChatByUserIdSpecification(userId);
        var userChatCount = await _chatRepository.GetChatCountAsync(spec, cancellationToken);
        var chats = await _chatRepository.GetChatsListAsync(spec, request.Page, request.PageSize, cancellationToken);

        var chatDtos = chats
            .Select(chat => chat.GetPersonalChatSetting(userId))
            .Where(r => r.IsSuccess)
            .Select(r =>
            {
                var chat = r.Value!;
                return new ChatDto
                {
                    ChatId = chat.Chat!.Id,
                    LastMessageAt = chat.Chat.LastMessageAt ?? DateTime.MinValue,
                    LastMessageBy = chat.Chat.LastMessageBy ?? Guid.Empty,
                    Title = chat.Title,
                    CreatorId = chat.Chat.CreatorId,
                    RecipientId = chat.Chat.RecipientId,
                    IsMuted = chat.IsMuted,
                    IsPinned = chat.IsPinned,
                    UnreadCount = chat.UnreadCount,
                };
            })
            .ToList();

        var paginationList = new PaginationList<ChatDto>(request.Page, request.PageSize, chatDtos, userChatCount);
        return Result<PaginationList<ChatDto>>.Success(paginationList);
    }
}