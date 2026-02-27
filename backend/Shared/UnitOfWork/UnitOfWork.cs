using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Shared.UnitOfWork;

namespace Identity.Infrastructure.UoW;

public class UnitOfWork<TContext> : IUnitOfWork, IDisposable, IAsyncDisposable
    where TContext : DbContext
{
    private readonly TContext _context;
    private IDbContextTransaction? _transaction;
    private bool _disposed;

    public UnitOfWork(TContext context)
    {
        _context = context;
    }

    public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        if(_transaction == null) _transaction = await _context.Database.BeginTransactionAsync(cancellationToken);  
    }

    public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
    {
        if(_transaction == null) throw new InvalidOperationException("No transaction has been created");

        await _context.SaveChangesAsync(cancellationToken);
        await _transaction.CommitAsync(cancellationToken);
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
    {
        if(_transaction == null) throw new InvalidOperationException("No transaction has been created");
        await _transaction.RollbackAsync(cancellationToken);
    }

    public void Dispose()
    {
        DisposeAsync().AsTask().Wait();
    }

    public async ValueTask DisposeAsync()
    {
        if (!_disposed)
        {
            if (_transaction != null)
            {
                await _transaction.DisposeAsync();
                _transaction = null;
            }
            _disposed = true;
        }
    }
}