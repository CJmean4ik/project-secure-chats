using Chat.Domain.Entities;
using Shared.Specifications;

namespace Chat.Domain.Specifications;

public class MessageByIdSpecification : ByIdSpecification<Message>
{
    public MessageByIdSpecification(Guid id) : base(id)
    {
    }
}