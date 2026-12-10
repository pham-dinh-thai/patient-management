using QuanLyBenhNhan.App.Database;
using QuanLyBenhNhan.App.Modules.NguoiDung;
using QuanLyBenhNhan.App.Modules.NguoiDung.Dtos;

namespace Tests.Modules;

public class NguoiDungControllerTest
{
    readonly NguoiDungController _nguoiDungController;

    public NguoiDungControllerTest()
    {
        var db = new DatabaseConnection();

        _nguoiDungController = new NguoiDungController(new NguoiDungService(new NguoiDungRepository(db)));
    }

    public void CreateTest()
    {
        var dto = new CreateNguoiDungDto("josefk123", "phamdinhthai123", "Josef K", "1");

        _nguoiDungController.Create(dto);
    }
}