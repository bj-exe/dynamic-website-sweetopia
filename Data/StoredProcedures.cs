using System.Reflection;
using Microsoft.EntityFrameworkCore;

namespace DynamicWebsite.Data;

public static class StoredProcedures
{
    public static void Install(AppDbContext db)
    {
        var assembly = typeof(StoredProcedures).Assembly;
        var scripts = assembly.GetManifestResourceNames()
            .Where(name => name.EndsWith(".sql", StringComparison.OrdinalIgnoreCase))
            .OrderBy(name => name);

        foreach (string script in scripts)
        {
            using var stream = assembly.GetManifestResourceStream(script)!;
            using var reader = new StreamReader(stream);
#pragma warning disable EF1002
            db.Database.ExecuteSqlRaw(reader.ReadToEnd());
#pragma warning restore EF1002
        }
    }
}
