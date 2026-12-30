using MiniCore.Domain.Accounts;

namespace MiniCore.Application.Accounts;

public interface IIdempotencyRepository
{
    Task AddAsync(IdempotencyRecord idempotencyRecord, CancellationToken cancellationToken = default);

    Task<IdempotencyRecord?> GetByKeyAsync(int accountId, string key, CancellationToken cancellationToken);
}