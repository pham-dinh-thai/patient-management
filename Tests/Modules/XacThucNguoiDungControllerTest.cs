using QuanLyBenhNhan.App.Database;
using QuanLyBenhNhan.App.Modules.XacThucNguoiDung;

namespace Tests.Modules;

public class XacThucNguoiDungControllerTest
{
    readonly XacThucNguoiDungController _xacThucNguoiDungController;
    
    public XacThucNguoiDungControllerTest()
    {
        var db = new DatabaseConnection();
        _xacThucNguoiDungController = new XacThucNguoiDungController(
            new XacThucNguoiDungService(new XacThucNguoiDungRepository(db))
        );
    }

    public void LoginTest()
    {
        var dto = new LoginDto("admin", "123456");
        
        try
        {
            var ok = _xacThucNguoiDungController.Login(dto);
            Console.WriteLine(ok ? "OK: đăng nhập thành công" : "FAIL: sai tên đăng nhập hoặc mật khẩu");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("ERR: " + ex.Message);
            Console.Error.WriteLine(ex);
            Environment.ExitCode = 1;
        }
    }
}
