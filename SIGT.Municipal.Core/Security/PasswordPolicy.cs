namespace SIGT.Municipal.Core.Security;

public static class PasswordPolicy
{
    public const int MinLength = 8;
    public const int MaxLength = 100;

    public static bool IsValid(string password)
    {
        if (string.IsNullOrWhiteSpace(password) || password.Length < MinLength || password.Length > MaxLength)
            return false;
        bool hasUpper = false, hasLower = false, hasDigit = false, hasSymbol = false;
        foreach (var c in password)
        {
            if (char.IsUpper(c)) hasUpper = true;
            else if (char.IsLower(c)) hasLower = true;
            else if (char.IsDigit(c)) hasDigit = true;
            else if (!char.IsLetterOrDigit(c)) hasSymbol = true;
        }
        return hasUpper && hasLower && hasDigit && hasSymbol;
    }
}
