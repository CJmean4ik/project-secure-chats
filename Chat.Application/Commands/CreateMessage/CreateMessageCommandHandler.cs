using Chat.Application.DTO;
using Chat.Domain.Entities;
using Chat.Domain.ValueObjects;
using Chat.Infrastructure.Providers.FileProvider;
using Chat.Infrastructure.Repositories.Chat;
using Chat.Infrastructure.UnitOfWork;
using Identity.Application.Contracts;
using Shared.Commands;
using Shared.Errors;
using Shared.Extensions;
using Shared.Result;

namespace Chat.Application.Commands.CreateMessage;

public class CreateMessageCommandHandler : ICommandHandler<CreateMessageCommand, Result<MessageDto>>
{
    private readonly IUserGuardContext _guardContext;
    private readonly IChatUnitOfWork  _unitOfWork;
    private readonly IChatRepository _chatRepository;
    private readonly IFileProvider  _fileProvider;
    private Guid _currentUserId;
    
    public CreateMessageCommandHandler(IUserGuardContext guardContext, IChatUnitOfWork unitOfWork, IChatRepository chatRepository, IFileProvider fileProvider)
    {
        _guardContext = guardContext;
        _unitOfWork = unitOfWork;
        _chatRepository = chatRepository;
        _fileProvider = fileProvider;
    }

    public async Task<Result<MessageDto>> Handle(CreateMessageCommand request, CancellationToken cancellationToken)
    {
        try
        {
            await _unitOfWork.BeginTransactionAsync(cancellationToken);
            
            var chatResult = await RetrieveChat(request, cancellationToken);
            if(chatResult.IsFailure) return chatResult.MapTo<MessageDto>();
            var chat = chatResult.Value!;
            
            var result = CreateMessageWithAttachments(request, chat);
            if(result.IsFailure) return result.MapTo<MessageDto>();
            
            var message = result.Value;
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            
            foreach (var file in message.Attachments) 
            {
                var path = await _fileProvider.SaveFileAsync(file.Meta.Name, file.FlushBytes());
                file.BindRelativePath(path.Value!);
            }
            
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);
            
            var messageDto = new MessageDto
            {
                Id = chat.Id,
                SenderId = message.SenderId,
                ReceiverId = message.ReceiverId,
                ChatId = chat.Id,
                CipherText = message.CipherText,
                Nonce = message.Nonce,
                Signature = message.Signature,
                CreatedOn = message.CreatedOn,
                Attachments = message.Attachments.Select(s => new FileMessageDto
                {
                    Id = s.Id,
                    Mime = s.Meta.Mime,
                    Nonce = s.Nonce,
                    Tag = s.Tag,
                    Name = s.Meta.Name,
                    Size = s.Meta.Size
                }).ToList()
            };
            
            return Result<MessageDto>.Success(messageDto);
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            return Result<MessageDto>.Failure(ErrorBuilder.CreateApplication("Помилка створення повідомлення.", ex.Message));
        }
    }

    private Result<Message> CreateMessageWithAttachments(CreateMessageCommand request, Domain.Aggregates.Chat chat)
    {
        var result = chat.CreateMessage(_currentUserId, request.CipherText, request.Nonce, request.Signature);
        if (result.IsFailure) return result;
            
        var message = result.Value!;
        var prepareResult = PrepareMessageAttachments(request, message);
        if(prepareResult.IsFailure) return prepareResult.MapTo<Message>();
        return result;
    }
    
    private async Task<Result<Domain.Aggregates.Chat>> RetrieveChat(CreateMessageCommand request, CancellationToken cancellationToken)
    {
        var currentUserIdResult = _guardContext.GetCurrentUserId();
        if (currentUserIdResult.IsFailure) return currentUserIdResult.MapTo<Domain.Aggregates.Chat>();
        _currentUserId = currentUserIdResult.Value;
        var spec =  Domain.Aggregates.Chat.Specs.GetChatByIdSpecification(request.ChatId);
        var chatResult = await _chatRepository.GetChatBySpecificationAsync(spec, cancellationToken);
        return chatResult;
    }

    private Result PrepareMessageAttachments(CreateMessageCommand request, Message message)
    {
        if(request.Attachments == null || request.Attachments.Count == 0) return Result.Success();
        
        foreach (var attachment in request.Attachments)
        {
            var extension = Path.GetExtension(attachment.FileName);
            var fileMetaResult = FileMeta.Create(attachment.FileName, attachment.Size, attachment.Mime, extension);
            if (fileMetaResult.IsFailure)
            {
                return fileMetaResult.MapTo<List<FileMessageDto>>();
            }
            
            var meta = fileMetaResult.Value!;
            var fileResult = message.AttachFile(attachment.Nonce, attachment.Tag, meta);
            if (fileResult.IsFailure)
            {
                return fileResult.MapTo<List<FileMessageDto>>();
            }

            var file = fileResult.Value!;
            var relativePath = _fileProvider.GetRelativePath(meta.Name);
            file.BindRelativePath(relativePath);
            file.BindTempBytes(attachment.CipherByte);
        }
        
        return Result.Success();
    }
}

