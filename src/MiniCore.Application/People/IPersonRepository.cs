using MiniCore.Domain.People;

namespace MiniCore.Application.People;

public interface IPersonRepository
{
    Task<bool> ExistsByCpfAsync(string cpf, CancellationToken cancellationToken = default);
    Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task AddAsync(Person person, CancellationToken cancellationToken = default);
    Task<Person?> GetPersonByEmailAsync(string email, CancellationToken cancellationToken = default);
}
