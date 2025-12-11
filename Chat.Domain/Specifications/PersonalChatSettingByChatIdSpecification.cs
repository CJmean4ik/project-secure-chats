using System.Linq.Expressions;
using Chat.Domain.Entities;
using Shared.Abstractions;
using Shared.Specifications;

namespace Chat.Domain.Specifications;

public class PersonalChatSettingByChatIdSpecification : Specification<PersonalChatSetting>
{
    private readonly Guid _chatId;

    public PersonalChatSettingByChatIdSpecification(Guid chatId)
    {
        _chatId = chatId;
    }

    public override Expression<Func<PersonalChatSetting, bool>> ToExpression()
    {
        return setting => setting.ChatId == _chatId;
    }

    public override bool IsSatisfiedBy(PersonalChatSetting entity)
    {
       return entity.ChatId == _chatId;
    }
}