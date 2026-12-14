using MiniCore.Domain.Accounts;

namespace MiniCore.Infrastructure.Persistence;

public class AccountRepository(MiniCoreDbContext dbContext) : IAccountRepository
{

    public async Task AddAsync(Account account, CancellationToken cancellationToken = default)
    {
        dbContext.Accounts.Add(account);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}