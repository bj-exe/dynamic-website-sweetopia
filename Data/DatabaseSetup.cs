using System.Data.Common;
using System.Reflection;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;

namespace DynamicWebsite.Data;

public static class DatabaseSetup
{
    public static void Prepare(AppDbContext db, ILogger logger, bool recreateWhenModelChanges)
    {
        db.Database.EnsureCreated();

        try
        {
            InstallProcedures(db);
        }
        catch (DbException)
        {
            if (!recreateWhenModelChanges)
                throw new InvalidOperationException(
                    "The database was made by an older version of the site and does not match the Entity Framework model. " +
                    "Delete the database so Entity Framework can create it again.");

            logger.LogWarning("The database does not match the Entity Framework model, so it is being recreated.");
            db.Database.EnsureDeleted();
            db.Database.EnsureCreated();
            InstallProcedures(db);
        }
    }

    private static void InstallProcedures(AppDbContext db)
    {
        var assembly = typeof(DatabaseSetup).Assembly;
        var files = assembly.GetManifestResourceNames()
            .Where(name => name.EndsWith(".sql", StringComparison.OrdinalIgnoreCase))
            .OrderBy(name => name);

        foreach (string file in files)
        {
            using var stream = assembly.GetManifestResourceStream(file)!;
            using var reader = new StreamReader(stream);

            foreach (string batch in Regex.Split(reader.ReadToEnd(), @"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase))
            {
                if (string.IsNullOrWhiteSpace(Regex.Replace(batch, @"--.*$", "", RegexOptions.Multiline))) continue;
#pragma warning disable EF1002
                db.Database.ExecuteSqlRaw(batch);
#pragma warning restore EF1002
            }
        }
    }
}
