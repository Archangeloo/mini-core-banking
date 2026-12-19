using MiniCore.Domain.Accounts;

namespace MiniCore.Application.Accounts;

public interface ITransactionRepository
{
    Task AddAsync(Transaction transaction, CancellationToken cancellationToken = default);
}