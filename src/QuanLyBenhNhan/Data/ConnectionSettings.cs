using System.Text.Json;

namespace QuanLyBenhNhan.Data;

public static class ConnectionSettings
{
    public const string DefaultConnection =
        "Server=localhost;Database=QuanLyBenhNhan;Integrated Security=True;TrustServerCertificate=True;Encrypt=False;";

    public static void Load()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        if (!File.Exists(path))
        {
            Db.ConnectionString = DefaultConnection;
            return;
        }

        try
        {
            using var doc = JsonDocument.Parse(File.ReadAllText(path));
            Db.ConnectionString = doc.RootElement
                .GetProperty("ConnectionStrings")
                .GetProperty("QuanLyBenhNhan")
                .GetString() ?? DefaultConnection;
        }
        catch
        {
            Db.ConnectionString = DefaultConnection;
        }
    }
}
