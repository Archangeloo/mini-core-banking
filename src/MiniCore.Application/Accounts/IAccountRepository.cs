using MiniCore.Domain.Accounts;

namespace MiniCore.Application.Accounts;

public interface IAccountRepository
{
    Task AddAsync(Account account, CancellationToken cancellationToken = default);

    Task<Account?> GetByPersonIdAsync(int personId, CancellationToken cancellationToken = default);

    Task<Account?> GetByPersonIdForUpdateAsync(int personId, CancellationToken cancellationToken = default);
}