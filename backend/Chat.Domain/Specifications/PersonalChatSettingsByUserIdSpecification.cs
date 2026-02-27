using System.Linq.Expressions;
using Chat.Domain.Entities;
using Shared.Abstractions;

namespace Chat.Domain.Specifications;

public class PersonalChatSettingsByUserIdSpecification : Specification<PersonalChatSetting>
{
    private readonly Guid _userId;

    public PersonalChatSettingsByUserIdSpecification(Guid userId)
    {
        _userId = userId;
    }

    public override Expression<Func<PersonalChatSetting, bool>> ToExpression()
    {
       return setting =>  setting.CreatorId  == _userId; 
    }

    public override bool IsSatisfiedBy(PersonalChatSetting entity)
    {
        return entity.CreatorId  == _userId; 
    }
}