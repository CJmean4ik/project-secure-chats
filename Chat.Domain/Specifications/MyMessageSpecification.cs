using System.Linq.Expressions;
using Chat.Domain.Entities;
using Shared.Abstractions;

namespace Chat.Domain.Specifications;

public class MyMessageSpecification : Specification<Message>
{
    private readonly Guid _senderId;

    public MyMessageSpecification(Guid senderId)
    {
        _senderId = senderId;
    }

    public override Expression<Func<Message, bool>> ToExpression()
    {
        return message => message.SenderId == _senderId;
    }

    public override bool IsSatisfiedBy(Message entity)
    {
        return entity.SenderId == _senderId;
    }
}