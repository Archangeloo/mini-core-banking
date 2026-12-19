using MiniCore.Domain.Accounts;
using MiniCore.Application.Accounts;

namespace MiniCore.Infrastructure.Persistence;

public class TransactionRepository(MiniCoreDbContext dbContext) : ITransactionRepository
{
    public async Task AddAsync(Transaction transaction, CancellationToken cancellationToken = default)
    {
        dbContext.Transactions.Add(transaction);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
