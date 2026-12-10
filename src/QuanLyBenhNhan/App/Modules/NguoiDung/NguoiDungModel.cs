namespace QuanLyBenhNhan.App.Modules.NguoiDung;

public sealed record CreateNguoiDungFields(
    int MaNguoiDung,
    string TenDangNhap,
    string MatKhau,
    string HoTen,
    string? MaVaiTro,
    string TrangThai,
    DateTime NgayTao
);

public sealed class NguoiDungModel
{
    public int MaNguoiDung { get; private set; }
    public string TenDangNhap { get; private set; } = null!;
    public string MatKhau { get; private set; } = null!;
    public string HoTen { get; private set; } = null!;
    public string? MaVaiTro { get; private set; } 
    public string TrangThai { get; private set; } = null!;
    public DateTime NgayTao { get; private set; } 

    private NguoiDungModel() {}

    public NguoiDungModel(
        int maNguoiDung,
        string tenDangNhap,
        string matKhau,
        string hoTen,
        string? maVaiTro,
        string trangThai,
        DateTime ngayTao
    )
    {
        MaNguoiDung = maNguoiDung;
        TenDangNhap = tenDangNhap;
        MatKhau = matKhau;
        HoTen = hoTen;
        MaVaiTro = maVaiTro;
        TrangThai = trangThai;
        NgayTao = ngayTao;
    }

    public static NguoiDungModel Create(CreateNguoiDungFields fields)
    {
        return new NguoiDungModel(
            fields.MaNguoiDung, 
            fields.TenDangNhap, 
            fields.MatKhau, 
            fields.HoTen, 
            fields.MaVaiTro, 
            fields.TrangThai, 
            fields.NgayTao
        );
    }
}