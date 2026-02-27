using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Shared.Abstractions;

public abstract class BaseModuleContext<TInterceptor> : DbContext
    where TInterceptor : SaveChangesInterceptor
{
    private readonly TInterceptor _interceptor;
    protected BaseModuleContext(TInterceptor interceptor, DbContextOptions options) : base(options)
    {
        _interceptor = interceptor;
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.AddInterceptors(_interceptor);
    }
}