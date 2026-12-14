namespace MiniCore.Domain.Accounts;

public interface IAccountRepository
{
    Task AddAsync(Account account, CancellationToken cancellationToken = default);

    Task<Account?> GetByPersonIdAsync(int personId, CancellationToken cancellationToken = default);
}