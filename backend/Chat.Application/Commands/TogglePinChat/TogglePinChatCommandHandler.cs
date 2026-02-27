using Chat.Infrastructure.Repositories.Chat;
using Chat.Infrastructure.UnitOfWork;
using Identity.Application.Contracts;
using Shared.Commands;
using Shared.Extensions;
using Shared.Result;

namespace Chat.Application.Commands.TogglePinChat;

public class TogglePinChatCommandHandler : ICommandHandler<TogglePinChatCommand, Result>
{
    private readonly IUserGuardContext _guardContext;
    private readonly IChatRepository _chatRepository;
    private readonly IChatUnitOfWork _unitOfWork;

    public TogglePinChatCommandHandler(IUserGuardContext guardContext, IChatRepository chatRepository, IChatUnitOfWork unitOfWork)
    {
        _guardContext = guardContext;
        _chatRepository = chatRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(TogglePinChatCommand request, CancellationToken cancellationToken)
    {
        var currentUserIdResult = _guardContext.GetCurrentUserId();
        if (currentUserIdResult.IsFailure) return currentUserIdResult.MapTo();
        
        var spec =  Domain.Aggregates.Chat.Specs.GetChatByIdSpecification(request.ChatId);
        var chatResult = await _chatRepository.GetChatBySpecificationAsync(spec, cancellationToken);
        if (chatResult.IsFailure) return chatResult.MapTo();

        var chat = chatResult.Value!;

        var updateResult = chat.TogglePinForMe(currentUserIdResult.Value);
        if (updateResult.IsFailure) return updateResult; 
        
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}