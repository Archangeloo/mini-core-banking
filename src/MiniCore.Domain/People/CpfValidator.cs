namespace MiniCore.Domain.People;

public static class CpfValidator
{
    public static bool IsValid(string cpf)
    {
        if (string.IsNullOrWhiteSpace(cpf))
            return false;

        string digits = Normalize(cpf);
        if (digits.Length != 11)
            return false;
        if (!digits.All(char.IsDigit))
            return false;
        if (digits.All(c => c == digits[0]))
            return false;

        int firstDigit = CalculateDigit(digits, 9);
        if ((digits[9] - '0') != firstDigit)
            return false;

        int secondDigit = CalculateDigit(digits, 10);
        return (digits[10] - '0') == secondDigit;
    }
    private static int CalculateDigit(string digits, int length)
    {
        int sum = 0;
        for (int i = 0; i < length; i++)
        {
            int digit = digits[i] - '0';
            int weight = (length + 1) - i;
            sum += digit * weight;
        }

        int remainder = sum % 11;
        return remainder < 2 ? 0 : 11 - remainder;
    }
    public static string Normalize(string cpf)
    {
       return cpf.Replace(".", "").Replace("-", "");
    }
}