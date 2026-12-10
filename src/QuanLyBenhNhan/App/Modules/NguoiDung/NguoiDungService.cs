using QuanLyBenhNhan.App.Common;
using QuanLyBenhNhan.App.Modules.NguoiDung.Dtos;

namespace QuanLyBenhNhan.App.Modules.NguoiDung;

public class NguoiDungService
{
    private NguoiDungRepository _nguoiDungRepository { get; set; } = null!;

    public NguoiDungService(NguoiDungRepository nguoiDungRepository)
    {
        _nguoiDungRepository = nguoiDungRepository;
    }

    public List<NguoiDungModel> GetAll()
    {
        List<NguoiDungModel> list = _nguoiDungRepository.GetAll();

        return list;
    }

    public void Create(CreateNguoiDungDto dto)
    {
        string matKhauDaHash = PasswordHasher.Hash(dto.MatKhau);

        _nguoiDungRepository.Create(new CreateNguoiDungDto(
            dto.TenDangNhap, 
            matKhauDaHash, 
            dto.HoTen, 
            dto.MaVaiTro
        ));
    }

    public NguoiDungModel DangNhap(string tenDangNhap, string matKhau)
    {
        if (string.IsNullOrWhiteSpace(tenDangNhap) || string.IsNullOrWhiteSpace(matKhau))
            throw new Exception("Vui lòng nhập tên đăng nhập và mật khẩu.");

        var nguoiDung = _nguoiDungRepository.GetByTenDangNhap(tenDangNhap.Trim());
        if (nguoiDung is null)
            throw new Exception("Tên đăng nhập hoặc mật khẩu không đúng.");

        if (nguoiDung.TrangThai != "1")
            throw new Exception("Tài khoản đã bị khóa.");

        if (!PasswordHasher.Verify(matKhau, nguoiDung.MatKhau))
            throw new Exception("Tên đăng nhập hoặc mật khẩu không đúng.");

        return nguoiDung;
    }
}