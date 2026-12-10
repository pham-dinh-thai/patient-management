using QuanLyBenhNhan.App.Modules.NguoiDung.Dtos;

namespace QuanLyBenhNhan.App.Modules.NguoiDung;

public class NguoiDungController
{
    private NguoiDungService _nguoiDungService { get; } = null!;

    public NguoiDungController(NguoiDungService nguoiDungService)
    {
        _nguoiDungService = nguoiDungService;
    }

    public List<NguoiDungModel> GetAll()
    {
        return _nguoiDungService.GetAll();
    }

    public void Create(CreateNguoiDungDto dto)
    {
        _nguoiDungService.Create(dto);
    }

    public NguoiDungModel DangNhap(string tenDangNhap, string matKhau)
    {
        return _nguoiDungService.DangNhap(tenDangNhap, matKhau);
    }
}