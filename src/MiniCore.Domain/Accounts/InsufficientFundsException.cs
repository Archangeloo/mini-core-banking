namespace MiniCore.Domain.Accounts;
public class InsufficientFundsException(string message) : Exception(message);