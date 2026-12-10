using Microsoft.Data.SqlClient;
using QuanLyBenhNhan.Common;
using QuanLyBenhNhan.Models;

namespace QuanLyBenhNhan.Data;

public static class UserRepository
{
    private const string SelectSql = """
        SELECT nd.MaNguoiDung, ISNULL(tk.MaTaiKhoan, N'') AS MaTaiKhoan, nd.HoTen,
               ISNULL(tk.TenDangNhap, N'') AS TenDangNhap, nd.Email, nd.ChucDanh,
               nd.KhoaPhong, nd.DienThoai, nd.TrangThai,
               ISNULL(tk.DoiMatKhauLanDau, 0) AS DoiMatKhauLanDau,
               ISNULL(STUFF((SELECT N', ' + vt.TenVaiTro
                             FROM dbo.NguoiDungVaiTro x
                             JOIN dbo.VaiTro vt ON vt.MaVaiTro = x.MaVaiTro
                             WHERE x.MaNguoiDung = nd.MaNguoiDung
                             FOR XML PATH(N''), TYPE).value(N'.', N'NVARCHAR(MAX)'), 1, 2, N''), N'') AS VaiTroText,
               (SELECT TOP 1 x.MaVaiTro FROM dbo.NguoiDungVaiTro x
                WHERE x.MaNguoiDung = nd.MaNguoiDung ORDER BY x.MaVaiTro) AS MaVaiTro,
               ISNULL((SELECT TOP 1 x.MaVaiTro FROM dbo.NguoiDungVaiTro x
                WHERE x.MaNguoiDung = nd.MaNguoiDung ORDER BY x.MaVaiTro), N'') AS VaiTroChinh
        FROM dbo.NguoiDung nd
        LEFT JOIN dbo.TaiKhoan tk ON tk.MaNguoiDung = nd.MaNguoiDung
        """;

    public static List<NguoiDungRow> Search(string? keyword, string? maVaiTro, string? trangThai)
    {
        var kw = string.IsNullOrWhiteSpace(keyword) ? null : "%" + keyword.Trim() + "%";
        return Db.Query(SelectSql + """
            WHERE nd.MaNguoiDung <> N'ND00'
              AND (@kw IS NULL OR nd.MaNguoiDung LIKE @kw OR nd.HoTen LIKE @kw
                   OR tk.TenDangNhap LIKE @kw OR nd.Email LIKE @kw)
              AND (@v IS NULL OR EXISTS (SELECT 1 FROM dbo.NguoiDungVaiTro x
                        WHERE x.MaNguoiDung = nd.MaNguoiDung AND x.MaVaiTro = @v))
              AND (@tt IS NULL OR nd.TrangThai = @tt)
            ORDER BY nd.MaNguoiDung
            """, Map, Db.P("kw", kw),
            Db.P("v", string.IsNullOrWhiteSpace(maVaiTro) ? DBNull.Value : maVaiTro),
            Db.P("tt", string.IsNullOrWhiteSpace(trangThai) ? DBNull.Value : trangThai));
    }

    public static NguoiDungRow? GetRow(string id) =>
        Db.Query(SelectSql + " WHERE nd.MaNguoiDung = @id", Map, Db.P("id", id)).FirstOrDefault();

    public static List<LookupItem> Lookup() =>
        Db.Query("""
            SELECT MaNguoiDung, HoTen FROM dbo.NguoiDung
            WHERE TrangThai = N'HoatDong' ORDER BY HoTen
            """, r => new LookupItem { Id = r.GetString("MaNguoiDung")!, Name = r.GetString("HoTen")! });

    public static List<LookupItem> Roles() =>
        Db.Query("SELECT MaVaiTro, TenVaiTro FROM dbo.VaiTro ORDER BY MaVaiTro",
            r => new LookupItem { Id = r.GetString("MaVaiTro")!, Name = r.GetString("TenVaiTro")! });

    public static string Insert(string hoTen, string tenDangNhap, string matKhau, string? maVaiTro,
        string? email, string? chucDanh, string? khoaPhong, string? dienThoai, bool doiMatKhauLanDau, string trangThai)
    {
        if (string.IsNullOrWhiteSpace(hoTen))
            throw new BusinessException("Họ tên không được để trống.");
        if (string.IsNullOrWhiteSpace(tenDangNhap))
            throw new BusinessException("Tên đăng nhập không được để trống.");
        if (Db.Scalar<int>("SELECT COUNT(*) FROM dbo.TaiKhoan WHERE TenDangNhap = @u", Db.P("u", tenDangNhap)) > 0)
            throw new BusinessException("Tên đăng nhập đã tồn tại.");

        var password = string.IsNullOrWhiteSpace(matKhau) ? "Abc@123" : matKhau;
        var (salt, hash) = PasswordHasher.Create(password);
        var maNguoiDung = IdGenerator.NextSimple("ND", "NguoiDung", "MaNguoiDung", 2);
        var maTaiKhoan = IdGenerator.NextSimple("TK", "TaiKhoan", "MaTaiKhoan", 2);

        using var conn = Db.Open();
        using var tx = conn.BeginTransaction();
        try
        {
            Exec(conn, tx, """
                INSERT INTO dbo.NguoiDung
                    (MaNguoiDung, HoTen, MaNhanVien, KhoaPhong, ChucDanh, DienThoai, Email, TrangThai)
                VALUES (@id, @ten, @nv, @kp, @cd, @dt, @email, @tt)
                """, new SqlParameter("@id", maNguoiDung), new SqlParameter("@ten", hoTen),
                new SqlParameter("@nv", "NV" + maNguoiDung[2..]),
                new SqlParameter("@kp", (object?)khoaPhong ?? DBNull.Value),
                new SqlParameter("@cd", (object?)chucDanh ?? DBNull.Value),
                new SqlParameter("@dt", (object?)dienThoai ?? DBNull.Value),
                new SqlParameter("@email", (object?)email ?? DBNull.Value),
                new SqlParameter("@tt", trangThai));

            Exec(conn, tx, """
                INSERT INTO dbo.TaiKhoan
                    (MaTaiKhoan, MaNguoiDung, TenDangNhap, MatKhauHash, Salt, NgayTao, TrangThai, DoiMatKhauLanDau)
                VALUES (@id, @nd, @u, @hash, @salt, SYSDATETIME(), @tt, @doi)
                """, new SqlParameter("@id", maTaiKhoan), new SqlParameter("@nd", maNguoiDung),
                new SqlParameter("@u", tenDangNhap), new SqlParameter("@hash", hash),
                new SqlParameter("@salt", salt), new SqlParameter("@tt", trangThai),
                new SqlParameter("@doi", doiMatKhauLanDau));

            if (!string.IsNullOrWhiteSpace(maVaiTro))
            {
                Exec(conn, tx, "INSERT INTO dbo.NguoiDungVaiTro (MaNguoiDung, MaVaiTro) VALUES (@nd, @v)",
                    new SqlParameter("@nd", maNguoiDung), new SqlParameter("@v", maVaiTro));
            }

            tx.Commit();
            return maNguoiDung;
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    public static void Update(string maNguoiDung, string hoTen, string? maVaiTro, string? email,
        string? chucDanh, string? khoaPhong, string? dienThoai, bool doiMatKhauLanDau,
        string trangThai, string? matKhauMoi)
    {
        if (string.IsNullOrWhiteSpace(hoTen))
            throw new BusinessException("Họ tên không được để trống.");
        if (maNguoiDung == "ND00")
            throw new BusinessException("Không thể sửa tài khoản hệ thống.");

        using var conn = Db.Open();
        using var tx = conn.BeginTransaction();
        try
        {
            Exec(conn, tx, """
                UPDATE dbo.NguoiDung
                SET HoTen = @ten, KhoaPhong = @kp, ChucDanh = @cd, DienThoai = @dt,
                    Email = @email, TrangThai = @tt
                WHERE MaNguoiDung = @id
                """, new SqlParameter("@id", maNguoiDung), new SqlParameter("@ten", hoTen),
                new SqlParameter("@kp", (object?)khoaPhong ?? DBNull.Value),
                new SqlParameter("@cd", (object?)chucDanh ?? DBNull.Value),
                new SqlParameter("@dt", (object?)dienThoai ?? DBNull.Value),
                new SqlParameter("@email", (object?)email ?? DBNull.Value),
                new SqlParameter("@tt", trangThai));

            Exec(conn, tx, """
                UPDATE dbo.TaiKhoan SET TrangThai = @tt, DoiMatKhauLanDau = @doi
                WHERE MaNguoiDung = @id
                """, new SqlParameter("@id", maNguoiDung), new SqlParameter("@tt", trangThai),
                new SqlParameter("@doi", doiMatKhauLanDau));

            if (!string.IsNullOrWhiteSpace(matKhauMoi))
            {
                var (salt, hash) = PasswordHasher.Create(matKhauMoi);
                Exec(conn, tx, """
                    UPDATE dbo.TaiKhoan SET MatKhauHash = @hash, Salt = @salt WHERE MaNguoiDung = @id
                    """, new SqlParameter("@id", maNguoiDung), new SqlParameter("@hash", hash),
                    new SqlParameter("@salt", salt));
            }

            Exec(conn, tx, "DELETE FROM dbo.NguoiDungVaiTro WHERE MaNguoiDung = @id",
                new SqlParameter("@id", maNguoiDung));
            if (!string.IsNullOrWhiteSpace(maVaiTro))
            {
                Exec(conn, tx, "INSERT INTO dbo.NguoiDungVaiTro (MaNguoiDung, MaVaiTro) VALUES (@id, @v)",
                    new SqlParameter("@id", maNguoiDung), new SqlParameter("@v", maVaiTro));
            }

            tx.Commit();
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    public static void Lock(string maNguoiDung)
    {
        if (maNguoiDung == "ND00" || maNguoiDung == Session.UserId)
            throw new BusinessException("Không thể khóa tài khoản đang đăng nhập hoặc tài khoản hệ thống.");
        Db.Execute("""
            UPDATE dbo.NguoiDung SET TrangThai = N'BiKhoa' WHERE MaNguoiDung = @id;
            UPDATE dbo.TaiKhoan SET TrangThai = N'BiKhoa' WHERE MaNguoiDung = @id;
            """, Db.P("id", maNguoiDung));
    }

    public static void Unlock(string maNguoiDung) =>
        Db.Execute("""
            UPDATE dbo.NguoiDung SET TrangThai = N'HoatDong' WHERE MaNguoiDung = @id;
            UPDATE dbo.TaiKhoan SET TrangThai = N'HoatDong' WHERE MaNguoiDung = @id;
            """, Db.P("id", maNguoiDung));

    public static void ResetPassword(string maNguoiDung, string? matKhauMoi = null)
    {
        var password = string.IsNullOrWhiteSpace(matKhauMoi) ? "Abc@123" : matKhauMoi;
        var (salt, hash) = PasswordHasher.Create(password);
        Db.Execute("""
            UPDATE dbo.TaiKhoan SET MatKhauHash = @hash, Salt = @salt, DoiMatKhauLanDau = 1
            WHERE MaNguoiDung = @id
            """, Db.P("hash", hash), Db.P("salt", salt), Db.P("id", maNguoiDung));
    }

    private static NguoiDungRow Map(SqlDataReader r) => new()
    {
        MaNguoiDung = r.GetString("MaNguoiDung")!,
        MaTaiKhoan = r.GetString("MaTaiKhoan")!,
        HoTen = r.GetString("HoTen")!,
        TenDangNhap = r.GetString("TenDangNhap")!,
        Email = r.GetString("Email"),
        ChucDanh = r.GetString("ChucDanh"),
        KhoaPhong = r.GetString("KhoaPhong"),
        DienThoai = r.GetString("DienThoai"),
        TrangThai = r.GetString("TrangThai")!,
        DoiMatKhauLanDau = r.GetBool("DoiMatKhauLanDau"),
        VaiTroText = r.GetString("VaiTroText")!,
        MaVaiTro = r.GetString("MaVaiTro")
    };

    private static void Exec(SqlConnection conn, SqlTransaction tx, string sql, params SqlParameter[] p)
    {
        using var cmd = new SqlCommand(sql, conn, tx);
        cmd.Parameters.AddRange(p);
        cmd.ExecuteNonQuery();
    }
}

public static class PermissionRepository
{
    public static List<Quyen> AllPermissions() =>
        Db.Query("""
            SELECT MaQuyen, TenQuyen, MaChucNang, HanhDong
            FROM dbo.Quyen ORDER BY MaChucNang, HanhDong
            """, r => new Quyen
        {
            MaQuyen = r.GetString("MaQuyen")!,
            TenQuyen = r.GetString("TenQuyen")!,
            MaChucNang = r.GetString("MaChucNang")!,
            HanhDong = r.GetString("HanhDong")!
        });

    public static HashSet<string> GetRolePermissionIds(string maVaiTro) =>
        new(Db.Query("""
            SELECT MaQuyen FROM dbo.VaiTroQuyen WHERE MaVaiTro = @v
            """, r => r.GetString("MaQuyen")!, Db.P("v", maVaiTro)),
            StringComparer.OrdinalIgnoreCase);

    public static void SaveRolePermissions(string maVaiTro, IEnumerable<string> maQuyenIds)
    {
        using var conn = Db.Open();
        using var tx = conn.BeginTransaction();
        try
        {
            Exec(conn, tx, "DELETE FROM dbo.VaiTroQuyen WHERE MaVaiTro = @v", new SqlParameter("@v", maVaiTro));
            foreach (var maQuyen in maQuyenIds.Distinct(StringComparer.OrdinalIgnoreCase))
            {
                Exec(conn, tx, """
                    INSERT INTO dbo.VaiTroQuyen (MaVaiTro, MaQuyen)
                    SELECT @v, MaQuyen FROM dbo.Quyen WHERE MaQuyen = @q
                    """, new SqlParameter("@v", maVaiTro), new SqlParameter("@q", maQuyen));
            }
            tx.Commit();
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    public static HashSet<string> GetRoleModules(string maVaiTro) =>
        new(Db.Query("""
            SELECT DISTINCT q.MaChucNang
            FROM dbo.VaiTroQuyen vtq JOIN dbo.Quyen q ON q.MaQuyen = vtq.MaQuyen
            WHERE vtq.MaVaiTro = @v
            """, r => r.GetString("MaChucNang")!, Db.P("v", maVaiTro)),
            StringComparer.OrdinalIgnoreCase);

    public static void SaveRoleModules(string maVaiTro, IEnumerable<string> modules)
    {
        using var conn = Db.Open();
        using var tx = conn.BeginTransaction();
        try
        {
            Exec(conn, tx, "DELETE FROM dbo.VaiTroQuyen WHERE MaVaiTro = @v", new SqlParameter("@v", maVaiTro));
            foreach (var module in modules.Distinct(StringComparer.OrdinalIgnoreCase))
            {
                Exec(conn, tx, """
                    INSERT INTO dbo.VaiTroQuyen (MaVaiTro, MaQuyen)
                    SELECT @v, MaQuyen FROM dbo.Quyen WHERE MaChucNang = @m
                    """, new SqlParameter("@v", maVaiTro), new SqlParameter("@m", module));
            }
            tx.Commit();
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    private static void Exec(SqlConnection conn, SqlTransaction tx, string sql, params SqlParameter[] p)
    {
        using var cmd = new SqlCommand(sql, conn, tx);
        cmd.Parameters.AddRange(p);
        cmd.ExecuteNonQuery();
    }
}
