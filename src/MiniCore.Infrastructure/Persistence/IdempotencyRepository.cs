using Microsoft.EntityFrameworkCore;
using MiniCore.Application.Accounts;
using MiniCore.Domain.Accounts;

namespace MiniCore.Infrastructure.Persistence;

public class IdempotencyRepository(MiniCoreDbContext dbContext) : IIdempotencyRepository
{
    public async Task AddAsync(IdempotencyRecord idempotencyRecord, CancellationToken cancellationToken = default)
    {
        dbContext.IdempotencyRecords.Add(idempotencyRecord);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<IdempotencyRecord?> GetByKeyAsync(int accountId, string key, CancellationToken cancellationToken)
    {
        return await dbContext.IdempotencyRecords.FirstOrDefaultAsync(e => e.AccountId == accountId && e.Key == key, cancellationToken);
    }
}