namespace MiniCore.Domain.Accounts;

public class IdempotencyRecord
{
    public int Id { get; private set; }
    public int AccountId { get; private set; }
    public string Key { get; private set; }
    public long BalanceCents { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public long AmountCents { get; private set; }
    public TransactionType Type { get; private set; }

    public IdempotencyRecord(int accountId, string key, long amountCents, long balanceCents, TransactionType type)
    {
        if (accountId <= 0)
        {
            throw new ArgumentException("accountId deve ser maior que zero.");
        }
        if (balanceCents < 0)
        {
            throw new ArgumentException("BalanceCents deve ser maior que zero.");
        }
        if (string.IsNullOrWhiteSpace(key))
        {
            throw new ArgumentException("A chave de idempotência não pode estar vazia");
        }
        if (amountCents <= 0)
        {
            throw new ArgumentException("amountCents deve ser maior que 0");
        }
        AccountId = accountId;
        Key = key;
        BalanceCents = balanceCents;
        CreatedAt = DateTime.UtcNow;
        AmountCents = amountCents;
        Type = type;
    }
}