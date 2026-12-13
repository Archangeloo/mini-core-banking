using System.Net.Mail;

namespace MiniCore.Domain.People;

public static class EmailValidator
{
    private const int MaxLength = 254;
    public static string Normalize(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return string.Empty;

        return email.Trim().ToLowerInvariant();

    }
    public static bool IsValid(string email)
    {
        var normalized = Normalize(email);

        if (string.IsNullOrEmpty(normalized))
            return false;
        if (normalized.Length > MaxLength)
            return false;
        try
        {
            var address = new MailAddress(normalized);
            return address.Address == normalized
            && address.Host.Contains('.')
            && !address.Host.StartsWith('.');
        }
        catch (FormatException)
        {
            return false;
        }
    }
}