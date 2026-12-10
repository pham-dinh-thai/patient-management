using System.Net;
using System.Net.Sockets;
using QuanLyBenhNhan.Models;

namespace QuanLyBenhNhan.Data;

public static class AuditRepository
{
    public static void Write(string? maNguoiDung, string action, string target,
        string? before = null, string? after = null)
    {
        try
        {
            Db.Execute("""
                INSERT INTO dbo.NhatKyHoatDong
                    (MaNguoiDung, ThoiDiem, LoaiThaoTac, DoiTuongTacDong, GiaTriTruoc, GiaTriSau, DiaChiIP)
                VALUES (@u, SYSDATETIME(), @a, @t, @b, @s, @ip)
                """,
                Db.P("u", string.IsNullOrWhiteSpace(maNguoiDung) ? "ND00" : maNguoiDung),
                Db.P("a", action),
                Db.P("t", target),
                Db.P("b", before),
                Db.P("s", after),
                Db.P("ip", LocalIp()));
        }
        catch
        {
            // Nhật ký không được làm hỏng nghiệp vụ chính.
        }
    }

    public static List<NhatKyRow> Search(string? keyword, string? action, DateTime? from, DateTime? to)
    {
        const string sql = """
            SELECT nk.MaNhatKy, nk.ThoiDiem, nd.HoTen AS TenNguoiDung, tk.TenDangNhap,
                   nk.LoaiThaoTac, nk.DoiTuongTacDong, nk.GiaTriTruoc, nk.GiaTriSau, nk.DiaChiIP
            FROM dbo.NhatKyHoatDong nk
            LEFT JOIN dbo.NguoiDung nd ON nd.MaNguoiDung = nk.MaNguoiDung
            LEFT JOIN dbo.TaiKhoan tk ON tk.MaNguoiDung = nk.MaNguoiDung
            WHERE (@k IS NULL OR nk.LoaiThaoTac LIKE @kw OR nk.DoiTuongTacDong LIKE @kw
                   OR nd.HoTen LIKE @kw OR tk.TenDangNhap LIKE @kw)
              AND (@a IS NULL OR nk.LoaiThaoTac = @a)
              AND (@f IS NULL OR nk.ThoiDiem >= @f)
              AND (@t IS NULL OR nk.ThoiDiem < DATEADD(DAY, 1, @t))
            ORDER BY nk.ThoiDiem DESC, nk.MaNhatKy DESC
            """;
        var kw = string.IsNullOrWhiteSpace(keyword) ? null : "%" + keyword.Trim() + "%";
        return Db.Query(sql, r => new NhatKyRow
        {
            MaNhatKy = r.GetLong("MaNhatKy"),
            ThoiDiem = r.GetDate("ThoiDiem"),
            TenNguoiDung = r.GetString("TenNguoiDung"),
            TenDangNhap = r.GetString("TenDangNhap"),
            LoaiThaoTac = r.GetString("LoaiThaoTac"),
            DoiTuongTacDong = r.GetString("DoiTuongTacDong"),
            GiaTriTruoc = r.GetString("GiaTriTruoc"),
            GiaTriSau = r.GetString("GiaTriSau"),
            DiaChiIP = r.GetString("DiaChiIP")
        },
        Db.P("k", kw is null ? DBNull.Value : 1),
        Db.P("kw", kw),
        Db.P("a", string.IsNullOrWhiteSpace(action) ? DBNull.Value : action),
        Db.P("f", from?.Date ?? (object)DBNull.Value),
        Db.P("t", to?.Date ?? (object)DBNull.Value));
    }

    public static List<string> Actions() =>
        Db.Query("SELECT DISTINCT LoaiThaoTac FROM dbo.NhatKyHoatDong WHERE LoaiThaoTac IS NOT NULL ORDER BY LoaiThaoTac",
            r => r.GetString("LoaiThaoTac")!);

    private static string LocalIp()
    {
        try
        {
            return Dns.GetHostAddresses(Dns.GetHostName())
                .FirstOrDefault(a => a.AddressFamily == AddressFamily.InterNetwork)
                ?.ToString() ?? "127.0.0.1";
        }
        catch
        {
            return "127.0.0.1";
        }
    }
}
