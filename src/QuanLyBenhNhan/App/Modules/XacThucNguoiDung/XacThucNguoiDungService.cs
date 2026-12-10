using QuanLyBenhNhan.App.Common;
using QuanLyBenhNhan.App.Modules.NguoiDung;

namespace QuanLyBenhNhan.App.Modules.XacThucNguoiDung;

public class XacThucNguoiDungService
{
    readonly XacThucNguoiDungRepository _xacThucNguoiDungRepository;

    public XacThucNguoiDungService(XacThucNguoiDungRepository xacThucNguoiDungRepository)
    {
        _xacThucNguoiDungRepository = xacThucNguoiDungRepository;
    }

    public bool Login(LoginDto dto)
    {
        NguoiDungModel? nguoiDungModel = _xacThucNguoiDungRepository.FindByTenDangNhap(dto.TenDangNhap);

        if (nguoiDungModel is null)
        {
            return false;
        }

        if (!PasswordHasher.Verify(dto.MatKhau, nguoiDungModel.MatKhau))
        {
            return false;
        }

        return true;
    }
}