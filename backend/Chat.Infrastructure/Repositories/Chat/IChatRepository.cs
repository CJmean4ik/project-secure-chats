using Identity.Domain.Aggregates;
using Shared.Abstractions;
using Shared.Result;

namespace Chat.Infrastructure.Repositories.Chat;

public interface IChatRepository
{
    Task<Result<Domain.Aggregates.Chat>> GetChatBySpecificationAsync(Specification<Domain.Aggregates.Chat> specification, CancellationToken cancellationToken);
    Task<Result> AddChatAsync(Domain.Aggregates.Chat chat, CancellationToken cancellationToken);
    Task<Result> DeleteChatAsync(Guid chatId, CancellationToken cancellationToken);
    Task<int> GetChatCountAsync(Specification<Domain.Aggregates.Chat> specification, CancellationToken cancellationToken);
    Task<List<Domain.Aggregates.Chat>> GetChatsListAsync(Specification<Domain.Aggregates.Chat> specification, int page, int size, CancellationToken cancellationToken);
}