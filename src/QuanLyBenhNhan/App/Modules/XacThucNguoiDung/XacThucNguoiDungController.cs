namespace QuanLyBenhNhan.App.Modules.XacThucNguoiDung;

public class XacThucNguoiDungController
{
    readonly XacThucNguoiDungService _xacThucNguoiDungService;

    public XacThucNguoiDungController(XacThucNguoiDungService xacThucNguoiDungService)
    {
        _xacThucNguoiDungService = xacThucNguoiDungService;
    }

    public bool Login(LoginDto dto)
    {
        return _xacThucNguoiDungService.Login(dto);
    }
}