namespace MiniCore.Domain.Accounts;

public class Transaction
{
    public int Id { get; private set; }
    public int AccountId { get; private set; }
    public TransactionType Type { get; private set; }
    public TransactionStatus Status { get; private set; }
    public long AmountCents { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public Transaction(int accountId, TransactionType type, long amountCents)
    {
        if (accountId <= 0)
        {
            throw new ArgumentException("accountId deve ser maior que zero.");
        }
        if (amountCents <= 0)
        {
            throw new ArgumentException("amountCents deve ser maior que zero.");
        }
        
        Status = TransactionStatus.Posted;
        CreatedAt = DateTime.UtcNow;
        AccountId = accountId;
        Type = type;
        AmountCents = amountCents;
    }
}