using Identity.Infrastructure.Guards;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Shared.Abstractions;

namespace Identity.Infrastructure.Interceptors;

public class IdentityAuditInterceptor : SaveChangesInterceptor
{
    private readonly UserGuard _userGuard;

    public IdentityAuditInterceptor(UserGuard userGuard)
    {
        _userGuard = userGuard;
    }

    public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result,
        CancellationToken cancellationToken = new CancellationToken())
    {
        var context = eventData.Context;
        if (context == null) return result;
        SaveWithAudit(context);
        return await base.SavingChangesAsync(eventData, result, cancellationToken);
    }
    
    private void SaveWithAudit(DbContext context)
    {
        Guid currentUserId = GetCurrentUserId();

        foreach (var entry in context.ChangeTracker.Entries<Entity>())
        {
            if (entry.State == EntityState.Modified)
            {
                entry.Entity.RecordModified(currentUserId);
            }

            if (entry.State == EntityState.Added)
            {
                entry.Entity.RecordCreated(currentUserId);
            }
        }
    }
    
    private Guid GetCurrentUserId()
    {
        var userIdResult = _userGuard.GetCurrentUserId();
        if (userIdResult.IsFailure) return Guid.Empty;
            
        var userId = userIdResult.Value;
        return userId;
    }
}