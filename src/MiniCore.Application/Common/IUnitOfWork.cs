using MiniCore.Domain.People;

namespace MiniCore.Application.Common;

public interface IUnitOfWork
{
    Task BeginTransactionAsync(CancellationToken cancellationToken = default);
    Task CommitAsync(CancellationToken cancellationToken = default);
    Task<Person?> GetPersonByIdAsync(int personId, CancellationToken cancellationToken = default);
    
}