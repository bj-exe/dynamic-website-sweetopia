namespace DynamicWebsite.Services;

public static class Format
{
    public static string Peso(decimal value) => "\u20B1" + value.ToString(value == Math.Floor(value) ? "N0" : "N2");
    public static string When(DateTime value) => value.ToString("MMM d, yyyy h:mm tt");
    public static string Day(DateTime value) => value.ToString("MMM d, yyyy");
    public static string Initials(string name)
    {
        var parts = name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 0) return "?";
        if (parts.Length == 1) return parts[0].Substring(0, 1).ToUpper();
        return (parts[0].Substring(0, 1) + parts[^1].Substring(0, 1)).ToUpper();
    }
    public static int Tint(int id) => Math.Abs(id) % 6;
}
