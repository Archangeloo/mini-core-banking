
using Microsoft.EntityFrameworkCore;
using MiniCore.Application.People;
using MiniCore.Domain.People;

namespace MiniCore.Infrastructure.Persistence;
public class PersonRepository(MiniCoreDbContext dbContext) : IPersonRepository
{
    public async Task AddAsync(Person person, CancellationToken cancellationToken = default)
    {
        dbContext.People.Add(person);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public Task<bool> ExistsByCpfAsync(string cpf, CancellationToken cancellationToken = default)
    {
        return dbContext.People.AnyAsync(x => x.Cpf == cpf, cancellationToken);
    }

    public Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
       return dbContext.People.AnyAsync(x => x.Email == email, cancellationToken);
    }

    public Task<Person?> GetPersonByEmailAsync(string email, CancellationToken cancellationToken)
    {
        return dbContext.People.FirstOrDefaultAsync(x => x.Email == email, cancellationToken);
    }
}