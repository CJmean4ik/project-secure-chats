using Shared.Abstractions;

namespace Chat.Infrastructure.Repositories.Message;

public interface IMessageRepository
{
    Task<List<Domain.Entities.Message>> GetMessagesBySpecificationAsync(Specification<Domain.Entities.Message> specification, int startPage, int pageSize, CancellationToken cancellationToken);
}