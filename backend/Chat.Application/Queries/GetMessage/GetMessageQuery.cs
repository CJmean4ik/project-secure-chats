using Chat.Application.DTO;
using Shared.Abstractions;
using Shared.Queries;
using Shared.Result;

namespace Chat.Application.Queries.GetMessage;

public class GetMessageQuery : IQuery<Result<PaginationList<MessageDto>>>
{
    public Guid ChatId { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}