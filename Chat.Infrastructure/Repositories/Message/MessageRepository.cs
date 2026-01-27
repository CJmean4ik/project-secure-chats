using Chat.Domain.Entities;
using Chat.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using Shared.Abstractions;
using Shared.Errors;
using Shared.Result;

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
        var messages = await _dbContext.Messages
            .AsNoTracking()
            .Where(specification.ToExpression())
            .OrderByDescending(s => s.CreatedOn)
            .Include(s => s.Attachments
                .OrderByDescending(p => p.Id)
                .Take(10))
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
        
        return messages;
    }

    public async Task<Result<FileMessage>> GetFileMessageBySpecificationAsync(Specification<FileMessage> specification, CancellationToken cancellationToken)
    {
        var messages = await _dbContext.FileMessages.AsNoTracking().FirstOrDefaultAsync(specification.ToExpression(), cancellationToken);
        return messages is null ? Result<FileMessage>.Failure(ErrorBuilder.CreateInfrastructure("Файл не знайдений", "Не вдалося знайти інформацію про файл")) : Result<FileMessage>.Success(messages);
    }
}