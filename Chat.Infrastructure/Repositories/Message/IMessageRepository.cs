using Chat.Domain.Entities;
using Shared.Abstractions;
using Shared.Result;

namespace Chat.Infrastructure.Repositories.Message;

public interface IMessageRepository
{
    Task<int> GetTotalMessagesAsync(Specification<Domain.Entities.Message> specification, CancellationToken cancellationToken);
    Task<List<Domain.Entities.Message>> GetMessagesBySpecificationAsync(Specification<Domain.Entities.Message> specification, int startPage, int pageSize, CancellationToken cancellationToken);
    Task<Result<FileMessage>> GetFileMessageBySpecificationAsync(Specification<FileMessage> specification, CancellationToken cancellationToken);
}