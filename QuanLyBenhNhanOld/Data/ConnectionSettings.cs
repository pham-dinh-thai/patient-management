using System.Text.Json;

namespace QuanLyBenhNhan.Data;

public static class ConnectionSettings
{
    public const string DefaultConnection =
        "Server=localhost;Database=QuanLyVienPhi;Integrated Security=True;TrustServerCertificate=True;Encrypt=False;";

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
            var root = doc.RootElement.GetProperty("ConnectionStrings");
            Db.ConnectionString =
                (root.TryGetProperty("QuanLyBenhNhan", out var value) ? value.GetString() : null)
                ?? (root.TryGetProperty("QuanLyVienPhi", out var legacy) ? legacy.GetString() : null)
                ?? DefaultConnection;
        }
        catch
        {
            Db.ConnectionString = DefaultConnection;
        }
    }
}
