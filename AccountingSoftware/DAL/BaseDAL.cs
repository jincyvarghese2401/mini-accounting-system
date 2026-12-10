using Microsoft.Data.SqlClient;

namespace AccountingSoftware.DAL;

/// <summary>Common code for all data access classes: reads the connection string once.</summary>
public abstract class BaseDAL
{
    private readonly string _connectionString;

    protected BaseDAL(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found in appsettings.json");
    }

    protected SqlConnection CreateConnection()
    {
        return new SqlConnection(_connectionString);
    }

    /// <summary>Reads a text column and returns null when the database value is NULL.</summary>
    protected static string? ReadString(SqlDataReader dr, string column)
    {
        object value = dr[column];
        return value is DBNull ? null : value.ToString();
    }
}
