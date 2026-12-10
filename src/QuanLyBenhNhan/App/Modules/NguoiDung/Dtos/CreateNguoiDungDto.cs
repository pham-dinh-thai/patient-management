namespace QuanLyBenhNhan.App.Modules.NguoiDung.Dtos;

public sealed record CreateNguoiDungDto(
    string TenDangNhap, 
    string MatKhau, 
    string HoTen, 
    string? MaVaiTro
);
