using Identity.Application.Contracts;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Shared.Abstractions;

namespace Chat.Infrastructure.Interceptors;

public class ChatAuditInterceptor : SaveChangesInterceptor
{ 
    private readonly IUserGuardContext _userGuard;
    private readonly IMediator _mediator;
    public ChatAuditInterceptor(IUserGuardContext userGuard, IMediator mediator)
    {
        _userGuard = userGuard;
        _mediator = mediator;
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


    public override async ValueTask<int> SavedChangesAsync(SaveChangesCompletedEventData eventData, int result,
        CancellationToken cancellationToken = new CancellationToken())
    {
        var resultAfterSaved = await base.SavedChangesAsync(eventData, result, cancellationToken);
        
        if (eventData.Context == null) return resultAfterSaved;
        
        var aggregateRootEntities = eventData.Context.ChangeTracker.Entries<AggregateRoot>().Select(s => s.Entity);

        foreach (var aggregateRoot in aggregateRootEntities)
        {
            foreach (var domainEvent in aggregateRoot.GetDomainEvents())
            {
                await _mediator.Publish(domainEvent, cancellationToken);
            }
            aggregateRoot.ClearDomainEvents();
        }

        return resultAfterSaved;
    }

    private Guid GetCurrentUserId()
    {
        var userIdResult = _userGuard.GetCurrentUserId();
        if (userIdResult.IsFailure) return Guid.Empty;
            
        var userId = userIdResult.Value;
        return userId;
    }
}