using Microsoft.Data.SqlClient;
using QuanLyBenhNhan.Common;
using QuanLyBenhNhan.Models;

namespace QuanLyBenhNhan.Data;

public static class DischargeRepository
{
    private const string SelectSql = """
        SELECT px.MaPhieuXuat, ddt.MaDotDieuTri, ddt.MaBenhNhan,
               bn.HoTen AS HoTenBenhNhan, px.NgayXuat, px.ChanDoanRaVien,
               px.TinhTrangRa, px.HinhThucRaVien, px.GhiChu, px.MaBacSiQuyetDinh,
               ISNULL(nd.HoTen, N'') AS TenBacSi, px.NgayTaoPhieu, px.DaBiXoa,
               ddt.TrangThai AS TrangThaiDot,
               ISNULL(k.TenKhoa, N'') AS TenKhoa,
               ISNULL(p.TenPhong, N'') AS TenPhong,
               ISNULL(g.TenGiuong, N'') AS TenGiuong
        FROM dbo.PhieuXuatVien px
        JOIN dbo.DotDieuTri ddt ON ddt.MaPhieuXuat = px.MaPhieuXuat
        JOIN dbo.BenhNhan bn ON bn.MaBenhNhan = ddt.MaBenhNhan
        LEFT JOIN dbo.NguoiDung nd ON nd.MaNguoiDung = px.MaBacSiQuyetDinh
        OUTER APPLY (
            SELECT TOP 1 MaGiuong FROM dbo.PhanGiuong
            WHERE MaDotDieuTri = ddt.MaDotDieuTri ORDER BY NgayBatDau DESC
        ) pg
        LEFT JOIN dbo.Giuong g ON g.MaGiuong = pg.MaGiuong
        LEFT JOIN dbo.Phong p ON p.MaPhong = g.MaPhong
        LEFT JOIN dbo.Khoa k ON k.MaKhoa = p.MaKhoa
        """;

    public static List<PhieuXuatRow> Search(string? keyword, DateTime? from, DateTime? to, bool? daBiXoa)
    {
        var kw = string.IsNullOrWhiteSpace(keyword) ? null : "%" + keyword.Trim() + "%";
        return Db.Query(SelectSql + """
            WHERE (@kw IS NULL OR px.MaPhieuXuat LIKE @kw OR ddt.MaBenhNhan LIKE @kw OR bn.HoTen LIKE @kw)
              AND (@f IS NULL OR px.NgayXuat >= @f)
              AND (@t IS NULL OR px.NgayXuat < DATEADD(DAY, 1, @t))
              AND (@dx IS NULL OR px.DaBiXoa = @dx)
            ORDER BY px.NgayXuat DESC
            """, Map, Db.P("kw", kw),
            Db.P("f", from?.Date ?? (object)DBNull.Value),
            Db.P("t", to?.Date ?? (object)DBNull.Value),
            Db.P("dx", daBiXoa.HasValue ? (daBiXoa.Value ? 1 : 0) : DBNull.Value));
    }

    public static PhieuXuatRow? GetRow(string id) =>
        Db.Query(SelectSql + " WHERE px.MaPhieuXuat = @id", Map, Db.P("id", id)).FirstOrDefault();

    public static List<LookupItem> BacSiLookup() =>
        Db.Query("""
            SELECT MaNguoiDung, HoTen FROM dbo.NguoiDung
            WHERE TrangThai = N'HoatDong' AND (ChucDanh LIKE N'%Bác sĩ%' OR ChucDanh LIKE N'%Ban quản lý%')
            ORDER BY HoTen
            """, r => new LookupItem { Id = r.GetString("MaNguoiDung")!, Name = r.GetString("HoTen")! });

    public static List<DotLookup> ActiveDots() =>
        Db.Query("""
            SELECT d.MaDotDieuTri, d.MaBenhNhan, bn.HoTen AS HoTenBenhNhan, d.NgayVao, d.TrangThai
            FROM dbo.DotDieuTri d JOIN dbo.BenhNhan bn ON bn.MaBenhNhan = d.MaBenhNhan
            WHERE d.TrangThai = N'DangDieuTri' AND d.MaPhieuXuat IS NULL
            ORDER BY d.NgayVao DESC
            """, r => new DotLookup
        {
            MaDotDieuTri = r.GetString("MaDotDieuTri")!,
            MaBenhNhan = r.GetString("MaBenhNhan")!,
            HoTenBenhNhan = r.GetString("HoTenBenhNhan")!,
            NgayVao = r.GetDate("NgayVao"),
            TrangThai = r.GetString("TrangThai")!
        });

    public static string Create(string maDotDieuTri, PhieuXuatVien px, bool closeBed)
    {
        if (string.IsNullOrWhiteSpace(maDotDieuTri))
            throw new BusinessException("Chưa chọn đợt điều trị.");
        if (px.NgayXuat > DateTime.Now.AddMinutes(5))
            throw new BusinessException("Ngày xuất viện không hợp lệ.");

        var maPhieuXuat = IdGenerator.NextTransaction("PX", "PhieuXuatVien", "MaPhieuXuat", 4);

        using var conn = Db.Open();
        using var tx = conn.BeginTransaction();
        try
        {
            var dotStatus = ScalarString(conn, tx,
                "SELECT TrangThai FROM dbo.DotDieuTri WHERE MaDotDieuTri = @d",
                new SqlParameter("@d", maDotDieuTri));
            if (dotStatus is null)
                throw new BusinessException("Đợt điều trị không tồn tại.");
            if (dotStatus != TT.DangDieuTri)
                throw new BusinessException("Đợt điều trị không còn ở trạng thái đang điều trị.");

            var existing = Scalar(conn, tx,
                "SELECT COUNT(*) FROM dbo.PhieuXuatVien px JOIN dbo.DotDieuTri d ON d.MaPhieuXuat = px.MaPhieuXuat WHERE d.MaDotDieuTri = @d AND px.DaBiXoa = 0",
                new SqlParameter("@d", maDotDieuTri));
            if (existing > 0)
                throw new BusinessException("Đợt điều trị đã có phiếu xuất viện.");

            px.MaPhieuXuat = maPhieuXuat;
            px.NgayTaoPhieu = DateTime.Now;
            px.DaBiXoa = false;
            px.MaBacSiQuyetDinh = string.IsNullOrWhiteSpace(px.MaBacSiQuyetDinh) ? Session.UserId : px.MaBacSiQuyetDinh;

            Exec(conn, tx, """
                INSERT INTO dbo.PhieuXuatVien
                    (MaPhieuXuat, NgayXuat, ChanDoanRaVien, TinhTrangRa, HinhThucRaVien,
                     GhiChu, MaBacSiQuyetDinh, NgayTaoPhieu, DaBiXoa)
                VALUES (@id, @ngay, @cd, @tt, @ht, @gc, @bs, @tao, 0)
                """,
                new SqlParameter("@id", px.MaPhieuXuat), new SqlParameter("@ngay", px.NgayXuat),
                new SqlParameter("@cd", (object?)px.ChanDoanRaVien ?? DBNull.Value),
                new SqlParameter("@tt", (object?)px.TinhTrangRa ?? DBNull.Value),
                new SqlParameter("@ht", px.HinhThucRaVien),
                new SqlParameter("@gc", (object?)px.GhiChu ?? DBNull.Value),
                new SqlParameter("@bs", (object?)px.MaBacSiQuyetDinh ?? DBNull.Value),
                new SqlParameter("@tao", px.NgayTaoPhieu));

            Exec(conn, tx, """
                UPDATE dbo.DotDieuTri
                SET MaPhieuXuat = @px, NgayRa = @ngay, TrangThai = N'DaRaVien'
                WHERE MaDotDieuTri = @d
                """, new SqlParameter("@px", px.MaPhieuXuat), new SqlParameter("@ngay", px.NgayXuat),
                new SqlParameter("@d", maDotDieuTri));

            if (closeBed)
                CloseBeds(conn, tx, maDotDieuTri);

            tx.Commit();
            return maPhieuXuat;
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    public static void Update(string maPhieuXuat, PhieuXuatVien px)
    {
        using var conn = Db.Open();
        using var tx = conn.BeginTransaction();
        try
        {
            Exec(conn, tx, """
                UPDATE dbo.PhieuXuatVien
                SET NgayXuat = @ngay, ChanDoanRaVien = @cd, TinhTrangRa = @tt,
                    HinhThucRaVien = @ht, GhiChu = @gc, MaBacSiQuyetDinh = @bs
                WHERE MaPhieuXuat = @id
                """,
                new SqlParameter("@id", maPhieuXuat), new SqlParameter("@ngay", px.NgayXuat),
                new SqlParameter("@cd", (object?)px.ChanDoanRaVien ?? DBNull.Value),
                new SqlParameter("@tt", (object?)px.TinhTrangRa ?? DBNull.Value),
                new SqlParameter("@ht", px.HinhThucRaVien),
                new SqlParameter("@gc", (object?)px.GhiChu ?? DBNull.Value),
                new SqlParameter("@bs", (object?)px.MaBacSiQuyetDinh ?? DBNull.Value));

            Exec(conn, tx, """
                UPDATE dbo.DotDieuTri SET NgayRa = @ngay
                WHERE MaPhieuXuat = @id
                """, new SqlParameter("@ngay", px.NgayXuat), new SqlParameter("@id", maPhieuXuat));

            tx.Commit();
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    public static void Cancel(string maPhieuXuat)
    {
        using var conn = Db.Open();
        using var tx = conn.BeginTransaction();
        try
        {
            var dot = ScalarString(conn, tx,
                "SELECT MaDotDieuTri FROM dbo.DotDieuTri WHERE MaPhieuXuat = @id",
                new SqlParameter("@id", maPhieuXuat));
            if (dot is null)
                throw new BusinessException("Phiếu xuất viện không tồn tại hoặc đã bị hủy.");

            var invoice = Scalar(conn, tx,
                "SELECT COUNT(*) FROM dbo.HoaDonVienPhi WHERE MaDotDieuTri = @d AND TrangThai <> N'DaHuy'",
                new SqlParameter("@d", dot));
            if (invoice > 0)
                throw new BusinessException("Đợt điều trị đã có hóa đơn, không thể hủy phiếu xuất viện.");

            Exec(conn, tx, "UPDATE dbo.PhieuXuatVien SET DaBiXoa = 1 WHERE MaPhieuXuat = @id",
                new SqlParameter("@id", maPhieuXuat));

            Exec(conn, tx, """
                UPDATE dbo.DotDieuTri SET MaPhieuXuat = NULL, NgayRa = NULL, TrangThai = N'DangDieuTri'
                WHERE MaDotDieuTri = @d
                """, new SqlParameter("@d", dot));

            var lastBed = ScalarString(conn, tx, """
                SELECT TOP 1 MaGiuong FROM dbo.PhanGiuong
                WHERE MaDotDieuTri = @d ORDER BY NgayBatDau DESC
                """, new SqlParameter("@d", dot));
            if (lastBed is not null)
            {
                var bedStatus = ScalarString(conn, tx,
                    "SELECT TrangThai FROM dbo.Giuong WHERE MaGiuong = @g",
                    new SqlParameter("@g", lastBed));
                if (bedStatus == TT.Trong)
                {
                    Exec(conn, tx, """
                        UPDATE dbo.PhanGiuong SET NgayKetThuc = NULL
                        WHERE MaDotDieuTri = @d AND MaGiuong = @g
                        """, new SqlParameter("@d", dot), new SqlParameter("@g", lastBed));
                    Exec(conn, tx, "UPDATE dbo.Giuong SET TrangThai = N'DangSuDung' WHERE MaGiuong = @g",
                        new SqlParameter("@g", lastBed));
                }
            }

            tx.Commit();
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    private static void CloseBeds(SqlConnection conn, SqlTransaction tx, string maDotDieuTri)
    {
        var beds = new List<string>();
        using (var cmd = new SqlCommand("""
            SELECT MaGiuong FROM dbo.PhanGiuong WHERE MaDotDieuTri = @d AND NgayKetThuc IS NULL
            """, conn, tx))
        {
            cmd.Parameters.Add(new SqlParameter("@d", maDotDieuTri));
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                if (!reader.IsDBNull(0))
                    beds.Add(reader.GetString(0));
            }
        }

        foreach (var bed in beds)
        {
            Exec(conn, tx, """
                UPDATE dbo.PhanGiuong SET NgayKetThuc = @now
                WHERE MaDotDieuTri = @d AND MaGiuong = @g AND NgayKetThuc IS NULL
                """, new SqlParameter("@now", DateTime.Now),
                new SqlParameter("@d", maDotDieuTri), new SqlParameter("@g", bed));
            Exec(conn, tx, "UPDATE dbo.Giuong SET TrangThai = N'Trong' WHERE MaGiuong = @g",
                new SqlParameter("@g", bed));
        }
    }

    private static PhieuXuatRow Map(SqlDataReader r) => new()
    {
        MaPhieuXuat = r.GetString("MaPhieuXuat")!,
        MaDotDieuTri = r.GetString("MaDotDieuTri")!,
        MaBenhNhan = r.GetString("MaBenhNhan")!,
        HoTenBenhNhan = r.GetString("HoTenBenhNhan")!,
        NgayXuat = r.GetDate("NgayXuat"),
        ChanDoanRaVien = r.GetString("ChanDoanRaVien"),
        TinhTrangRa = r.GetString("TinhTrangRa"),
        HinhThucRaVien = r.GetString("HinhThucRaVien") ?? nameof(HinhThucRaVien.RaVien),
        GhiChu = r.GetString("GhiChu"),
        TenKhoa = r.GetString("TenKhoa")!,
        TenPhong = r.GetString("TenPhong")!,
        TenGiuong = r.GetString("TenGiuong")!,
        TrangThaiDot = r.GetString("TrangThaiDot")!,
        MaBacSiQuyetDinh = r.GetString("MaBacSiQuyetDinh"),
        TenBacSi = r.GetString("TenBacSi")!,
        NgayTaoPhieu = r.GetNullableDate("NgayTaoPhieu"),
        DaBiXoa = r.GetBool("DaBiXoa")
    };

    private static int Scalar(SqlConnection conn, SqlTransaction tx, string sql, params SqlParameter[] p)
    {
        using var cmd = new SqlCommand(sql, conn, tx);
        cmd.Parameters.AddRange(p);
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    private static string? ScalarString(SqlConnection conn, SqlTransaction tx, string sql, params SqlParameter[] p)
    {
        using var cmd = new SqlCommand(sql, conn, tx);
        cmd.Parameters.AddRange(p);
        var value = cmd.ExecuteScalar();
        return value == null || value == DBNull.Value ? null : Convert.ToString(value);
    }

    private static void Exec(SqlConnection conn, SqlTransaction tx, string sql, params SqlParameter[] p)
    {
        using var cmd = new SqlCommand(sql, conn, tx);
        cmd.Parameters.AddRange(p);
        cmd.ExecuteNonQuery();
    }
}
