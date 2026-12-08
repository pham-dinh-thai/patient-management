using QuanLyBenhNhan.Models;

namespace QuanLyBenhNhan.Data;

public sealed record LoginAccount(TaiKhoan Account, NguoiDung User);

public static class AuthRepository
{
    public static LoginAccount? FindByUsername(string username)
    {
        const string sql = """
            SELECT tk.MaTaiKhoan, tk.MaNguoiDung, tk.TenDangNhap, tk.MatKhauHash, tk.Salt,
                   tk.NgayTao, tk.LanDangNhapCuoi, tk.TrangThai AS TKTrangThai, tk.DoiMatKhauLanDau,
                   nd.HoTen, nd.MaNhanVien, nd.KhoaPhong, nd.ChucDanh, nd.DienThoai, nd.Email,
                   nd.TrangThai AS NDTrangThai
            FROM dbo.TaiKhoan tk
            JOIN dbo.NguoiDung nd ON nd.MaNguoiDung = tk.MaNguoiDung
            WHERE tk.TenDangNhap = @u
            """;
        var list = Db.Query(sql, r => new LoginAccount(
            new TaiKhoan
            {
                MaTaiKhoan = r.GetString("MaTaiKhoan")!,
                MaNguoiDung = r.GetString("MaNguoiDung")!,
                TenDangNhap = r.GetString("TenDangNhap")!,
                MatKhauHash = r.GetString("MatKhauHash")!,
                Salt = r.GetString("Salt"),
                NgayTao = r.GetDate("NgayTao"),
                LanDangNhapCuoi = r.GetNullableDate("LanDangNhapCuoi"),
                TrangThai = r.GetString("TKTrangThai")!,
                DoiMatKhauLanDau = r.GetBool("DoiMatKhauLanDau")
            },
            new NguoiDung
            {
                MaNguoiDung = r.GetString("MaNguoiDung")!,
                HoTen = r.GetString("HoTen")!,
                MaNhanVien = r.GetString("MaNhanVien"),
                KhoaPhong = r.GetString("KhoaPhong"),
                ChucDanh = r.GetString("ChucDanh"),
                DienThoai = r.GetString("DienThoai"),
                Email = r.GetString("Email"),
                TrangThai = r.GetString("NDTrangThai")!
            }), Db.P("u", username));
        return list.FirstOrDefault();
    }

    public static List<string> GetRoles(string maNguoiDung) =>
        Db.Query("""
            SELECT vt.TenVaiTro
            FROM dbo.NguoiDungVaiTro ndvt
            JOIN dbo.VaiTro vt ON vt.MaVaiTro = ndvt.MaVaiTro
            WHERE ndvt.MaNguoiDung = @id
            ORDER BY vt.TenVaiTro
            """, r => r.GetString("TenVaiTro")!, Db.P("id", maNguoiDung));

    public static HashSet<string> GetPermissions(string maNguoiDung)
    {
        var rows = Db.Query("""
            SELECT DISTINCT q.MaChucNang, q.HanhDong
            FROM dbo.NguoiDungVaiTro ndvt
            JOIN dbo.VaiTroQuyen vtq ON vtq.MaVaiTro = ndvt.MaVaiTro
            JOIN dbo.Quyen q ON q.MaQuyen = vtq.MaQuyen
            WHERE ndvt.MaNguoiDung = @id
            """, r => (Module: r.GetString("MaChucNang")!, Action: r.GetString("HanhDong")!),
            Db.P("id", maNguoiDung));

        var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var row in rows)
            set.Add(row.Module + "|" + row.Action);
        return set;
    }

    public static void TouchLogin(string maTaiKhoan) =>
        Db.Execute("UPDATE dbo.TaiKhoan SET LanDangNhapCuoi = SYSDATETIME() WHERE MaTaiKhoan = @id",
            Db.P("id", maTaiKhoan));

    public static void ChangePassword(string maTaiKhoan, string hash, string salt) =>
        Db.Execute("""
            UPDATE dbo.TaiKhoan
            SET MatKhauHash = @hash, Salt = @salt, DoiMatKhauLanDau = 0
            WHERE MaTaiKhoan = @id
            """, Db.P("hash", hash), Db.P("salt", salt), Db.P("id", maTaiKhoan));
}
