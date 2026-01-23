using Chat.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using Shared.Abstractions;

namespace Chat.Infrastructure.Repositories.Message;

public class MessageRepository : IMessageRepository
{
    private readonly ChatDbContext _dbContext;

    public MessageRepository(ChatDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<int> GetTotalMessagesAsync(Specification<Domain.Entities.Message> specification, CancellationToken cancellationToken)
    {
        var count = await _dbContext.Messages.AsNoTracking().CountAsync(specification.ToExpression(), cancellationToken);
        return count;
    }
    public async Task<List<Domain.Entities.Message>> GetMessagesBySpecificationAsync(Specification<Domain.Entities.Message> specification, int page, int pageSize, CancellationToken cancellationToken)
    {
        var messages = await _dbContext.Messages.AsNoTracking().Where(specification.ToExpression())
            .OrderByDescending(s => s.CreatedOn)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
        return messages;
    }
}