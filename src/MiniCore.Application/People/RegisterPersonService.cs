using MiniCore.Domain.Accounts;
using MiniCore.Domain.People;

namespace MiniCore.Application.People;

public class RegisterPersonService
{
    private readonly IPersonRepository _people;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IAccountRepository _accountRepository;
    public RegisterPersonService(IPersonRepository people, IPasswordHasher passwordHasher, IAccountRepository accountRepository)
    {
        _people = people;
        _passwordHasher = passwordHasher;
        _accountRepository = accountRepository;
    }
    public async Task<int> RegisterAsync(string name, string cpf, string email, string password, DateOnly birthDate, CancellationToken cancellationToken = default)
    {
        //Cpf
        cpf = CpfValidator.Normalize(cpf);
        bool existsCpf = await _people.ExistsByCpfAsync(cpf, cancellationToken);
        if (existsCpf)
            throw new DuplicatePersonException("CPF já registrado.");

        //Email
        email = EmailValidator.Normalize(email);
        bool existsEmail = await _people.ExistsByEmailAsync(email, cancellationToken);
        if (existsEmail)
            throw new DuplicatePersonException("Email já registrado.");

        //Hashed Password
        string passwordHash = _passwordHasher.Hash(password);

        //Person
        var person = new Person(name, cpf, email, passwordHash, birthDate);
        await _people.AddAsync(person, cancellationToken);

        //Account
        var account = new Account(person.Id);
        await _accountRepository.AddAsync(account, cancellationToken);

        //Return Id
        return person.Id;
    }
}