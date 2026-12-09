using Microsoft.EntityFrameworkCore;

namespace MiniCore.Infrastructure.Persistence;

public class MiniCoreDbContext : DbContext
{
    public MiniCoreDbContext(DbContextOptions<MiniCoreDbContext> options) : base(options)
    {    }
}