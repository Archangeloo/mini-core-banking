using MiniCore.Application.Common;
namespace MiniCore.Application.Accounts;

public class WithdrawService
{
    private readonly IAccountRepository _accountRepository;
    private readonly ITransactionRepository _transactionRepository;
    private readonly IUnitOfWork _unitOfWork;

    public WithdrawService(IAccountRepository accountRepository, ITransactionRepository transactionRepository, IUnitOfWork unitOfWork)
    {
        _accountRepository = accountRepository;
        _transactionRepository = transactionRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<long> WithdrawAsync(int personId, long amountCents, CancellationToken ct)
    {
        await _unitOfWork.BeginTransactionAsync(ct);
        var account = await _accountRepository.GetByPersonIdForUpdateAsync(personId, ct);

        if (account is null)
        {
            throw new AccountNotFoundException($"Conta não encontrada para a pessoa com ID {personId}.");
        }
        var transaction = account.Debit(amountCents);
        await _transactionRepository.AddAsync(transaction, ct);
        await _unitOfWork.CommitAsync(ct);
        return account.BalanceCents;
    }
}