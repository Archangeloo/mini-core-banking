namespace MiniCore.Application.Accounts;
public class IdempotencyKeyConflictException(string message) : Exception(message);