using Chat.Application.DTO;
using Chat.Infrastructure.Repositories.Chat;
using Chat.Infrastructure.UnitOfWork;
using Identity.Application.Contracts;
using Shared.Commands;
using Shared.Extensions;
using Shared.Result;

namespace Chat.Application.Commands.CreateMessage;

public class CreateMessageCommandHandler : ICommandHandler<CreateMessageCommand, Result<MessageDto>>
{
    private readonly IUserGuardContext _guardContext;
    private readonly IChatUnitOfWork  _unitOfWork;
    private readonly IChatRepository _chatRepository;


    public CreateMessageCommandHandler(IUserGuardContext guardContext, IChatUnitOfWork unitOfWork, IChatRepository chatRepository)
    {
        _guardContext = guardContext;
        _unitOfWork = unitOfWork;
        _chatRepository = chatRepository;
    }

    public async Task<Result<MessageDto>> Handle(CreateMessageCommand request, CancellationToken cancellationToken)
    {
        var currentUserIdResult = _guardContext.GetCurrentUserId();
        if (currentUserIdResult.IsFailure) return currentUserIdResult.MapTo<MessageDto>();
        
        var spec =  Domain.Aggregates.Chat.Specs.GetChatByIdSpecification(request.ChatId);
        var chatResult = await _chatRepository.GetChatBySpecificationAsync(spec, cancellationToken);
        if (chatResult.IsFailure) return chatResult.MapTo<MessageDto>();

        var chat = chatResult.Value!;
        var result = chat.CreateMessage(currentUserIdResult.Value, request.CipherText, request.Nonce, request.Signature);
        if (result.IsFailure) return result.MapTo<MessageDto>();

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        var message = result.Value!;
        var messageDto = new MessageDto
        {
            Id = chat.Id,
            SenderId = message.SenderId,
            ReceiverId = message.ReceiverId,
            ChatId = chat.Id,
            CipherText = message.CipherText,
            Nonce = message.Nonce,
            Signature = message.Signature,
            CreatedOn = message.CreatedOn
        };
        
        return Result<MessageDto>.Success(messageDto);
    }
}