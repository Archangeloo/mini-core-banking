using MiniCore.Application.Accounts;
using MiniCore.Application.Common;
using MiniCore.Domain.Accounts;
using MiniCore.Domain.People;

namespace MiniCore.Application.People;

public class RegisterPersonService
{
    private readonly IPersonRepository _people;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IAccountRepository _accountRepository;
    private readonly IUnitOfWork _unitOfWork;
    public RegisterPersonService(IPersonRepository people, IPasswordHasher passwordHasher, IAccountRepository accountRepository, IUnitOfWork unitOfWork)
    {
        _people = people;
        _passwordHasher = passwordHasher;
        _accountRepository = accountRepository;
        _unitOfWork = unitOfWork;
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

        //Transaction: pessoa e conta nascem juntas ou nenhuma nasce
        await _unitOfWork.BeginTransactionAsync(cancellationToken);

        //Person
        var person = new Person(name, cpf, email, passwordHash, birthDate);
        await _people.AddAsync(person, cancellationToken);
        //Account
        var account = new Account(person.Id);
        await _accountRepository.AddAsync(account, cancellationToken);
       
        //Commit: confirma tudo; se der erro antes daqui, o banco desfaz sozinho
        await _unitOfWork.CommitAsync(cancellationToken);

        //Return Id
        return person.Id;
    }
}