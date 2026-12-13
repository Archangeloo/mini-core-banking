namespace MiniCore.Domain.People;

public class Person
{
    public int Id { get; set; }
    public string Name { get; private set; } = string.Empty;
    public DateOnly BirthDate { get; private set; }
    public string Cpf { get; private set; }
    public string Email { get; private set; }
    public string PasswordHash { get; private set; }
    private const int MinimumAge = 18;

    public Person(string name, string cpf, string email, string passwordHash, DateOnly birthDate)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        //VERIFICATIONS:
        //Name
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("O nome não pode estar vazio.");
        //Email
        if (!EmailValidator.IsValid(email))
            throw new ArgumentException("Email inválido.");
        //BirthDate
        if (birthDate > today)
            throw new ArgumentException("Data de aniversário inválida.");
        if (birthDate > today.AddYears(-MinimumAge))
            throw new ArgumentException($"É necessário ter +{MinimumAge} anos.");
        //PasswordHash
        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new ArgumentException("Hash não pode estar vazio.");
        //Cpf
        if (!CpfValidator.IsValid(cpf))
            throw new ArgumentException("CPF inválido.");

        Name = name.Trim();
        Cpf = CpfValidator.Normalize(cpf);
        Email = EmailValidator.Normalize(email);
        PasswordHash = passwordHash;
        BirthDate = birthDate;
    }

}

