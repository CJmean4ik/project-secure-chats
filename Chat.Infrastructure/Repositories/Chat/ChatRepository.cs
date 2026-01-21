using Chat.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using Shared.Abstractions;
using Shared.Errors;
using Shared.Result;

namespace Chat.Infrastructure.Repositories.Chat;

public class ChatRepository : IChatRepository
{
    private readonly ChatDbContext _dbContext;

    public ChatRepository(ChatDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Result<Domain.Aggregates.Chat>> GetChatBySpecificationAsync(Specification<Domain.Aggregates.Chat> specification, CancellationToken cancellationToken)
    {
        var chat =  await _dbContext.Chats.Include(i => i.PersonalChatSettings).FirstOrDefaultAsync(specification.ToExpression(), cancellationToken);
        if(chat == null) return Result<Domain.Aggregates.Chat>.Failure(ErrorBuilder.CreateInfrastructure("Чат не був знайдений", "За переданою специфікацією чат не був знайдений"));
        
        return Result<Domain.Aggregates.Chat>.Success(chat);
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
            .Include(i => i.PersonalChatSettings)
            .Where(specification.ToExpression())
            .OrderByDescending(s => s.LastMessageAt ?? s.CreatedOn)
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync(cancellationToken);

        return chats;
    }
}