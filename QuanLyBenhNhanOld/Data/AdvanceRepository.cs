using QuanLyBenhNhan.Common;
using QuanLyBenhNhan.Models;

namespace QuanLyBenhNhan.Data;

public static class AdvanceRepository
{
    private const string SelectSql = """
        SELECT pt.MaPhieuThu, pt.MaDotDieuTri, ddt.MaBenhNhan, bn.HoTen AS HoTenBenhNhan,
               pt.NgayThu, pt.SoTien, pt.HinhThucThanhToan, pt.NguoiThu,
               ISNULL(nd.HoTen, N'') AS TenNguoiThu, ddt.TrangThai AS TrangThaiDot,
               pt.TrangThai
        FROM dbo.PhieuThuTamUng pt
        JOIN dbo.DotDieuTri ddt ON ddt.MaDotDieuTri = pt.MaDotDieuTri
        JOIN dbo.BenhNhan bn ON bn.MaBenhNhan = ddt.MaBenhNhan
        LEFT JOIN dbo.NguoiDung nd ON nd.MaNguoiDung = pt.NguoiThu
        """;

    public static List<PhieuThuRow> Search(string? keyword, DateTime? from, DateTime? to, string? trangThai)
    {
        var kw = string.IsNullOrWhiteSpace(keyword) ? null : "%" + keyword.Trim() + "%";
        return Db.Query(SelectSql + """
            WHERE (@kw IS NULL OR pt.MaPhieuThu LIKE @kw OR pt.MaDotDieuTri LIKE @kw
                   OR ddt.MaBenhNhan LIKE @kw OR bn.HoTen LIKE @kw)
              AND (@f IS NULL OR pt.NgayThu >= @f)
              AND (@t IS NULL OR pt.NgayThu < DATEADD(DAY, 1, @t))
              AND (@tt IS NULL OR pt.TrangThai = @tt)
            ORDER BY pt.NgayThu DESC
            """, Map, Db.P("kw", kw),
            Db.P("f", from?.Date ?? (object)DBNull.Value),
            Db.P("t", to?.Date ?? (object)DBNull.Value),
            Db.P("tt", string.IsNullOrWhiteSpace(trangThai) ? DBNull.Value : trangThai));
    }

    public static PhieuThuRow? GetRow(string id) =>
        Db.Query(SelectSql + " WHERE pt.MaPhieuThu = @id", Map, Db.P("id", id)).FirstOrDefault();

    public static decimal Total(string maDotDieuTri) =>
        Db.Scalar<decimal>("""
            SELECT ISNULL(SUM(SoTien), 0) FROM dbo.PhieuThuTamUng
            WHERE MaDotDieuTri = @d AND TrangThai = N'HieuLuc'
            """, Db.P("d", maDotDieuTri));

    public static string Create(PhieuThuTamUng pt)
    {
        if (string.IsNullOrWhiteSpace(pt.MaDotDieuTri))
            throw new BusinessException("Chưa chọn đợt điều trị.");
        if (pt.SoTien <= 0)
            throw new BusinessException("Số tiền tạm ứng phải lớn hơn 0.");

        var status = Db.Scalar<string>("SELECT TrangThai FROM dbo.DotDieuTri WHERE MaDotDieuTri = @d",
            Db.P("d", pt.MaDotDieuTri));
        if (status is null)
            throw new BusinessException("Đợt điều trị không tồn tại.");
        if (status is TT.DaDong)
            throw new BusinessException("Đợt điều trị đã đóng, không thể thu tạm ứng.");

        pt.MaPhieuThu = IdGenerator.NextTransaction("PT", "PhieuThuTamUng", "MaPhieuThu", 4);
        pt.NguoiThu = Session.UserId;
        pt.TrangThai = "HieuLuc";
        if (pt.NgayThu == default)
            pt.NgayThu = DateTime.Now;
        Db.Execute("""
            INSERT INTO dbo.PhieuThuTamUng
                (MaPhieuThu, MaDotDieuTri, NgayThu, SoTien, HinhThucThanhToan, NguoiThu, TrangThai)
            VALUES (@id, @d, @ngay, @tien, @ht, @nguoi, N'HieuLuc')
            """, Db.P("id", pt.MaPhieuThu), Db.P("d", pt.MaDotDieuTri),
            Db.P("ngay", pt.NgayThu), Db.P("tien", pt.SoTien),
            Db.P("ht", pt.HinhThucThanhToan), Db.P("nguoi", pt.NguoiThu));
        return pt.MaPhieuThu;
    }

    public static void Update(PhieuThuTamUng pt)
    {
        if (pt.SoTien <= 0)
            throw new BusinessException("Số tiền tạm ứng phải lớn hơn 0.");
        Db.Execute("""
            UPDATE dbo.PhieuThuTamUng
            SET NgayThu = @ngay, SoTien = @tien, HinhThucThanhToan = @ht
            WHERE MaPhieuThu = @id AND TrangThai = N'HieuLuc'
            """, Db.P("id", pt.MaPhieuThu), Db.P("ngay", pt.NgayThu), Db.P("tien", pt.SoTien),
            Db.P("ht", pt.HinhThucThanhToan));
    }

    public static void Cancel(string maPhieuThu, string reason)
    {
        var paid = Db.Scalar<int>("""
            SELECT COUNT(*) FROM dbo.PhieuThuTamUng pt
            JOIN dbo.HoaDonVienPhi hd ON hd.MaDotDieuTri = pt.MaDotDieuTri
            WHERE pt.MaPhieuThu = @id AND hd.TrangThai = N'DaThanhToan'
            """, Db.P("id", maPhieuThu));
        if (paid > 0)
            throw new BusinessException("Đợt điều trị đã thanh toán, không thể hủy phiếu tạm ứng.");
        Db.Execute("UPDATE dbo.PhieuThuTamUng SET TrangThai = N'DaHuy' WHERE MaPhieuThu = @id",
            Db.P("id", maPhieuThu));
    }

    public static List<string> HinhThucThanhToan() => new()
    {
        "Tiền mặt", "Chuyển khoản", "Thẻ ngân hàng", "Ví điện tử"
    };

    public static List<DotLookup> ActiveDots() =>
        Db.Query("""
            SELECT d.MaDotDieuTri, d.MaBenhNhan, bn.HoTen AS HoTenBenhNhan, d.NgayVao, d.TrangThai
            FROM dbo.DotDieuTri d JOIN dbo.BenhNhan bn ON bn.MaBenhNhan = d.MaBenhNhan
            WHERE d.TrangThai <> N'DaDong'
            ORDER BY d.NgayVao DESC
            """, r => new DotLookup
        {
            MaDotDieuTri = r.GetString("MaDotDieuTri")!,
            MaBenhNhan = r.GetString("MaBenhNhan")!,
            HoTenBenhNhan = r.GetString("HoTenBenhNhan")!,
            NgayVao = r.GetDate("NgayVao"),
            TrangThai = r.GetString("TrangThai")!
        });

    private static PhieuThuRow Map(Microsoft.Data.SqlClient.SqlDataReader r) => new()
    {
        MaPhieuThu = r.GetString("MaPhieuThu")!,
        MaDotDieuTri = r.GetString("MaDotDieuTri")!,
        MaBenhNhan = r.GetString("MaBenhNhan")!,
        HoTenBenhNhan = r.GetString("HoTenBenhNhan")!,
        NgayThu = r.GetDate("NgayThu"),
        SoTien = r.GetDecimal("SoTien"),
        HinhThucThanhToan = r.GetString("HinhThucThanhToan"),
        NguoiThu = r.GetString("NguoiThu"),
        TenNguoiThu = r.GetString("TenNguoiThu")!,
        TrangThaiDot = r.GetString("TrangThaiDot")!,
        TrangThai = r.GetString("TrangThai") ?? "HieuLuc"
    };
}
