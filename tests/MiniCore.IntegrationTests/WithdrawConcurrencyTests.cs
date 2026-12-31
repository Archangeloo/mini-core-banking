using Microsoft.EntityFrameworkCore;
using MiniCore.Application.Accounts;
using MiniCore.Domain.Accounts;
using MiniCore.Domain.People;
using MiniCore.Infrastructure.Persistence;
using Testcontainers.PostgreSql;
namespace MiniCore.IntegrationTests;

public class WithdrawConcurrencyTests : IAsyncLifetime
{
    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder("postgres:17").Build();

    public async Task InitializeAsync()   // roda antes do teste
    {
        await _postgres.StartAsync();
        await using var db = CreateDbContext();
        await db.Database.MigrateAsync(); // cria as tabelas
    }

    public async Task DisposeAsync() => await _postgres.DisposeAsync(); // joga fora no fim

    private MiniCoreDbContext CreateDbContext() =>
        new(new DbContextOptionsBuilder<MiniCoreDbContext>()
            .UseNpgsql(_postgres.GetConnectionString()).Options);
    private async Task<int> CreatePersonWithBalanceAsync(long balanceCents)
    {
        await using var db = CreateDbContext();
        var person = new Person("Teste", "529.982.247-25", "teste@teste.com", "hash", new DateOnly(2000, 1, 1));
        db.People.Add(person);
        await db.SaveChangesAsync();
        var account = new Account(person.Id);
        db.Accounts.Add(account);
        await db.SaveChangesAsync();
        var transaction = account.Credit(balanceCents);
        db.Transactions.Add(transaction);
        await db.SaveChangesAsync();
        return person.Id;
    }
    private async Task<bool> TryWithdrawAsync(int personId, long amountCents, string key)
    {
        await using var db = CreateDbContext();
        var service = new WithdrawService(
            new AccountRepository(db), new TransactionRepository(db),
            new UnitOfWork(db), new IdempotencyRepository(db));

        try
        {
            await service.WithdrawAsync(personId, amountCents, key, CancellationToken.None);
            return true;
        }
        catch (InsufficientFundsException)
        {
            return false;
        }
    }
    [Fact]
    public async Task Database_IsReachable()
    {
        await using var db = CreateDbContext();
        var canConnect = await db.Database.CanConnectAsync();
        Assert.True(canConnect);
    }
    [Fact]
    public async Task Withdraw_WhenTwoRunAtOnce_OnlyOneSucceeds()
    {
        // 1. cria a pessoa com saldo 1000 e guarda o personId
        var personId = await CreatePersonWithBalanceAsync(1000);
        // 2. dispara os dois saques juntos
        var results = await Task.WhenAll(
            TryWithdrawAsync(personId, 1000, "saque-a"),
            TryWithdrawAsync(personId, 1000, "saque-b"));

        // 3. confere que só um passou
        Assert.Single(results, passed => passed);

        await using var db = CreateDbContext();
        var account = await db.Accounts.SingleAsync(a => a.PersonId == personId);
        Assert.Equal(0, account.BalanceCents);
    }
}