using Chat.Application.DTO;
using Chat.Domain.Entities;
using Chat.Infrastructure.Repositories.Message;
using Identity.Application.Contracts;
using Shared.Abstractions;
using Shared.Queries;
using Shared.Result;

namespace Chat.Application.Queries.GetMessage;

public class GetMessageQueryHandler : IQueryHandler<GetMessageQuery, Result<PaginationList<MessageDto>>>
{
    private readonly IMessageRepository _messageRepository;
    private readonly IUserGuardContext _userGuardContext;

    public GetMessageQueryHandler(IMessageRepository messageRepository, IUserGuardContext userGuardContext)
    {
        _messageRepository = messageRepository;
        _userGuardContext = userGuardContext;
    }

    public async Task<Result<PaginationList<MessageDto>>> Handle(GetMessageQuery request, CancellationToken cancellationToken)
    {
        var spec = Message.Specs.GetMessageByChatIdSpecification(request.ChatId);
        var totalMessage = await _messageRepository.GetTotalMessagesAsync(spec, cancellationToken);
        var messages = await _messageRepository.GetMessagesBySpecificationAsync(spec, request.Page, request.PageSize, cancellationToken);

        var messageDtoList = messages.Select(s => new MessageDto
        {
            Id = s.Id,
            SenderId = s.SenderId,
            ReceiverId = s.ReceiverId,
            ChatId = s.ChatId,
            CipherText = s.CipherText,
            Nonce = s.Nonce,
            Signature = s.Signature,
            CreatedOn = s.CreatedOn,
            Attachments = s.Attachments.Select(f => new FileMessageDto
            {
                Id = f.Id,
                Mime = f.Meta.Mime,
                Name = f.Meta.Name,
                Nonce = f.Nonce,
                Size = f.Meta.Size,
                Tag =  f.Tag,
            }).ToList()
        }).ToList();

        var paginatedList = new PaginationList<MessageDto>(request.Page, request.PageSize, messageDtoList, totalMessage);
        return Result<PaginationList<MessageDto>>.Success(paginatedList);
    }
}