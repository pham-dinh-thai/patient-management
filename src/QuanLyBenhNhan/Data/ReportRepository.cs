using QuanLyBenhNhan.Models;

namespace QuanLyBenhNhan.Data;

public static class ReportRepository
{
    public static readonly (string Code, string Name)[] Types =
    {
        ("NhapVien", "Báo cáo nhập viện"),
        ("XuatVien", "Báo cáo xuất viện"),
        ("ThuVienPhi", "Báo cáo thu viện phí"),
        ("TongHop", "Báo cáo tổng hợp")
    };

    public static List<ReportRow> Build(string type, DateTime from, DateTime to)
    {
        var rows = type switch
        {
            "NhapVien" => NhapVien(from, to),
            "XuatVien" => XuatVien(from, to),
            "ThuVienPhi" => ThuVienPhi(from, to),
            _ => NhapVien(from, to).Concat(XuatVien(from, to)).Concat(ThuVienPhi(from, to)).ToList()
        };
        return rows.OrderByDescending(r => r.NgayLap).ToList();
    }

    public static ReportSummary Summarize(IEnumerable<ReportRow> rows)
    {
        var list = rows.ToList();
        return new ReportSummary
        {
            SoLuotNhap = list.Count(r => r.LoaiNghiepVu == "Nhập viện"),
            SoLuotXuat = list.Count(r => r.LoaiNghiepVu == "Xuất viện"),
            TongBanGhi = list.Count,
            TongSoTien = list.Sum(r => r.SoTien)
        };
    }

    private static List<ReportRow> NhapVien(DateTime from, DateTime to) =>
        Db.Query("""
            SELECT pn.MaPhieuNhap AS MaChungTu, pn.NgayNhap AS NgayLap,
                   N'Nhập viện' AS LoaiNghiepVu, CAST(0 AS DECIMAL(18,2)) AS SoTien,
                   ISNULL(nd.HoTen, N'') AS NguoiLap, pn.TrangThai
            FROM dbo.PhieuNhapVien pn
            LEFT JOIN dbo.NguoiDung nd ON nd.MaNguoiDung = pn.NguoiLap
            WHERE pn.NgayNhap >= @f AND pn.NgayNhap < DATEADD(DAY, 1, @t)
            """, Map, Db.P("f", from.Date), Db.P("t", to.Date));

    private static List<ReportRow> XuatVien(DateTime from, DateTime to) =>
        Db.Query("""
            SELECT px.MaPhieuXuat AS MaChungTu, px.NgayXuat AS NgayLap,
                   N'Xuất viện' AS LoaiNghiepVu, CAST(0 AS DECIMAL(18,2)) AS SoTien,
                   ISNULL(nd.HoTen, N'') AS NguoiLap, ddt.TrangThai
            FROM dbo.PhieuXuatVien px
            JOIN dbo.DotDieuTri ddt ON ddt.MaPhieuXuat = px.MaPhieuXuat
            LEFT JOIN dbo.NguoiDung nd ON nd.MaNguoiDung = px.MaBacSiQuyetDinh
            WHERE px.NgayXuat >= @f AND px.NgayXuat < DATEADD(DAY, 1, @t)
            """, Map, Db.P("f", from.Date), Db.P("t", to.Date));

    private static List<ReportRow> ThuVienPhi(DateTime from, DateTime to) =>
        Db.Query("""
            SELECT hd.MaHoaDon AS MaChungTu, hd.NgayLap,
                   N'Thu viện phí' AS LoaiNghiepVu, hd.TienBenhNhanTra AS SoTien,
                   ISNULL(nd.HoTen, N'') AS NguoiLap, hd.TrangThai
            FROM dbo.HoaDonVienPhi hd
            LEFT JOIN dbo.NguoiDung nd ON nd.MaNguoiDung = hd.NguoiLap
            WHERE hd.NgayLap >= @f AND hd.NgayLap < DATEADD(DAY, 1, @t)
            """, Map, Db.P("f", from.Date), Db.P("t", to.Date));

    private static ReportRow Map(Microsoft.Data.SqlClient.SqlDataReader r) => new()
    {
        MaChungTu = r.GetString("MaChungTu")!,
        NgayLap = r.GetDate("NgayLap"),
        LoaiNghiepVu = r.GetString("LoaiNghiepVu")!,
        SoTien = r.GetDecimal("SoTien"),
        NguoiLap = r.GetString("NguoiLap")!,
        TrangThai = r.GetString("TrangThai") ?? ""
    };
}
