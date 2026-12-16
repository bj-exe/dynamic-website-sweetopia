namespace DynamicWebsite.Services;

public static class Patterns
{
    public const string Name = @"^[A-Za-z\u00C0-\u00D6\u00D8-\u00F6\u00F8-\u00FF][A-Za-z\u00C0-\u00D6\u00D8-\u00F6\u00F8-\u00FF .'\-]*$";
    public const string Mobile = @"^(\+63|63|0)\s?9\d{2}[\s-]?\d{3}[\s-]?\d{4}$";
    public const string PostalCode = @"^\d{4}$";
    public const string Place = @"^[A-Za-z\u00C0-\u00D6\u00D8-\u00F6\u00F8-\u00FF0-9][A-Za-z\u00C0-\u00D6\u00D8-\u00F6\u00F8-\u00FF0-9 .,'\-]*$";
}

public static class PhoneHelper
{
    public static string Normalize(string? input)
    {
        string digits = new string((input ?? "").Where(char.IsDigit).ToArray());
        if (digits.StartsWith("63") && digits.Length == 12) digits = "0" + digits.Substring(2);
        return digits;
    }
}
