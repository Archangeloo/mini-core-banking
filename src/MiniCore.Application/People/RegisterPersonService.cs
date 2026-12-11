using MiniCore.Domain.People;

namespace MiniCore.Application.People;

public class RegisterPersonService
{
    private readonly IPersonRepository _people;
    private readonly IPasswordHasher _passwordHasher;
    public RegisterPersonService(IPersonRepository people, IPasswordHasher passwordHasher)
    {
        _people = people;
        _passwordHasher = passwordHasher;
    }
    public async Task<int> RegisterAsync(string name, string cpf, string email, string password, DateTime birthDate, CancellationToken cancellationToken = default)
    {
        //Cpf
        cpf = CpfValidator.Normalize(cpf);
        bool existsCpf = await _people.ExistsByCpfAsync(cpf, cancellationToken);
        if (existsCpf)
            throw new InvalidOperationException("CPF já registrado.");

        //Email
        email = EmailValidator.Normalize(email);
        bool existsEmail = await _people.ExistsByEmailAsync(email, cancellationToken);
        if (existsEmail)
            throw new InvalidOperationException("Email já registrado");

        //Hashed Password
        string passwordHash = _passwordHasher.Hash(password);

        //Person
        var person = new Person(name, cpf, email, passwordHash, birthDate);
        await _people.AddAsync(person, cancellationToken);

        //Return Id
        return person.Id;
    }
}