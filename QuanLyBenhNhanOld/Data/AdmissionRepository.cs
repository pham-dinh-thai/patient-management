using Microsoft.Data.SqlClient;
using QuanLyBenhNhan.Common;
using QuanLyBenhNhan.Models;

namespace QuanLyBenhNhan.Data;

public static class AdmissionRepository
{
    private const string SelectSql = """
        SELECT pn.MaPhieuNhap, pn.MaBenhNhan, bn.HoTen AS HoTenBenhNhan,
               pn.MaDoiTuongThanhToan, l.TenLoai, pn.NgayNhap, pn.LyDoVaoVien,
               pn.ChanDoanSoBo, pn.TinhTrangLucVao, pn.SoBenhAn, pn.TrangThai,
               pn.NgayLapPhieu, pn.NguoiLap, pn.DaBiXoa,
               ddt.MaDotDieuTri, ddt.MaBangKe,
               (SELECT TOP 1 pt.MaPhieuThu FROM dbo.PhieuThuTamUng pt
                WHERE pt.MaDotDieuTri = ddt.MaDotDieuTri AND pt.TrangThai = N'HieuLuc'
                ORDER BY pt.NgayThu) AS MaPhieuThuTamUng,
               ISNULL(nd.HoTen, N'') AS TenNguoiLap,
               ISNULL(k.TenKhoa, N'') AS TenKhoa,
               ISNULL(p.TenPhong, N'') AS TenPhong,
               ISNULL(g.TenGiuong, N'') AS TenGiuong,
               ISNULL(g.MaGiuong, N'') AS MaGiuong,
               ISNULL(k.MaKhoa, N'') AS MaKhoa,
               ISNULL(p.MaPhong, N'') AS MaPhong
        FROM dbo.PhieuNhapVien pn
        JOIN dbo.BenhNhan bn ON bn.MaBenhNhan = pn.MaBenhNhan
        JOIN dbo.LoaiDoiTuongThanhToan l ON l.MaLoai = pn.MaDoiTuongThanhToan
        LEFT JOIN dbo.NguoiDung nd ON nd.MaNguoiDung = pn.NguoiLap
        LEFT JOIN dbo.DotDieuTri ddt ON ddt.MaPhieuNhap = pn.MaPhieuNhap
        LEFT JOIN dbo.PhanGiuong pg ON pg.MaDotDieuTri = ddt.MaDotDieuTri AND pg.NgayKetThuc IS NULL
        LEFT JOIN dbo.Giuong g ON g.MaGiuong = pg.MaGiuong
        LEFT JOIN dbo.Phong p ON p.MaPhong = g.MaPhong
        LEFT JOIN dbo.Khoa k ON k.MaKhoa = p.MaKhoa
        """;

    public static List<PhieuNhapRow> Search(string? keyword, DateTime? from, DateTime? to, bool? daBiXoa)
    {
        var kw = string.IsNullOrWhiteSpace(keyword) ? null : "%" + keyword.Trim() + "%";
        return Db.Query(SelectSql + """
            WHERE (@kw IS NULL OR pn.MaPhieuNhap LIKE @kw OR pn.MaBenhNhan LIKE @kw
                   OR bn.HoTen LIKE @kw OR pn.SoBenhAn LIKE @kw)
              AND (@f IS NULL OR pn.NgayNhap >= @f)
              AND (@t IS NULL OR pn.NgayNhap < DATEADD(DAY, 1, @t))
              AND (@dx IS NULL OR pn.DaBiXoa = @dx)
            ORDER BY pn.NgayNhap DESC
            """, Map, Db.P("kw", kw),
            Db.P("f", from?.Date ?? (object)DBNull.Value),
            Db.P("t", to?.Date ?? (object)DBNull.Value),
            Db.P("dx", daBiXoa.HasValue ? (daBiXoa.Value ? 1 : 0) : DBNull.Value));
    }

    public static PhieuNhapRow? GetRow(string id) =>
        Db.Query(SelectSql + " WHERE pn.MaPhieuNhap = @id", Map, Db.P("id", id)).FirstOrDefault();

    public static PhieuNhapVien? Get(string id) =>
        Db.Query("""
            SELECT MaPhieuNhap, MaBenhNhan, MaDoiTuongThanhToan, NgayNhap, LyDoVaoVien,
                   ChanDoanSoBo, TinhTrangLucVao, SoBenhAn, TrangThai, NgayLapPhieu, NguoiLap, DaBiXoa
            FROM dbo.PhieuNhapVien WHERE MaPhieuNhap = @id
            """, r => new PhieuNhapVien
        {
            MaPhieuNhap = r.GetString("MaPhieuNhap")!,
            MaBenhNhan = r.GetString("MaBenhNhan")!,
            MaDoiTuongThanhToan = r.GetString("MaDoiTuongThanhToan")!,
            NgayNhap = r.GetDate("NgayNhap"),
            LyDoVaoVien = r.GetString("LyDoVaoVien"),
            ChanDoanSoBo = r.GetString("ChanDoanSoBo"),
            TinhTrangLucVao = r.GetString("TinhTrangLucVao"),
            SoBenhAn = r.GetString("SoBenhAn"),
            TrangThai = r.GetString("TrangThai")!,
            NgayLapPhieu = r.GetNullableDate("NgayLapPhieu"),
            NguoiLap = r.GetString("NguoiLap"),
            DaBiXoa = r.GetBool("DaBiXoa")
        }, Db.P("id", id)).FirstOrDefault();

    public static List<DotLookup> Dots(bool onlyActive)
    {
        var sql = """
            SELECT d.MaDotDieuTri, d.MaBenhNhan, bn.HoTen AS HoTenBenhNhan, d.NgayVao, d.TrangThai
            FROM dbo.DotDieuTri d JOIN dbo.BenhNhan bn ON bn.MaBenhNhan = d.MaBenhNhan
            """ + (onlyActive ? " WHERE d.TrangThai = N'DangDieuTri'" : "") + " ORDER BY d.NgayVao DESC";
        return Db.Query(sql, r => new DotLookup
        {
            MaDotDieuTri = r.GetString("MaDotDieuTri")!,
            MaBenhNhan = r.GetString("MaBenhNhan")!,
            HoTenBenhNhan = r.GetString("HoTenBenhNhan")!,
            NgayVao = r.GetDate("NgayVao"),
            TrangThai = r.GetString("TrangThai")!
        });
    }

    public static string Create(PhieuNhapVien pn, string maGiuong)
    {
        if (string.IsNullOrWhiteSpace(pn.MaBenhNhan))
            throw new BusinessException("Chưa chọn bệnh nhân.");
        if (string.IsNullOrWhiteSpace(pn.MaDoiTuongThanhToan))
            throw new BusinessException("Chưa chọn đối tượng thanh toán.");
        if (string.IsNullOrWhiteSpace(maGiuong))
            throw new BusinessException("Chưa chọn giường.");
        if (pn.NgayNhap > DateTime.Now.AddMinutes(5))
            throw new BusinessException("Ngày nhập viện không hợp lệ.");

        var maPhieuNhap = IdGenerator.NextTransaction("PN", "PhieuNhapVien", "MaPhieuNhap", 4);
        var maDot = IdGenerator.NextTransaction("DDT", "DotDieuTri", "MaDotDieuTri", 4);

        using var conn = Db.Open();
        using var tx = conn.BeginTransaction();
        try
        {
            var benhNhan = Scalar(conn, tx, "SELECT COUNT(*) FROM dbo.BenhNhan WHERE MaBenhNhan = @b",
                new SqlParameter("@b", pn.MaBenhNhan));
            if (benhNhan == 0)
                throw new BusinessException("Bệnh nhân không tồn tại.");

            var openDot = Scalar(conn, tx,
                "SELECT COUNT(*) FROM dbo.DotDieuTri WHERE MaBenhNhan = @b AND TrangThai = N'DangDieuTri'",
                new SqlParameter("@b", pn.MaBenhNhan));
            if (openDot > 0)
                throw new BusinessException("Bệnh nhân đang có đợt điều trị mở. Hãy xuất viện đợt cũ trước.");

            var bedStatus = ScalarString(conn, tx,
                "SELECT TrangThai FROM dbo.Giuong WHERE MaGiuong = @g", new SqlParameter("@g", maGiuong));
            if (bedStatus is null)
                throw new BusinessException("Giường không tồn tại.");
            if (bedStatus != TT.Trong)
                throw new BusinessException("Giường đã được sử dụng hoặc đang bảo trì.");

            pn.MaPhieuNhap = maPhieuNhap;
            pn.TrangThai = TT.DaTiepNhan;
            pn.NgayLapPhieu = DateTime.Now;
            pn.NguoiLap = Session.UserId;
            pn.DaBiXoa = false;

            Exec(conn, tx, """
                INSERT INTO dbo.PhieuNhapVien
                    (MaPhieuNhap, MaBenhNhan, MaDoiTuongThanhToan, NgayNhap, LyDoVaoVien,
                     ChanDoanSoBo, TinhTrangLucVao, SoBenhAn, TrangThai, NgayLapPhieu, NguoiLap, DaBiXoa)
                VALUES (@id, @bn, @loai, @ngay, @lydo, @cd, @tt, @sba, @trangthai, @ngaylap, @nguoi, 0)
                """,
                new SqlParameter("@id", pn.MaPhieuNhap), new SqlParameter("@bn", pn.MaBenhNhan),
                new SqlParameter("@loai", pn.MaDoiTuongThanhToan), new SqlParameter("@ngay", pn.NgayNhap),
                new SqlParameter("@lydo", (object?)pn.LyDoVaoVien ?? DBNull.Value),
                new SqlParameter("@cd", (object?)pn.ChanDoanSoBo ?? DBNull.Value),
                new SqlParameter("@tt", (object?)pn.TinhTrangLucVao ?? DBNull.Value),
                new SqlParameter("@sba", (object?)pn.SoBenhAn ?? DBNull.Value),
                new SqlParameter("@trangthai", pn.TrangThai),
                new SqlParameter("@ngaylap", pn.NgayLapPhieu),
                new SqlParameter("@nguoi", (object?)pn.NguoiLap ?? DBNull.Value));

            Exec(conn, tx, """
                INSERT INTO dbo.DotDieuTri (MaDotDieuTri, MaBenhNhan, MaPhieuNhap, NgayVao, TrangThai)
                VALUES (@id, @bn, @pn, @ngay, N'DangDieuTri')
                """,
                new SqlParameter("@id", maDot), new SqlParameter("@bn", pn.MaBenhNhan),
                new SqlParameter("@pn", pn.MaPhieuNhap), new SqlParameter("@ngay", pn.NgayNhap));

            Exec(conn, tx, """
                INSERT INTO dbo.PhanGiuong (MaPhanGiuong, MaDotDieuTri, MaGiuong, NgayBatDau)
                VALUES (@id, @dot, @g, @ngay)
                """,
                new SqlParameter("@id", IdGenerator.NextTransaction("PG", "PhanGiuong", "MaPhanGiuong", 4)),
                new SqlParameter("@dot", maDot), new SqlParameter("@g", maGiuong),
                new SqlParameter("@ngay", DateTime.Now));

            Exec(conn, tx, "UPDATE dbo.Giuong SET TrangThai = N'DangSuDung' WHERE MaGiuong = @g",
                new SqlParameter("@g", maGiuong));

            tx.Commit();
            return maPhieuNhap;
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    public static void Update(PhieuNhapVien pn, string? maGiuong)
    {
        using var conn = Db.Open();
        using var tx = conn.BeginTransaction();
        try
        {
            var oldPatient = ScalarString(conn, tx,
                "SELECT MaBenhNhan FROM dbo.PhieuNhapVien WHERE MaPhieuNhap = @id",
                new SqlParameter("@id", pn.MaPhieuNhap));
            if (oldPatient is null)
                throw new BusinessException("Phiếu nhập viện không tồn tại.");
            if (oldPatient != pn.MaBenhNhan)
                throw new BusinessException("Không thể đổi bệnh nhân của phiếu đã lập. Hãy hủy và lập phiếu mới.");

            if (pn.NgayNhap > DateTime.Now.AddMinutes(5))
                throw new BusinessException("Ngày nhập viện không hợp lệ.");

            Exec(conn, tx, """
                UPDATE dbo.PhieuNhapVien
                SET MaDoiTuongThanhToan = @loai, NgayNhap = @ngay, LyDoVaoVien = @lydo,
                    ChanDoanSoBo = @cd, TinhTrangLucVao = @tt, SoBenhAn = @sba
                WHERE MaPhieuNhap = @id
                """,
                new SqlParameter("@id", pn.MaPhieuNhap), new SqlParameter("@loai", pn.MaDoiTuongThanhToan),
                new SqlParameter("@ngay", pn.NgayNhap),
                new SqlParameter("@lydo", (object?)pn.LyDoVaoVien ?? DBNull.Value),
                new SqlParameter("@cd", (object?)pn.ChanDoanSoBo ?? DBNull.Value),
                new SqlParameter("@tt", (object?)pn.TinhTrangLucVao ?? DBNull.Value),
                new SqlParameter("@sba", (object?)pn.SoBenhAn ?? DBNull.Value));

            if (!string.IsNullOrWhiteSpace(maGiuong))
            {
                var dotId = ScalarString(conn, tx,
                    "SELECT MaDotDieuTri FROM dbo.DotDieuTri WHERE MaPhieuNhap = @id",
                    new SqlParameter("@id", pn.MaPhieuNhap));
                if (dotId is not null)
                {
                    var currentBed = ScalarString(conn, tx, """
                        SELECT TOP 1 MaGiuong FROM dbo.PhanGiuong
                        WHERE MaDotDieuTri = @d AND NgayKetThuc IS NULL
                        ORDER BY NgayBatDau DESC
                        """, new SqlParameter("@d", dotId));
                    if (currentBed != maGiuong)
                    {
                        var status = ScalarString(conn, tx,
                            "SELECT TrangThai FROM dbo.Giuong WHERE MaGiuong = @g",
                            new SqlParameter("@g", maGiuong));
                        if (status != TT.Trong)
                            throw new BusinessException("Giường mới không còn trống.");

                        if (currentBed is not null)
                        {
                            Exec(conn, tx, """
                                UPDATE dbo.PhanGiuong SET NgayKetThuc = @now
                                WHERE MaDotDieuTri = @d AND MaGiuong = @g AND NgayKetThuc IS NULL
                                """, new SqlParameter("@now", DateTime.Now),
                                new SqlParameter("@d", dotId), new SqlParameter("@g", currentBed));
                            Exec(conn, tx, "UPDATE dbo.Giuong SET TrangThai = N'Trong' WHERE MaGiuong = @g",
                                new SqlParameter("@g", currentBed));
                        }

                        Exec(conn, tx, """
                            INSERT INTO dbo.PhanGiuong (MaPhanGiuong, MaDotDieuTri, MaGiuong, NgayBatDau)
                            VALUES (@id, @d, @g, @now)
                            """,
                            new SqlParameter("@id", IdGenerator.NextTransaction("PG", "PhanGiuong", "MaPhanGiuong", 4)),
                            new SqlParameter("@d", dotId), new SqlParameter("@g", maGiuong),
                            new SqlParameter("@now", DateTime.Now));
                        Exec(conn, tx, "UPDATE dbo.Giuong SET TrangThai = N'DangSuDung' WHERE MaGiuong = @g",
                            new SqlParameter("@g", maGiuong));
                    }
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

    public static void Cancel(string maPhieuNhap, string reason)
    {
        using var conn = Db.Open();
        using var tx = conn.BeginTransaction();
        try
        {
            var dot = ScalarString(conn, tx, """
                SELECT TOP 1 d.MaDotDieuTri FROM dbo.DotDieuTri d
                JOIN dbo.PhieuNhapVien pn ON pn.MaPhieuNhap = d.MaPhieuNhap
                WHERE pn.MaPhieuNhap = @id
                """, new SqlParameter("@id", maPhieuNhap));

            if (dot is not null)
            {
                var invoice = Scalar(conn, tx,
                    "SELECT COUNT(*) FROM dbo.HoaDonVienPhi WHERE MaDotDieuTri = @d AND TrangThai <> N'DaHuy'",
                    new SqlParameter("@d", dot));
                if (invoice > 0)
                    throw new BusinessException("Đợt điều trị đã có hóa đơn, không thể xóa phiếu nhập viện.");
                var bangKe = Scalar(conn, tx,
                    "SELECT COUNT(*) FROM dbo.DotDieuTri WHERE MaDotDieuTri = @d AND MaBangKe IS NOT NULL",
                    new SqlParameter("@d", dot));
                if (bangKe > 0)
                    throw new BusinessException("Đợt điều trị đã có bảng kê, hãy hủy bảng kê trước.");

                var beds = ReadStrings(conn, tx, """
                    SELECT MaGiuong FROM dbo.PhanGiuong WHERE MaDotDieuTri = @d AND NgayKetThuc IS NULL
                    """, new SqlParameter("@d", dot));
                foreach (var bed in beds)
                {
                    Exec(conn, tx, """
                        UPDATE dbo.PhanGiuong SET NgayKetThuc = @now
                        WHERE MaDotDieuTri = @d AND MaGiuong = @g AND NgayKetThuc IS NULL
                        """, new SqlParameter("@now", DateTime.Now),
                        new SqlParameter("@d", dot), new SqlParameter("@g", bed));
                    Exec(conn, tx, "UPDATE dbo.Giuong SET TrangThai = N'Trong' WHERE MaGiuong = @g",
                        new SqlParameter("@g", bed));
                }

                Exec(conn, tx, """
                    UPDATE dbo.DotDieuTri SET TrangThai = N'DaDong', NgayRa = @now WHERE MaDotDieuTri = @d
                    """, new SqlParameter("@now", DateTime.Now), new SqlParameter("@d", dot));
            }

            Exec(conn, tx, """
                UPDATE dbo.PhieuNhapVien SET DaBiXoa = 1, TrangThai = N'DaHuy' WHERE MaPhieuNhap = @id
                """, new SqlParameter("@id", maPhieuNhap));

            tx.Commit();
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    private static PhieuNhapRow Map(SqlDataReader r) => new()
    {
        MaPhieuNhap = r.GetString("MaPhieuNhap")!,
        MaDotDieuTri = r.GetString("MaDotDieuTri") ?? "",
        MaBenhNhan = r.GetString("MaBenhNhan")!,
        HoTenBenhNhan = r.GetString("HoTenBenhNhan")!,
        MaDoiTuongThanhToan = r.GetString("MaDoiTuongThanhToan")!,
        TenLoai = r.GetString("TenLoai")!,
        NgayNhap = r.GetDate("NgayNhap"),
        LyDoVaoVien = r.GetString("LyDoVaoVien"),
        ChanDoanSoBo = r.GetString("ChanDoanSoBo"),
        TinhTrangLucVao = r.GetString("TinhTrangLucVao"),
        SoBenhAn = r.GetString("SoBenhAn"),
        TrangThai = r.GetString("TrangThai")!,
        TenKhoa = r.GetString("TenKhoa")!,
        TenPhong = r.GetString("TenPhong")!,
        TenGiuong = r.GetString("TenGiuong")!,
        MaGiuong = r.GetString("MaGiuong")!,
        MaKhoa = r.GetString("MaKhoa")!,
        MaPhong = r.GetString("MaPhong")!,
        MaPhieuThuTamUng = r.GetString("MaPhieuThuTamUng"),
        MaBangKe = r.GetString("MaBangKe"),
        NgayLapPhieu = r.GetNullableDate("NgayLapPhieu"),
        NguoiLap = r.GetString("NguoiLap"),
        TenNguoiLap = r.GetString("TenNguoiLap")!,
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

    private static List<string> ReadStrings(SqlConnection conn, SqlTransaction tx, string sql, params SqlParameter[] p)
    {
        using var cmd = new SqlCommand(sql, conn, tx);
        cmd.Parameters.AddRange(p);
        using var reader = cmd.ExecuteReader();
        var list = new List<string>();
        while (reader.Read())
        {
            if (!reader.IsDBNull(0))
                list.Add(reader.GetString(0));
        }
        return list;
    }

    private static void Exec(SqlConnection conn, SqlTransaction tx, string sql, params SqlParameter[] p)
    {
        using var cmd = new SqlCommand(sql, conn, tx);
        cmd.Parameters.AddRange(p);
        cmd.ExecuteNonQuery();
    }
}
