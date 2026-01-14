using Identity.Infrastructure.Context;
using Identity.Infrastructure.UoW;

namespace Identity.Infrastructure.UnitOfWork;

public sealed class IdentityUnitOfWork : UnitOfWork<IdentityDbContext>, IIdentityUnitOfWork
{
    public IdentityUnitOfWork(IdentityDbContext context) : base(context) { }
}