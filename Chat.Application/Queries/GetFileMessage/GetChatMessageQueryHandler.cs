using Chat.Domain.Entities;
using Chat.Infrastructure.Providers.FileProvider;
using Chat.Infrastructure.Repositories.Message;
using Shared.Extensions;
using Shared.Queries;
using Shared.Result;

namespace Chat.Application.Queries.GetFileMessage;

public class GetChatMessageQueryHandler : IQueryHandler<GetChatMessageQuery, Result<byte[]>>
{
    private readonly IMessageRepository _messageRepository;
    private readonly IFileProvider _fileProvider;
    
    public GetChatMessageQueryHandler(IMessageRepository messageRepository, IFileProvider fileProvider)
    {
        _messageRepository = messageRepository;
        _fileProvider = fileProvider;
    }

    public async Task<Result<byte[]>> Handle(GetChatMessageQuery request, CancellationToken cancellationToken)
    {
        var spec = FileMessage.Spec.GetFileByIdSpecification(request.FileId);
        var result = await _messageRepository.GetFileMessageBySpecificationAsync(spec, cancellationToken);

        if (result.IsFailure) return result.MapTo<byte[]>();

        var file = result.Value!;
        var bytes = await _fileProvider.GetFileContentAsync(file.RelativePath);
        return bytes;
    }
}