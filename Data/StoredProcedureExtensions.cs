using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace DynamicWebsite.Data;

public static class StoredProcedureExtensions
{
    private static readonly Regex ProcedureName = new("^usp_[A-Za-z0-9_]+$");

    public static List<T> Call<T>(this AppDbContext db, string procedure, object? args = null) where T : class
    {
        var (sql, values) = Build(procedure, args);
        return db.Set<T>().FromSqlRaw(sql, values).ToList();
    }

    public static T? CallOne<T>(this AppDbContext db, string procedure, object? args = null) where T : class
        => db.Call<T>(procedure, args).FirstOrDefault();

    public static int CallNumber(this AppDbContext db, string procedure, object? args = null)
        => db.CallOne<Models.NumberRow>(procedure, args)?.Number ?? 0;

    public static void Run(this AppDbContext db, string procedure, object? args = null)
    {
        var (sql, values) = Build(procedure, args);
        db.Database.ExecuteSqlRaw(sql, values);
    }

    private static (string Sql, object[] Values) Build(string procedure, object? args)
    {
        if (!ProcedureName.IsMatch(procedure))
            throw new ArgumentException("Not a stored procedure name: " + procedure);

        var sql = new StringBuilder("EXEC dbo." + procedure);
        var values = new List<object>();
        if (args != null)
        {
            foreach (var property in args.GetType().GetProperties())
            {
                sql.Append(values.Count == 0 ? " " : ", ");
                sql.Append('@').Append(property.Name).Append(" = {").Append(values.Count).Append('}');
                values.Add(property.GetValue(args) ?? new SqlParameter("@arg_" + property.Name, DBNull.Value));
            }
        }
        return (sql.ToString(), values.ToArray());
    }
}
