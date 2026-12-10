using Microsoft.Data.SqlClient;
using QuanLyBenhNhan.Common;
using QuanLyBenhNhan.Models;

namespace QuanLyBenhNhan.Data;

public static class BangKeRepository
{
    private const string SelectSql = """
        SELECT bk.MaBangKe, ddt.MaDotDieuTri, ddt.MaBenhNhan,
               ISNULL(bn.HoTen, N'') AS HoTenBenhNhan, bk.NgayLap,
               bk.TongChiPhi, bk.ChiPhiBHYT, bk.ChiPhiBenhNhan, bk.TrangThai,
               bk.NguoiLap, ISNULL(nd.HoTen, N'') AS TenNguoiLap
        FROM dbo.BangKeChiPhi bk
        LEFT JOIN dbo.DotDieuTri ddt ON ddt.MaBangKe = bk.MaBangKe
        LEFT JOIN dbo.BenhNhan bn ON bn.MaBenhNhan = ddt.MaBenhNhan
        LEFT JOIN dbo.NguoiDung nd ON nd.MaNguoiDung = bk.NguoiLap
        """;

    public static List<BangKeRow> Search(string? keyword, DateTime? from, DateTime? to, string? trangThai)
    {
        var kw = string.IsNullOrWhiteSpace(keyword) ? null : "%" + keyword.Trim() + "%";
        return Db.Query(SelectSql + """
            WHERE (@kw IS NULL OR bk.MaBangKe LIKE @kw OR ddt.MaDotDieuTri LIKE @kw
                   OR ddt.MaBenhNhan LIKE @kw OR bn.HoTen LIKE @kw)
              AND (@f IS NULL OR bk.NgayLap >= @f)
              AND (@t IS NULL OR bk.NgayLap < DATEADD(DAY, 1, @t))
              AND (@tt IS NULL OR bk.TrangThai = @tt)
            ORDER BY bk.NgayLap DESC
            """, Map, Db.P("kw", kw),
            Db.P("f", from?.Date ?? (object)DBNull.Value),
            Db.P("t", to?.Date ?? (object)DBNull.Value),
            Db.P("tt", string.IsNullOrWhiteSpace(trangThai) ? DBNull.Value : trangThai));
    }

    public static BangKeRow? GetRow(string id) =>
        Db.Query(SelectSql + " WHERE bk.MaBangKe = @id", Map, Db.P("id", id)).FirstOrDefault();

    public static BangKeRow? GetByDot(string maDotDieuTri) =>
        Db.Query(SelectSql + " WHERE ddt.MaDotDieuTri = @d", Map, Db.P("d", maDotDieuTri)).FirstOrDefault();

    public static List<DotLookup> DotsWithoutBangKe() =>
        Db.Query("""
            SELECT d.MaDotDieuTri, d.MaBenhNhan, bn.HoTen AS HoTenBenhNhan, d.NgayVao, d.TrangThai
            FROM dbo.DotDieuTri d JOIN dbo.BenhNhan bn ON bn.MaBenhNhan = d.MaBenhNhan
            WHERE d.MaBangKe IS NULL AND d.TrangThai <> N'DaDong'
            ORDER BY d.NgayVao DESC
            """, r => new DotLookup
        {
            MaDotDieuTri = r.GetString("MaDotDieuTri")!,
            MaBenhNhan = r.GetString("MaBenhNhan")!,
            HoTenBenhNhan = r.GetString("HoTenBenhNhan")!,
            NgayVao = r.GetDate("NgayVao"),
            TrangThai = r.GetString("TrangThai")!
        });

    public static List<ChiTietRow> Details(string maBangKe) =>
        Db.Query("""
            SELECT ct.MaChiTiet, ct.MaBangKe, ct.MaDichVu, dv.TenDichVu, ct.SoLuong,
                   ct.DonGia, ct.ThanhTien, ct.TrongPhamViBHYT
            FROM dbo.ChiTietBangKe ct
            JOIN dbo.DichVu dv ON dv.MaDichVu = ct.MaDichVu
            WHERE ct.MaBangKe = @id
            ORDER BY ct.MaChiTiet
            """, r => new ChiTietRow
        {
            MaChiTiet = r.GetString("MaChiTiet")!,
            MaBangKe = r.GetString("MaBangKe")!,
            MaDichVu = r.GetString("MaDichVu")!,
            TenDichVu = r.GetString("TenDichVu")!,
            SoLuong = r.GetInt("SoLuong"),
            DonGia = r.GetDecimal("DonGia"),
            ThanhTien = r.GetDecimal("ThanhTien"),
            TrongPhamViBHYT = r.GetBool("TrongPhamViBHYT")
        }, Db.P("id", maBangKe));

    public static ChiTietBangKe? GetDetail(string id) =>
        Db.Query("""
            SELECT MaChiTiet, MaBangKe, MaDichVu, SoLuong, DonGia, ThanhTien, TrongPhamViBHYT
            FROM dbo.ChiTietBangKe WHERE MaChiTiet = @id
            """, r => new ChiTietBangKe
        {
            MaChiTiet = r.GetString("MaChiTiet")!,
            MaBangKe = r.GetString("MaBangKe")!,
            MaDichVu = r.GetString("MaDichVu")!,
            SoLuong = r.GetInt("SoLuong"),
            DonGia = r.GetDecimal("DonGia"),
            ThanhTien = r.GetDecimal("ThanhTien"),
            TrongPhamViBHYT = r.GetBool("TrongPhamViBHYT")
        }, Db.P("id", id)).FirstOrDefault();

    public static string CreateForDot(string maDotDieuTri)
    {
        if (string.IsNullOrWhiteSpace(maDotDieuTri))
            throw new BusinessException("Chưa chọn đợt điều trị.");

        var maBangKe = IdGenerator.NextTransaction("BK", "BangKeChiPhi", "MaBangKe", 4);
        using var conn = Db.Open();
        using var tx = conn.BeginTransaction();
        try
        {
            var dot = GetDotInfo(conn, tx, maDotDieuTri);
            if (dot is null)
                throw new BusinessException("Đợt điều trị không tồn tại.");
            if (dot.Value.MaBangKe is not null)
                throw new BusinessException("Đợt điều trị đã có bảng kê chi phí.");
            if (dot.Value.TrangThai == TT.DaDong)
                throw new BusinessException("Đợt điều trị đã đóng, không thể lập bảng kê.");

            Exec(conn, tx, """
                INSERT INTO dbo.BangKeChiPhi
                    (MaBangKe, NgayLap, TongChiPhi, ChiPhiBHYT, ChiPhiBenhNhan, TrangThai, NguoiLap)
                VALUES (@id, SYSDATETIME(), 0, 0, 0, N'ChuaChot', @nguoi)
                """, new SqlParameter("@id", maBangKe), new SqlParameter("@nguoi", Session.UserId));

            Exec(conn, tx, "UPDATE dbo.DotDieuTri SET MaBangKe = @bk WHERE MaDotDieuTri = @d",
                new SqlParameter("@bk", maBangKe), new SqlParameter("@d", maDotDieuTri));

            AddBedCharges(conn, tx, maBangKe, maDotDieuTri);
            Recalc(conn, tx, maBangKe);

            tx.Commit();
            return maBangKe;
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    public static string AddDetail(string maBangKe, string maDichVu, int soLuong, decimal? donGia,
        bool? trongPhamViBhyt)
    {
        if (string.IsNullOrWhiteSpace(maBangKe))
            throw new BusinessException("Chưa chọn bảng kê.");
        if (string.IsNullOrWhiteSpace(maDichVu))
            throw new BusinessException("Chưa chọn dịch vụ.");
        if (soLuong <= 0)
            throw new BusinessException("Số lượng phải lớn hơn 0.");

        var row = GetRow(maBangKe);
        if (row is null)
            throw new BusinessException("Bảng kê không tồn tại.");
        if (row.TrangThai == TT.DaChot)
            throw new BusinessException("Bảng kê đã chốt, không thể thêm chi tiết.");

        var service = DichVuRepository.Get(maDichVu)
            ?? throw new BusinessException("Dịch vụ không tồn tại.");
        if (service.DaXoa)
            throw new BusinessException("Dịch vụ đã bị xóa, không thể sử dụng.");

        var price = donGia ?? service.DonGia;
        if (price < 0)
            throw new BusinessException("Đơn giá không hợp lệ.");
        var bhyt = trongPhamViBhyt ?? service.TrongPhamViBHYT;
        var thanhTien = price * soLuong;
        var maChiTiet = IdGenerator.NextTransaction("CT", "ChiTietBangKe", "MaChiTiet", 4);

        Db.Execute("""
            INSERT INTO dbo.ChiTietBangKe
                (MaChiTiet, MaBangKe, MaDichVu, SoLuong, DonGia, ThanhTien, TrongPhamViBHYT)
            VALUES (@id, @bk, @dv, @sl, @gia, @tt, @bhyt)
            """, Db.P("id", maChiTiet), Db.P("bk", maBangKe), Db.P("dv", maDichVu),
            Db.P("sl", soLuong), Db.P("gia", price), Db.P("tt", thanhTien), Db.P("bhyt", bhyt));
        Recalculate(maBangKe);
        return maChiTiet;
    }

    public static void UpdateDetail(string maChiTiet, int soLuong, decimal donGia, bool? trongPhamViBhyt)
    {
        if (soLuong <= 0)
            throw new BusinessException("Số lượng phải lớn hơn 0.");
        if (donGia < 0)
            throw new BusinessException("Đơn giá không hợp lệ.");

        var detail = GetDetail(maChiTiet) ?? throw new BusinessException("Chi tiết bảng kê không tồn tại.");
        var row = GetRow(detail.MaBangKe);
        if (row is null)
            throw new BusinessException("Bảng kê không tồn tại.");
        if (row.TrangThai == TT.DaChot)
            throw new BusinessException("Bảng kê đã chốt, không thể sửa chi tiết.");

        Db.Execute("""
            UPDATE dbo.ChiTietBangKe
            SET SoLuong = @sl, DonGia = @gia, ThanhTien = @tt, TrongPhamViBHYT = @bhyt
            WHERE MaChiTiet = @id
            """, Db.P("id", maChiTiet), Db.P("sl", soLuong), Db.P("gia", donGia),
            Db.P("tt", soLuong * donGia), Db.P("bhyt", trongPhamViBhyt ?? detail.TrongPhamViBHYT));
        Recalculate(detail.MaBangKe);
    }

    public static void DeleteDetail(string maChiTiet)
    {
        var detail = GetDetail(maChiTiet) ?? throw new BusinessException("Chi tiết bảng kê không tồn tại.");
        var row = GetRow(detail.MaBangKe);
        if (row is null)
            throw new BusinessException("Bảng kê không tồn tại.");
        if (row.TrangThai == TT.DaChot)
            throw new BusinessException("Bảng kê đã chốt, không thể xóa chi tiết.");
        Db.Execute("DELETE FROM dbo.ChiTietBangKe WHERE MaChiTiet = @id", Db.P("id", maChiTiet));
        Recalculate(detail.MaBangKe);
    }

    public static void Recalculate(string maBangKe)
    {
        using var conn = Db.Open();
        using var tx = conn.BeginTransaction();
        try
        {
            Recalc(conn, tx, maBangKe);
            tx.Commit();
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    public static void Close(string maBangKe)
    {
        var count = Db.Scalar<int>("SELECT COUNT(*) FROM dbo.ChiTietBangKe WHERE MaBangKe = @id", Db.P("id", maBangKe));
        if (count == 0)
            throw new BusinessException("Bảng kê chưa có chi tiết, không thể chốt.");
        Db.Execute("UPDATE dbo.BangKeChiPhi SET TrangThai = N'DaChot' WHERE MaBangKe = @id", Db.P("id", maBangKe));
    }

    public static void Cancel(string maBangKe, string reason)
    {
        var row = GetRow(maBangKe) ?? throw new BusinessException("Bảng kê không tồn tại.");
        if (row.TrangThai == TT.DaHuy)
            throw new BusinessException("Bảng kê đã bị hủy.");
        if (!string.IsNullOrWhiteSpace(row.MaDotDieuTri))
        {
            var invoice = Db.Scalar<int>(
                "SELECT COUNT(*) FROM dbo.HoaDonVienPhi WHERE MaDotDieuTri = @d AND TrangThai <> N'DaHuy'",
                Db.P("d", row.MaDotDieuTri));
            if (invoice > 0)
                throw new BusinessException("Đợt điều trị đã có hóa đơn, không thể hủy bảng kê.");
        }

        using var conn = Db.Open();
        using var tx = conn.BeginTransaction();
        try
        {
            Exec(conn, tx, "UPDATE dbo.BangKeChiPhi SET TrangThai = N'DaHuy' WHERE MaBangKe = @id",
                new SqlParameter("@id", maBangKe));
            Exec(conn, tx, "UPDATE dbo.DotDieuTri SET MaBangKe = NULL WHERE MaBangKe = @id",
                new SqlParameter("@id", maBangKe));
            tx.Commit();
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    private static void AddBedCharges(SqlConnection conn, SqlTransaction tx, string maBangKe, string maDotDieuTri)
    {
        var periods = new List<(string BedCode, string? LoaiGiuong, decimal Gia, DateTime Start, DateTime? End)>();
        using (var cmd = new SqlCommand("""
            SELECT g.MaGiuong, g.LoaiGiuong, g.GiaGiuong, pg.NgayBatDau, pg.NgayKetThuc
            FROM dbo.PhanGiuong pg JOIN dbo.Giuong g ON g.MaGiuong = pg.MaGiuong
            WHERE pg.MaDotDieuTri = @d ORDER BY pg.NgayBatDau
            """, conn, tx))
        {
            cmd.Parameters.Add(new SqlParameter("@d", maDotDieuTri));
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                periods.Add((
                    reader.GetString(0),
                    reader.IsDBNull(1) ? null : reader.GetString(1),
                    reader.GetDecimal(2),
                    reader.GetDateTime(3),
                    reader.IsDBNull(4) ? null : reader.GetDateTime(4)));
            }
        }

        foreach (var p in periods)
        {
            var isDichVu = (p.LoaiGiuong ?? "").Contains("Dịch vụ", StringComparison.OrdinalIgnoreCase)
                           || (p.LoaiGiuong ?? "").Contains("dich vu", StringComparison.OrdinalIgnoreCase);
            var serviceCode = isDichVu ? "DV12" : "DV11";
            var exists = Scalar(conn, tx, "SELECT COUNT(*) FROM dbo.DichVu WHERE MaDichVu = @id",
                new SqlParameter("@id", serviceCode));
            if (exists == 0)
                continue;

            var end = p.End ?? DateTime.Now;
            var days = Math.Max(1, (end.Date - p.Start.Date).Days + 1);
            var detailId = IdGenerator.NextTransaction("CT", "ChiTietBangKe", "MaChiTiet", 4);
            Exec(conn, tx, """
                INSERT INTO dbo.ChiTietBangKe
                    (MaChiTiet, MaBangKe, MaDichVu, SoLuong, DonGia, ThanhTien, TrongPhamViBHYT)
                VALUES (@id, @bk, @dv, @sl, @gia, @tt, 1)
                """, new SqlParameter("@id", detailId), new SqlParameter("@bk", maBangKe),
                new SqlParameter("@dv", serviceCode), new SqlParameter("@sl", days),
                new SqlParameter("@gia", p.Gia), new SqlParameter("@tt", p.Gia * days));
        }
    }

    private static void Recalc(SqlConnection conn, SqlTransaction tx, string maBangKe)
    {
        Exec(conn, tx, """
            UPDATE bk
            SET TongChiPhi = x.Tong,
                ChiPhiBHYT = x.Bh,
                ChiPhiBenhNhan = x.Tong - x.Bh
            FROM dbo.BangKeChiPhi bk
            CROSS APPLY (
                SELECT ISNULL(SUM(ThanhTien), 0) AS Tong,
                       ISNULL(SUM(CASE WHEN TrongPhamViBHYT = 1 THEN ThanhTien ELSE 0 END), 0) AS Bh
                FROM dbo.ChiTietBangKe WHERE MaBangKe = @id
            ) x
            WHERE bk.MaBangKe = @id
            """, new SqlParameter("@id", maBangKe));
    }

    private static (string? MaBangKe, string TrangThai)? GetDotInfo(SqlConnection conn, SqlTransaction tx, string maDotDieuTri)
    {
        using var cmd = new SqlCommand(
            "SELECT MaBangKe, TrangThai FROM dbo.DotDieuTri WHERE MaDotDieuTri = @d", conn, tx);
        cmd.Parameters.Add(new SqlParameter("@d", maDotDieuTri));
        using var reader = cmd.ExecuteReader();
        if (!reader.Read())
            return null;
        return (reader.IsDBNull(0) ? null : reader.GetString(0), reader.GetString(1));
    }

    private static int Scalar(SqlConnection conn, SqlTransaction tx, string sql, params SqlParameter[] p)
    {
        using var cmd = new SqlCommand(sql, conn, tx);
        cmd.Parameters.AddRange(p);
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    private static void Exec(SqlConnection conn, SqlTransaction tx, string sql, params SqlParameter[] p)
    {
        using var cmd = new SqlCommand(sql, conn, tx);
        cmd.Parameters.AddRange(p);
        cmd.ExecuteNonQuery();
    }

    private static BangKeRow Map(SqlDataReader r) => new()
    {
        MaBangKe = r.GetString("MaBangKe")!,
        MaDotDieuTri = r.GetString("MaDotDieuTri") ?? "",
        MaBenhNhan = r.GetString("MaBenhNhan") ?? "",
        HoTenBenhNhan = r.GetString("HoTenBenhNhan")!,
        NgayLap = r.GetDate("NgayLap"),
        TongChiPhi = r.GetDecimal("TongChiPhi"),
        ChiPhiBHYT = r.GetDecimal("ChiPhiBHYT"),
        ChiPhiBenhNhan = r.GetDecimal("ChiPhiBenhNhan"),
        TrangThai = r.GetString("TrangThai")!,
        NguoiLap = r.GetString("NguoiLap"),
        TenNguoiLap = r.GetString("TenNguoiLap")!
    };
}
