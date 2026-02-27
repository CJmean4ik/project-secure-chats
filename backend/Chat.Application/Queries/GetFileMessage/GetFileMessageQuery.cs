using Shared.Queries;
using Shared.Result;

namespace Chat.Application.Queries.GetFileMessage;

public class GetFileMessageQuery : IQuery<Result<byte[]>>
{
    public Guid FileId { get; set; }
}