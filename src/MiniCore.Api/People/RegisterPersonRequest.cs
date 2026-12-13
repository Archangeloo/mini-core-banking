namespace MiniCore.Api.People;

public record RegisterPersonRequest(string Name, string Cpf, string Email, string Password, DateOnly BirthDate);