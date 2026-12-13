namespace MiniCore.Domain.Accounts;

public class Account
{

    public int Id { get; private set; }
    public int PersonId { get; private set; }
    public long BalanceCents { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    public Account(int personId)
    {
        if (personId <= 0)
        {
            throw new ArgumentException("PersonId deve ser maior que zero.");
        }

        PersonId = personId;
        BalanceCents = 0;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

}