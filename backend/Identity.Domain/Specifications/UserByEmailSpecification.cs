using System.Linq.Expressions;
using Identity.Domain.Aggregates;
using Identity.Domain.ValueObjects;
using Shared.Abstractions;

namespace Identity.Domain.Specifications;

public class UserByEmailSpecification : Specification<User>
{
    private readonly Email _email;

    public UserByEmailSpecification(Email email)
    {
        _email = email;
    }

    public override Expression<Func<User, bool>> ToExpression()
    {
        return user => user.Email.Mail == _email.Mail;
    }
    
    public override bool IsSatisfiedBy(User entity)
    {
        return entity.Email.Equals(_email);
    }
}