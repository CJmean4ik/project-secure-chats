using Shared.Specifications;

namespace Chat.Domain.Specifications;

public class ChatByIdSpecification : ByIdSpecification<Aggregates.Chat>
{
    public ChatByIdSpecification(Guid userId) : base(userId) { }
}