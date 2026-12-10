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
}
