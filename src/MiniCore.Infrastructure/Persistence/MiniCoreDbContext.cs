using Microsoft.EntityFrameworkCore;
using MiniCore.Domain.Accounts;
using MiniCore.Domain.People;

namespace MiniCore.Infrastructure.Persistence;

public class MiniCoreDbContext : DbContext
{
    public MiniCoreDbContext(DbContextOptions<MiniCoreDbContext> options) : base(options)
    { }
    public DbSet<Person> People => Set<Person>();
    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<Transaction> Transactions => Set<Transaction>();
    public DbSet<IdempotencyRecord> IdempotencyRecords => Set<IdempotencyRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        //Person
        modelBuilder.Entity<Person>().HasIndex(x => x.Cpf).IsUnique();
        modelBuilder.Entity<Person>().HasIndex(x => x.Email).IsUnique();
        //Account
        modelBuilder.Entity<Account>().HasIndex(x => x.PersonId).IsUnique();
        //Transaction
        modelBuilder.Entity<Transaction>().HasIndex(x => x.AccountId);
        //IdempotencyRecird
        modelBuilder.Entity<IdempotencyRecord>()
    .HasIndex(e => new { e.AccountId, e.Key })
    .IsUnique();
    }
}