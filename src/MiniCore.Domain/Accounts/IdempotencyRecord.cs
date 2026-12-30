namespace MiniCore.Domain.Accounts;

public class IdempotencyRecord
{
    public int Id { get; private set; }
    public int AccountId { get; private set; }
    public string Key { get; private set; }
    public long BalanceCents { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public IdempotencyRecord(int accountId, string key, long balanceCents)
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
            throw new ArgumentException("A chave de indempotência não pode estar vazia");
        }
        AccountId = accountId;
        Key = key;
        BalanceCents = balanceCents;
        CreatedAt = DateTime.UtcNow;
    }
}