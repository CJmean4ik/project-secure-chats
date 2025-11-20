using System.Linq.Expressions;
using Identity.Domain.Aggregates;
using Shared.Abstractions;

namespace Identity.Domain.Specifications;

public class UserByUsernameSpecification : Specification<User>
{
    private readonly string _username;

    public UserByUsernameSpecification(string username)
    {
        _username = username;
    }
    public override Expression<Func<User, bool>> ToExpression()
    {
       return user => user.Username.Equals(_username);
    }
    
    public override bool IsSatisfiedBy(User entity)
    {
        return entity.Username.Equals(_username);
    }
}