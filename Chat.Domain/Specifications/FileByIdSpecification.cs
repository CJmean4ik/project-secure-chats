using Chat.Domain.Entities;
using Shared.Specifications;

namespace Chat.Domain.Specifications;

public class FileByIdSpecification : ByIdSpecification<FileMessage>
{
    public FileByIdSpecification(Guid userId) : base(userId)
    {
    }
}