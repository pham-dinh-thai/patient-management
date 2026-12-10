using Microsoft.Data.SqlClient;

namespace QuanLyBenhNhan.App.Database;

public class DatabaseConnection
{
    public SqlConnection GetConnection()
    {
        var server = GetRequiredEnv("DB_SERVER");
        var port = GetRequiredEnv("DB_PORT");
        var database = GetRequiredEnv("DB_NAME");
        var userId = GetRequiredEnv("DB_USER");
        var password = GetRequiredEnv("DB_PASSWORD");

        var connectionString =
            $"Server={server},{port};Database={database};User Id={userId};Password={password};TrustServerCertificate=True;";

        return new SqlConnection(connectionString);
    }

    private static string GetRequiredEnv(string key)
    {
        var value = Environment.GetEnvironmentVariable(key);
        if (string.IsNullOrWhiteSpace(value))
            throw new InvalidOperationException($"Thiếu biến môi trường: {key}");

        return value;
    }
}