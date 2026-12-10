namespace MiniCore.Domain.People;

public class Person
{
    public int Id { get; set; }
    public string Name { get; private set; } = string.Empty;
    public DateTime BirthDate { get; private set; }
    public string Cpf { get; private set; }
    public string Email { get; private set; }
    public string PasswordHash { get; private set; }
    private const int MinimumAge = 18;

    public Person(string name, string cpf, string email, string passwordHash, DateTime birthDate)
    {
        //VERIFICATIONS:
        //Name
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("O nome não pode estar vazio.");
        //Email
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("O Email não pode estar vazio.");
        if (!email.Contains("@") || !email.Contains("."))
            throw new ArgumentException("Formato de Email inválido.");
        //BirthDate
        if (birthDate.Date > DateTime.Today)
            throw new ArgumentException("Data de aniversário inválida.");
        if (birthDate.Date > DateTime.Today.AddYears(-MinimumAge))
            throw new ArgumentException($"É necessário ter +{MinimumAge} anos.");
        //PasswordHash
        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new ArgumentException("Hash não pode estar vazio.");
        //Cpf
        if (string.IsNullOrWhiteSpace(cpf))
            throw new ArgumentException("CPF não pode estar vazio.");
        if (!CpfValidator.IsValid(cpf))
            throw new ArgumentException("CPF inválido.");
        Name = name.Trim();
        Cpf = cpf.Replace(".", "").Replace("-", "");
        Email = email.Trim().ToLowerInvariant();
        PasswordHash = passwordHash;
        BirthDate = birthDate;
    }

}

