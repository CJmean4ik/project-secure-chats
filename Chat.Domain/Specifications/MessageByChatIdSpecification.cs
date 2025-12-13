using System.Linq.Expressions;
using Chat.Domain.Entities;
using Shared.Abstractions;

namespace Chat.Domain.Specifications;

public class MessageByChatIdSpecification : Specification<Message>
{
    private readonly Guid _chatId;

    public MessageByChatIdSpecification(Guid chatId)
    {
        _chatId = chatId;
    }

    public override Expression<Func<Message, bool>> ToExpression()
    {
       return m => m.ChatId == _chatId;
    }

    public override bool IsSatisfiedBy(Message entity)
    {
        return entity.ChatId == _chatId;
    }
}