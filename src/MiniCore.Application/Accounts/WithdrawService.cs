using MiniCore.Application.Common;
using MiniCore.Domain.Accounts;
namespace MiniCore.Application.Accounts;

public class WithdrawService
{
    private readonly IAccountRepository _accountRepository;
    private readonly ITransactionRepository _transactionRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IIdempotencyRepository _idempotencyRepository;

    public WithdrawService(IAccountRepository accountRepository, ITransactionRepository transactionRepository, IUnitOfWork unitOfWork, IIdempotencyRepository idempotencyRepository)
    {
        _accountRepository = accountRepository;
        _transactionRepository = transactionRepository;
        _unitOfWork = unitOfWork;
        _idempotencyRepository = idempotencyRepository;
    }

    public async Task<long> WithdrawAsync(int personId, long amountCents, string key, CancellationToken ct)
    {
        await _unitOfWork.BeginTransactionAsync(ct);
        var account = await _accountRepository.GetByPersonIdForUpdateAsync(personId, ct);


        if (account is null)
        {
            throw new AccountNotFoundException($"Conta não encontrada para a pessoa com ID {personId}.");
        }


        var existingRecord = await _idempotencyRepository.GetByKeyAsync(account.Id, key, ct);
        if (existingRecord is not null)
        {
            if(existingRecord.AmountCents != amountCents  || existingRecord.Type != TransactionType.Debit)
            {
                throw new IdempotencyKeyConflictException("Essa chave já foi usada em outra operação.");
            }
            await _unitOfWork.CommitAsync(ct);
            return existingRecord.BalanceCents;
        }
        var transaction = account.Debit(amountCents);
        await _transactionRepository.AddAsync(transaction, ct);
        var record = new IdempotencyRecord(account.Id, key, amountCents, account.BalanceCents, transaction.Type);
        await _idempotencyRepository.AddAsync(record, ct);
        await _unitOfWork.CommitAsync(ct);
        return account.BalanceCents;
    }
}