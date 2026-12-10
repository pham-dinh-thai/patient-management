using QuanLyBenhNhan.App.Modules.NguoiDung.Views;

namespace QuanLyBenhNhan;

public static class Program
{
    [STAThread]
    public static void Main()
    {
        LoadDotEnv();

        ApplicationConfiguration.Initialize();

        using var login = new DangNhapView();
        if (login.ShowDialog() != DialogResult.OK)
            return;

        var view = new NguoiDungManageView();
        view.InitForm();
    }

    private static void LoadDotEnv()
    {
        // Tìm file .env ở thư mục chạy app, rồi đi ngược lên (tiện khi chạy từ source).
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        for (var i = 0; i < 8 && dir != null; i++, dir = dir.Parent)
        {
            var envPath = Path.Combine(dir.FullName, ".env");
            if (!File.Exists(envPath)) continue;

            foreach (var rawLine in File.ReadAllLines(envPath))
            {
                var line = rawLine.Trim();
                if (line.Length == 0 || line.StartsWith('#')) continue;

                var separatorIndex = line.IndexOf('=');
                if (separatorIndex <= 0) continue;

                var key = line[..separatorIndex].Trim();
                var value = line[(separatorIndex + 1)..].Trim().Trim('"');

                // Không ghi đè biến môi trường đã được set sẵn từ hệ thống.
                if (Environment.GetEnvironmentVariable(key) == null)
                    Environment.SetEnvironmentVariable(key, value);
            }

            return;
        }
    }
}
