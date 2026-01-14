using Chat.Infrastructure.Context;
using Identity.Domain.Aggregates;
using Microsoft.EntityFrameworkCore;
using Shared.Abstractions;
using Shared.Result;

namespace Chat.Infrastructure.Repositories.Chat;

public class ChatRepository : IChatRepository
{
    private readonly ChatDbContext _dbContext;

    public ChatRepository(ChatDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Result> AddChatAsync(Domain.Aggregates.Chat chat, CancellationToken cancellationToken)
    {
        await _dbContext.Chats.AddAsync(chat, cancellationToken);
        return Result.Success();
    }

    public Task<Result> DeleteChatAsync(Guid chatId, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public async Task<int> GetChatCountAsync(Specification<Domain.Aggregates.Chat> specification, CancellationToken cancellationToken)
    {
        var count = await _dbContext.Chats.AsNoTracking().CountAsync(specification.ToExpression(), cancellationToken);
        return count;
    }

    public async Task<List<Domain.Aggregates.Chat>> GetChatsListAsync(Specification<Domain.Aggregates.Chat> specification, int page, int size, CancellationToken cancellationToken)
    {
        var chats = await _dbContext.Chats
            .AsNoTracking()
            .Where(specification.ToExpression())
            .Include(i => i.PersonalChatSettings)
            .OrderByDescending(s => s.LastMessageAt ?? s.CreatedOn)
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync(cancellationToken);

        return chats;
    }
}