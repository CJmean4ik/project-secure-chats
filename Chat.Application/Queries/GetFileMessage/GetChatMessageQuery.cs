using Shared.Queries;
using Shared.Result;

namespace Chat.Application.Queries.GetFileMessage;

public class GetChatMessageQuery : IQuery<Result<byte[]>>
{
    public Guid FileId { get; set; }
}