using Microsoft.AspNetCore.Identity;
using MiniCore.Application.People;
using MiniCore.Domain.People;

namespace MiniCore.Infrastructure.Security;

public class IdentityPasswordHasher : IPasswordHasher
{
    private readonly PasswordHasher<Person> _hasher = new PasswordHasher<Person>();
    public string Hash(string password)
    {
        return _hasher.HashPassword(null!, password);
    }

    public bool Verify(string password, string passwordHash)
    {
        var results = _hasher.VerifyHashedPassword(null!, passwordHash, password);
        return results == PasswordVerificationResult.Success;
    }

}