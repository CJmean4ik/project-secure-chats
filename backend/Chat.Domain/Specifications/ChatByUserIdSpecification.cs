using System.Linq.Expressions;
using Shared.Abstractions;

namespace Chat.Domain.Specifications;

public class ChatByUserIdSpecification : Specification<Aggregates.Chat>
{
    private readonly Guid _userId;

    public ChatByUserIdSpecification(Guid userId)
    {
        _userId = userId;
    }

    public override Expression<Func<Aggregates.Chat, bool>> ToExpression()
    {
       return chat => chat.CreatorId == _userId || chat.RecipientId == _userId;
    }

    public override bool IsSatisfiedBy(Aggregates.Chat entity)
    {
        return entity.RecipientId == _userId || entity.CreatorId == _userId;
    }
}