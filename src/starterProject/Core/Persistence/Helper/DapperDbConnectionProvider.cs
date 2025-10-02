using Microsoft.Data.SqlClient;
using System.Data;

namespace ArchForge.Core.Persistence.Helper;

public static class DapperDbConnectionProvider
{
    public static string? _connectionString { get; set; }

    public static void AddConnection(string? connectionString)
    {
        _connectionString = connectionString;
    }

    public static IDbConnection GetConnection()
    {
        SqlConnection? connection = null;

        if (!string.IsNullOrEmpty(_connectionString))
            connection = new SqlConnection(_connectionString);

        if (connection == null)
            throw new Exception("Db Connection failed");

        return connection;

    }
}
