using Microsoft.Data.SqlClient;
using QuanLyBenhNhan.Common;
using QuanLyBenhNhan.Models;

namespace QuanLyBenhNhan.Data;

public static class InvoiceRepository
{
    private const string SelectSql = """
        SELECT hd.MaHoaDon, hd.MaDotDieuTri, ddt.MaBenhNhan,
               ISNULL(bn.HoTen, N'') AS HoTenBenhNhan, hd.NgayLap,
               hd.TongChiPhi, hd.TienBHYTTra, hd.TienBenhNhanTra,
               hd.TienTamUng, hd.TienConLai, hd.TrangThai,
               hd.NguoiLap, ISNULL(nd.HoTen, N'') AS TenNguoiLap
        FROM dbo.HoaDonVienPhi hd
        JOIN dbo.DotDieuTri ddt ON ddt.MaDotDieuTri = hd.MaDotDieuTri
        JOIN dbo.BenhNhan bn ON bn.MaBenhNhan = ddt.MaBenhNhan
        LEFT JOIN dbo.NguoiDung nd ON nd.MaNguoiDung = hd.NguoiLap
        """;

    public static List<HoaDonRow> Search(string? keyword, DateTime? from, DateTime? to, string? trangThai)
    {
        var kw = string.IsNullOrWhiteSpace(keyword) ? null : "%" + keyword.Trim() + "%";
        return Db.Query(SelectSql + """
            WHERE (@kw IS NULL OR hd.MaHoaDon LIKE @kw OR hd.MaDotDieuTri LIKE @kw
                   OR ddt.MaBenhNhan LIKE @kw OR bn.HoTen LIKE @kw)
              AND (@f IS NULL OR hd.NgayLap >= @f)
              AND (@t IS NULL OR hd.NgayLap < DATEADD(DAY, 1, @t))
              AND (@tt IS NULL OR hd.TrangThai = @tt)
            ORDER BY hd.NgayLap DESC
            """, Map, Db.P("kw", kw),
            Db.P("f", from?.Date ?? (object)DBNull.Value),
            Db.P("t", to?.Date ?? (object)DBNull.Value),
            Db.P("tt", string.IsNullOrWhiteSpace(trangThai) ? DBNull.Value : trangThai));
    }

    public static HoaDonRow? GetRow(string id) =>
        Db.Query(SelectSql + " WHERE hd.MaHoaDon = @id", Map, Db.P("id", id)).FirstOrDefault();

    public static List<DotLookup> EligibleDots() =>
        Db.Query("""
            SELECT d.MaDotDieuTri, d.MaBenhNhan, bn.HoTen AS HoTenBenhNhan, d.NgayVao, d.TrangThai
            FROM dbo.DotDieuTri d
            JOIN dbo.BenhNhan bn ON bn.MaBenhNhan = d.MaBenhNhan
            JOIN dbo.BangKeChiPhi bk ON bk.MaBangKe = d.MaBangKe
            WHERE bk.TrangThai = N'DaChot'
              AND NOT EXISTS (SELECT 1 FROM dbo.HoaDonVienPhi hd
                              WHERE hd.MaDotDieuTri = d.MaDotDieuTri AND hd.TrangThai <> N'DaHuy')
            ORDER BY d.NgayVao DESC
            """, r => new DotLookup
        {
            MaDotDieuTri = r.GetString("MaDotDieuTri")!,
            MaBenhNhan = r.GetString("MaBenhNhan")!,
            HoTenBenhNhan = r.GetString("HoTenBenhNhan")!,
            NgayVao = r.GetDate("NgayVao"),
            TrangThai = r.GetString("TrangThai")!
        });

    public static InvoicePreview Preview(string maDotDieuTri)
    {
        if (string.IsNullOrWhiteSpace(maDotDieuTri))
            throw new BusinessException("Chưa chọn đợt điều trị.");

        var rows = Db.Query("""
            SELECT ddt.MaDotDieuTri, ddt.MaBenhNhan, bn.HoTen AS HoTenBenhNhan,
                   l.TenLoai, l.TyLeHuong, l.LaBHYT,
                   bk.MaBangKe, bk.TongChiPhi, bk.ChiPhiBHYT, bk.TrangThai AS BKTrangThai
            FROM dbo.DotDieuTri ddt
            JOIN dbo.BenhNhan bn ON bn.MaBenhNhan = ddt.MaBenhNhan
            JOIN dbo.PhieuNhapVien pn ON pn.MaPhieuNhap = ddt.MaPhieuNhap
            JOIN dbo.LoaiDoiTuongThanhToan l ON l.MaLoai = pn.MaDoiTuongThanhToan
            LEFT JOIN dbo.BangKeChiPhi bk ON bk.MaBangKe = ddt.MaBangKe
            WHERE ddt.MaDotDieuTri = @d
            """, r => new
        {
            MaDot = r.GetString("MaDotDieuTri")!,
            MaBenhNhan = r.GetString("MaBenhNhan")!,
            HoTen = r.GetString("HoTenBenhNhan")!,
            TenLoai = r.GetString("TenLoai")!,
            TyLe = r.GetDecimal("TyLeHuong"),
            LaBHYT = r.GetBool("LaBHYT"),
            MaBangKe = r.GetString("MaBangKe"),
            Tong = r.GetNullableDecimal("TongChiPhi") ?? 0,
            ChiPhiBHYT = r.GetNullableDecimal("ChiPhiBHYT") ?? 0,
            BKTrangThai = r.GetString("BKTrangThai")
        }, Db.P("d", maDotDieuTri));

        var d = rows.FirstOrDefault() ?? throw new BusinessException("Đợt điều trị không tồn tại.");
        if (d.MaBangKe is null)
            throw new BusinessException("Đợt điều trị chưa có bảng kê chi phí.");
        if (d.BKTrangThai != TT.DaChot)
            throw new BusinessException("Bảng kê chi phí chưa được chốt.");

        var tyLe = d.LaBHYT ? d.TyLe : 0m;
        var bhyt = Math.Round(d.ChiPhiBHYT * tyLe, 0, MidpointRounding.AwayFromZero);
        var benhNhanTra = d.Tong - bhyt;
        var tamUng = AdvanceRepository.Total(maDotDieuTri);

        return new InvoicePreview
        {
            MaDotDieuTri = d.MaDot,
            MaBenhNhan = d.MaBenhNhan,
            HoTenBenhNhan = d.HoTen,
            TenLoai = d.TenLoai,
            TyLeHuong = tyLe,
            TongChiPhi = d.Tong,
            ChiPhiBHYT = d.ChiPhiBHYT,
            TienBHYTTra = bhyt,
            TienBenhNhanTra = benhNhanTra,
            TienTamUng = tamUng,
            TienConLai = benhNhanTra - tamUng
        };
    }

    public static string Create(string maDotDieuTri)
    {
        var preview = Preview(maDotDieuTri);
        var existing = Db.Scalar<int>(
            "SELECT COUNT(*) FROM dbo.HoaDonVienPhi WHERE MaDotDieuTri = @d AND TrangThai <> N'DaHuy'",
            Db.P("d", maDotDieuTri));
        if (existing > 0)
            throw new BusinessException("Đợt điều trị đã có hóa đơn viện phí.");

        var maHoaDon = IdGenerator.NextTransaction("HD", "HoaDonVienPhi", "MaHoaDon", 4);
        Db.Execute("""
            INSERT INTO dbo.HoaDonVienPhi
                (MaHoaDon, MaDotDieuTri, NgayLap, TongChiPhi, TienBHYTTra,
                 TienBenhNhanTra, TienTamUng, TienConLai, TrangThai, NguoiLap)
            VALUES (@id, @d, SYSDATETIME(), @tong, @bhyt, @bn, @tu, @cl, N'ChuaThanhToan', @nguoi)
            """, Db.P("id", maHoaDon), Db.P("d", maDotDieuTri), Db.P("tong", preview.TongChiPhi),
            Db.P("bhyt", preview.TienBHYTTra), Db.P("bn", preview.TienBenhNhanTra),
            Db.P("tu", preview.TienTamUng), Db.P("cl", preview.TienConLai),
            Db.P("nguoi", Session.UserId));
        return maHoaDon;
    }

    public static void Recalculate(string maHoaDon)
    {
        var row = GetRow(maHoaDon) ?? throw new BusinessException("Hóa đơn không tồn tại.");
        if (row.TrangThai == TT.DaThanhToan)
            throw new BusinessException("Hóa đơn đã thanh toán, không thể tính lại.");
        if (row.TrangThai == TT.DaHuy)
            throw new BusinessException("Hóa đơn đã hủy.");

        var p = Preview(row.MaDotDieuTri);
        Db.Execute("""
            UPDATE dbo.HoaDonVienPhi
            SET TongChiPhi = @tong, TienBHYTTra = @bhyt, TienBenhNhanTra = @bn,
                TienTamUng = @tu, TienConLai = @cl
            WHERE MaHoaDon = @id
            """, Db.P("id", maHoaDon), Db.P("tong", p.TongChiPhi), Db.P("bhyt", p.TienBHYTTra),
            Db.P("bn", p.TienBenhNhanTra), Db.P("tu", p.TienTamUng), Db.P("cl", p.TienConLai));
    }

    public static void Pay(string maHoaDon, string hinhThuc)
    {
        var row = GetRow(maHoaDon) ?? throw new BusinessException("Hóa đơn không tồn tại.");
        if (row.TrangThai == TT.DaThanhToan)
            throw new BusinessException("Hóa đơn đã được thanh toán.");
        if (row.TrangThai == TT.DaHuy)
            throw new BusinessException("Hóa đơn đã bị hủy.");

        using var conn = Db.Open();
        using var tx = conn.BeginTransaction();
        try
        {
            var conLai = row.TienConLai;
            if (conLai > 0)
            {
                var maPhieuThu = IdGenerator.NextTransaction("PT", "PhieuThuTamUng", "MaPhieuThu", 4);
                Exec(conn, tx, """
                    INSERT INTO dbo.PhieuThuTamUng
                        (MaPhieuThu, MaDotDieuTri, NgayThu, SoTien, HinhThucThanhToan, NguoiThu, TrangThai)
                    VALUES (@id, @d, SYSDATETIME(), @tien, @ht, @nguoi, N'HieuLuc')
                    """, new SqlParameter("@id", maPhieuThu), new SqlParameter("@d", row.MaDotDieuTri),
                    new SqlParameter("@tien", conLai), new SqlParameter("@ht", hinhThuc),
                    new SqlParameter("@nguoi", Session.UserId));

                Exec(conn, tx, """
                    UPDATE dbo.HoaDonVienPhi
                    SET TienTamUng = TienTamUng + @tien, TienConLai = 0, TrangThai = N'DaThanhToan'
                    WHERE MaHoaDon = @id
                    """, new SqlParameter("@tien", conLai), new SqlParameter("@id", maHoaDon));
            }
            else
            {
                Exec(conn, tx, """
                    UPDATE dbo.HoaDonVienPhi SET TrangThai = N'DaThanhToan' WHERE MaHoaDon = @id
                    """, new SqlParameter("@id", maHoaDon));
            }

            tx.Commit();
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    public static void Cancel(string maHoaDon, string reason)
    {
        var row = GetRow(maHoaDon) ?? throw new BusinessException("Hóa đơn không tồn tại.");
        if (row.TrangThai == TT.DaThanhToan)
            throw new BusinessException("Hóa đơn đã thanh toán, không thể hủy.");
        Db.Execute("UPDATE dbo.HoaDonVienPhi SET TrangThai = N'DaHuy' WHERE MaHoaDon = @id",
            Db.P("id", maHoaDon));
    }

    private static HoaDonRow Map(SqlDataReader r) => new()
    {
        MaHoaDon = r.GetString("MaHoaDon")!,
        MaDotDieuTri = r.GetString("MaDotDieuTri")!,
        MaBenhNhan = r.GetString("MaBenhNhan")!,
        HoTenBenhNhan = r.GetString("HoTenBenhNhan")!,
        NgayLap = r.GetDate("NgayLap"),
        TongChiPhi = r.GetDecimal("TongChiPhi"),
        TienBHYTTra = r.GetDecimal("TienBHYTTra"),
        TienBenhNhanTra = r.GetDecimal("TienBenhNhanTra"),
        TienTamUng = r.GetDecimal("TienTamUng"),
        TienConLai = r.GetDecimal("TienConLai"),
        TrangThai = r.GetString("TrangThai")!,
        NguoiLap = r.GetString("NguoiLap"),
        TenNguoiLap = r.GetString("TenNguoiLap")!
    };

    private static void Exec(SqlConnection conn, SqlTransaction tx, string sql, params SqlParameter[] p)
    {
        using var cmd = new SqlCommand(sql, conn, tx);
        cmd.Parameters.AddRange(p);
        cmd.ExecuteNonQuery();
    }
}
