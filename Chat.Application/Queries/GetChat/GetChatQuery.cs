using Chat.Application.DTO;
using Shared.Abstractions;
using Shared.Queries;
using Shared.Result;

namespace Chat.Application.Queries.GetChat;

public class GetChatQuery : IQuery<Result<PaginationList<ChatDto>>>
{
    public int Page { get; set; }
    public int PageSize { get; set; }
}