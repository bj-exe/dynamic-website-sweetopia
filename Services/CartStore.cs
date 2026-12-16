using System.Text.Json;

namespace DynamicWebsite.Services;

public static class CartStore
{
    private const string Key = "cart";

    public static Dictionary<int, int> Get(ISession session)
    {
        string? json = session.GetString(Key);
        if (string.IsNullOrEmpty(json)) return new Dictionary<int, int>();
        return JsonSerializer.Deserialize<Dictionary<int, int>>(json) ?? new Dictionary<int, int>();
    }

    public static void Save(ISession session, Dictionary<int, int> cart)
    {
        session.SetString(Key, JsonSerializer.Serialize(cart));
    }

    public static int Count(ISession session) => Get(session).Values.Sum();

    public static void Clear(ISession session) => session.Remove(Key);
}
