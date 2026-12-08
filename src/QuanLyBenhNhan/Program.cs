using QuanLyBenhNhan.Common;
using QuanLyBenhNhan.Controllers;
using QuanLyBenhNhan.Data;
using QuanLyBenhNhan.Views;

namespace QuanLyBenhNhan;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.ThreadException += (_, e) => ShowFatal(e.Exception);
        AppDomain.CurrentDomain.UnhandledException += (_, e) => ShowFatal(e.ExceptionObject as Exception);
        ConnectionSettings.Load();

        try
        {
            using var check = Db.Open();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Không kết nối được SQL Server.\n\n" +
                "Kiểm tra chuỗi kết nối trong appsettings.json và chạy 2 script trong src/Database.\n\n" +
                ex.Message,
                "Lỗi kết nối CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        while (true)
        {
            Session.Clear();
            using var login = new LoginForm();
            _ = new LoginController(login);
            if (login.ShowDialog() != DialogResult.OK)
                break;

            using var main = new MainForm();
            _ = new MainController(main);
            main.ShowDialog();

            if (!main.LogoutRequested)
                break;
        }
    }

    private static void ShowFatal(Exception? ex)
    {
        MessageBox.Show(ex?.ToString() ?? "Lỗi không xác định.", "Lỗi hệ thống",
            MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
