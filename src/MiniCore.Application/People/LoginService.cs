using MiniCore.Domain.People;
namespace MiniCore.Application.People;

public class LoginService
{
    private readonly IPersonRepository _people;
    private readonly IPasswordHasher _passwordHasher;

    public LoginService(IPasswordHasher passwordHasher, IPersonRepository people)
    {
        _passwordHasher = passwordHasher;
        _people = people;
    }

    public async Task<int> LoginAsync(string email, string password, CancellationToken cancellationToken = default)
    {
        email = EmailValidator.Normalize(email);
        Person? person = await _people.GetPersonByEmailAsync(email, cancellationToken);
        if(person == null)
        {
            throw new InvalidCredentialsException("Email ou senha inválidos.");
        }
        if (!_passwordHasher.Verify(password, person.PasswordHash))
        {
            throw new InvalidCredentialsException("Email ou senha inválidos.");
        } 
        return person.Id;
    }
}