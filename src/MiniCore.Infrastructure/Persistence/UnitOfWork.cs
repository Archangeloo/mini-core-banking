using Microsoft.EntityFrameworkCore.Storage;
using MiniCore.Application.Common;

namespace MiniCore.Infrastructure.Persistence;

public class UnitOfWork(MiniCoreDbContext dbContext) : IUnitOfWork
{
    private IDbContextTransaction? _transaction;
    public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        _transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);
    }

    public async Task CommitAsync(CancellationToken cancellationToken = default)
    {
        if(_transaction == null)
        {
            throw new InvalidOperationException("Chame BeginTransactionAsync antes do commit.");
        }
        await _transaction.CommitAsync(cancellationToken);
    }
}