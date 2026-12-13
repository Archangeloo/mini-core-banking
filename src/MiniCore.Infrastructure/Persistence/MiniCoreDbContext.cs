using Microsoft.EntityFrameworkCore;
using MiniCore.Domain.People;

namespace MiniCore.Infrastructure.Persistence;

public class MiniCoreDbContext : DbContext
{
    public MiniCoreDbContext(DbContextOptions<MiniCoreDbContext> options) : base(options)
    {    }
    public DbSet<Person> People => Set<Person>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Person>().HasIndex(x => x.Cpf).IsUnique();
        modelBuilder.Entity<Person>().HasIndex(x => x.Email).IsUnique();

    }
}