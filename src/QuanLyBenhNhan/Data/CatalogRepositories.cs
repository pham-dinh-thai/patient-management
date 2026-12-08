using QuanLyBenhNhan.Common;
using QuanLyBenhNhan.Models;

namespace QuanLyBenhNhan.Data;

public static class KhoaRepository
{
    public static List<Khoa> Search(string? keyword, string? trangThai)
    {
        var kw = string.IsNullOrWhiteSpace(keyword) ? null : "%" + keyword.Trim() + "%";
        return Db.Query("""
            SELECT MaKhoa, TenKhoa, TruongKhoa, SoDienThoai, MoTa, TrangThai
            FROM dbo.Khoa
            WHERE (@kw IS NULL OR MaKhoa LIKE @kw OR TenKhoa LIKE @kw)
              AND (@tt IS NULL OR TrangThai = @tt)
            ORDER BY MaKhoa
            """, r => new Khoa
        {
            MaKhoa = r.GetString("MaKhoa")!,
            TenKhoa = r.GetString("TenKhoa")!,
            TruongKhoa = r.GetString("TruongKhoa"),
            SoDienThoai = r.GetString("SoDienThoai"),
            MoTa = r.GetString("MoTa"),
            TrangThai = r.GetString("TrangThai")!
        }, Db.P("kw", kw), Db.P("tt", NullIfEmpty(trangThai)));
    }

    public static Khoa? Get(string id) =>
        Db.Query("""
            SELECT MaKhoa, TenKhoa, TruongKhoa, SoDienThoai, MoTa, TrangThai
            FROM dbo.Khoa WHERE MaKhoa = @id
            """, r => new Khoa
        {
            MaKhoa = r.GetString("MaKhoa")!,
            TenKhoa = r.GetString("TenKhoa")!,
            TruongKhoa = r.GetString("TruongKhoa"),
            SoDienThoai = r.GetString("SoDienThoai"),
            MoTa = r.GetString("MoTa"),
            TrangThai = r.GetString("TrangThai")!
        }, Db.P("id", id)).FirstOrDefault();

    public static List<LookupItem> Lookup() =>
        Db.Query("SELECT MaKhoa, TenKhoa FROM dbo.Khoa WHERE TrangThai = N'HoatDong' ORDER BY TenKhoa",
            r => new LookupItem { Id = r.GetString("MaKhoa")!, Name = r.GetString("TenKhoa")! });

    public static string Insert(Khoa k)
    {
        k.MaKhoa = IdGenerator.NextSimple("K", "Khoa", "MaKhoa", 2);
        Db.Execute("""
            INSERT INTO dbo.Khoa (MaKhoa, TenKhoa, TruongKhoa, SoDienThoai, MoTa, TrangThai)
            VALUES (@id, @ten, @tk, @sdt, @mt, @tt)
            """, Db.P("id", k.MaKhoa), Db.P("ten", k.TenKhoa), Db.P("tk", k.TruongKhoa),
            Db.P("sdt", k.SoDienThoai), Db.P("mt", k.MoTa), Db.P("tt", k.TrangThai));
        return k.MaKhoa;
    }

    public static void Update(Khoa k) =>
        Db.Execute("""
            UPDATE dbo.Khoa SET TenKhoa = @ten, TruongKhoa = @tk, SoDienThoai = @sdt,
                   MoTa = @mt, TrangThai = @tt
            WHERE MaKhoa = @id
            """, Db.P("id", k.MaKhoa), Db.P("ten", k.TenKhoa), Db.P("tk", k.TruongKhoa),
            Db.P("sdt", k.SoDienThoai), Db.P("mt", k.MoTa), Db.P("tt", k.TrangThai));

    public static void Delete(string id)
    {
        if (Db.Scalar<int>("SELECT COUNT(*) FROM dbo.Phong WHERE MaKhoa = @id", Db.P("id", id)) > 0)
            throw new BusinessException("Khoa đang có phòng, không thể xóa.");
        Db.Execute("DELETE FROM dbo.Khoa WHERE MaKhoa = @id", Db.P("id", id));
    }

    private static object NullIfEmpty(string? value) =>
        string.IsNullOrWhiteSpace(value) ? DBNull.Value : value;
}

public static class PhongRepository
{
    public static List<PhongRow> Search(string? keyword, string? maKhoa, string? trangThai)
    {
        var kw = string.IsNullOrWhiteSpace(keyword) ? null : "%" + keyword.Trim() + "%";
        return Db.Query("""
            SELECT p.MaPhong, p.MaKhoa, k.TenKhoa, p.TenPhong, p.LoaiPhong, p.SoGiuong, p.TrangThai
            FROM dbo.Phong p JOIN dbo.Khoa k ON k.MaKhoa = p.MaKhoa
            WHERE (@kw IS NULL OR p.MaPhong LIKE @kw OR p.TenPhong LIKE @kw)
              AND (@k IS NULL OR p.MaKhoa = @k)
              AND (@tt IS NULL OR p.TrangThai = @tt)
            ORDER BY p.MaPhong
            """, r => new PhongRow
        {
            MaPhong = r.GetString("MaPhong")!,
            MaKhoa = r.GetString("MaKhoa")!,
            TenKhoa = r.GetString("TenKhoa")!,
            TenPhong = r.GetString("TenPhong")!,
            LoaiPhong = r.GetString("LoaiPhong") ?? nameof(Models.LoaiPhong.Thuong),
            SoGiuong = r.GetNullableInt("SoGiuong") ?? 0,
            TrangThai = r.GetString("TrangThai")!
        }, Db.P("kw", kw), Db.P("k", NullIfEmpty(maKhoa)), Db.P("tt", NullIfEmpty(trangThai)));
    }

    public static Phong? Get(string id) =>
        Db.Query("""
            SELECT MaPhong, MaKhoa, TenPhong, LoaiPhong, SoGiuong, TrangThai
            FROM dbo.Phong WHERE MaPhong = @id
            """, r => new Phong
        {
            MaPhong = r.GetString("MaPhong")!,
            MaKhoa = r.GetString("MaKhoa")!,
            TenPhong = r.GetString("TenPhong")!,
            LoaiPhong = r.GetString("LoaiPhong") ?? nameof(Models.LoaiPhong.Thuong),
            SoGiuong = r.GetNullableInt("SoGiuong") ?? 0,
            TrangThai = r.GetString("TrangThai")!
        }, Db.P("id", id)).FirstOrDefault();

    public static List<LookupItem> Lookup(string? maKhoa = null) =>
        Db.Query("""
            SELECT MaPhong, TenPhong FROM dbo.Phong
            WHERE TrangThai = N'HoatDong' AND (@k IS NULL OR MaKhoa = @k)
            ORDER BY TenPhong
            """, r => new LookupItem { Id = r.GetString("MaPhong")!, Name = r.GetString("TenPhong")! },
            Db.P("k", NullIfEmpty(maKhoa)));

    public static string Insert(Phong p)
    {
        p.MaPhong = IdGenerator.NextSimple("P", "Phong", "MaPhong", 2);
        Db.Execute("""
            INSERT INTO dbo.Phong (MaPhong, MaKhoa, TenPhong, LoaiPhong, SoGiuong, TrangThai)
            VALUES (@id, @k, @ten, @loai, @so, @tt)
            """, Db.P("id", p.MaPhong), Db.P("k", p.MaKhoa), Db.P("ten", p.TenPhong),
            Db.P("loai", p.LoaiPhong), Db.P("so", p.SoGiuong), Db.P("tt", p.TrangThai));
        return p.MaPhong;
    }

    public static void Update(Phong p) =>
        Db.Execute("""
            UPDATE dbo.Phong SET MaKhoa = @k, TenPhong = @ten, LoaiPhong = @loai,
                   SoGiuong = @so, TrangThai = @tt
            WHERE MaPhong = @id
            """, Db.P("id", p.MaPhong), Db.P("k", p.MaKhoa), Db.P("ten", p.TenPhong),
            Db.P("loai", p.LoaiPhong), Db.P("so", p.SoGiuong), Db.P("tt", p.TrangThai));

    public static void Delete(string id)
    {
        if (Db.Scalar<int>("SELECT COUNT(*) FROM dbo.Giuong WHERE MaPhong = @id", Db.P("id", id)) > 0)
            throw new BusinessException("Phòng đang có giường, không thể xóa.");
        Db.Execute("DELETE FROM dbo.Phong WHERE MaPhong = @id", Db.P("id", id));
    }

    private static object NullIfEmpty(string? value) =>
        string.IsNullOrWhiteSpace(value) ? DBNull.Value : value;
}

public static class GiuongRepository
{
    private const string SqlSearch = """
        SELECT g.MaGiuong, g.MaPhong, p.TenPhong, k.TenKhoa, g.TenGiuong, g.LoaiGiuong,
               g.GiaGiuong, g.TrangThai,
               (SELECT TOP 1 bn.MaBenhNhan
                FROM dbo.PhanGiuong pg
                JOIN dbo.DotDieuTri d ON d.MaDotDieuTri = pg.MaDotDieuTri
                JOIN dbo.BenhNhan bn ON bn.MaBenhNhan = d.MaBenhNhan
                WHERE pg.MaGiuong = g.MaGiuong AND pg.NgayKetThuc IS NULL AND d.TrangThai = N'DangDieuTri'
                ORDER BY pg.NgayBatDau DESC) AS MaBenhNhan,
               (SELECT TOP 1 bn.HoTen
                FROM dbo.PhanGiuong pg
                JOIN dbo.DotDieuTri d ON d.MaDotDieuTri = pg.MaDotDieuTri
                JOIN dbo.BenhNhan bn ON bn.MaBenhNhan = d.MaBenhNhan
                WHERE pg.MaGiuong = g.MaGiuong AND pg.NgayKetThuc IS NULL AND d.TrangThai = N'DangDieuTri'
                ORDER BY pg.NgayBatDau DESC) AS HoTenBenhNhan
        FROM dbo.Giuong g
        JOIN dbo.Phong p ON p.MaPhong = g.MaPhong
        JOIN dbo.Khoa k ON k.MaKhoa = p.MaKhoa
        """;

    public static List<GiuongRow> Search(string? keyword, string? maPhong, bool? conTrong)
    {
        var kw = string.IsNullOrWhiteSpace(keyword) ? null : "%" + keyword.Trim() + "%";
        return Db.Query(SqlSearch + """
            WHERE (@kw IS NULL OR g.MaGiuong LIKE @kw OR g.TenGiuong LIKE @kw)
              AND (@p IS NULL OR g.MaPhong = @p)
              AND (@ct IS NULL OR (@ct = 1 AND g.TrangThai = N'Trong') OR (@ct = 0 AND g.TrangThai <> N'Trong'))
            ORDER BY g.MaGiuong
            """, Map, Db.P("kw", kw), Db.P("p", NullIfEmpty(maPhong)),
            Db.P("ct", conTrong.HasValue ? (conTrong.Value ? 1 : 0) : DBNull.Value));
    }

    public static Giuong? Get(string id) =>
        Db.Query("""
            SELECT MaGiuong, MaPhong, TenGiuong, LoaiGiuong, GiaGiuong, TrangThai
            FROM dbo.Giuong WHERE MaGiuong = @id
            """, r => new Giuong
        {
            MaGiuong = r.GetString("MaGiuong")!,
            MaPhong = r.GetString("MaPhong")!,
            TenGiuong = r.GetString("TenGiuong")!,
            LoaiGiuong = r.GetString("LoaiGiuong"),
            GiaGiuong = r.GetDecimal("GiaGiuong"),
            TrangThai = r.GetString("TrangThai")!
        }, Db.P("id", id)).FirstOrDefault();

    public static GiuongRow? GetRow(string id) =>
        Db.Query(SqlSearch + " WHERE g.MaGiuong = @id", Map, Db.P("id", id)).FirstOrDefault();

    public static List<GiuongRow> Available() =>
        Db.Query(SqlSearch + " WHERE g.TrangThai = N'Trong' ORDER BY k.TenKhoa, p.TenPhong, g.TenGiuong", Map);

    public static string Insert(Giuong g)
    {
        if (g.GiaGiuong < 0) throw new BusinessException("Giá giường không hợp lệ.");
        g.MaGiuong = IdGenerator.NextSimple("G", "Giuong", "MaGiuong", 2);
        Db.Execute("""
            INSERT INTO dbo.Giuong (MaGiuong, MaPhong, TenGiuong, LoaiGiuong, GiaGiuong, TrangThai)
            VALUES (@id, @p, @ten, @loai, @gia, @tt)
            """, Db.P("id", g.MaGiuong), Db.P("p", g.MaPhong), Db.P("ten", g.TenGiuong),
            Db.P("loai", g.LoaiGiuong), Db.P("gia", g.GiaGiuong), Db.P("tt", g.TrangThai));
        return g.MaGiuong;
    }

    public static void Update(Giuong g) =>
        Db.Execute("""
            UPDATE dbo.Giuong SET MaPhong = @p, TenGiuong = @ten, LoaiGiuong = @loai,
                   GiaGiuong = @gia, TrangThai = @tt
            WHERE MaGiuong = @id
            """, Db.P("id", g.MaGiuong), Db.P("p", g.MaPhong), Db.P("ten", g.TenGiuong),
            Db.P("loai", g.LoaiGiuong), Db.P("gia", g.GiaGiuong), Db.P("tt", g.TrangThai));

    public static void Delete(string id)
    {
        if (Db.Scalar<int>("SELECT COUNT(*) FROM dbo.PhanGiuong WHERE MaGiuong = @id", Db.P("id", id)) > 0)
            throw new BusinessException("Giường đã có lịch sử phân giường, không thể xóa.");
        Db.Execute("DELETE FROM dbo.Giuong WHERE MaGiuong = @id", Db.P("id", id));
    }

    public static void SetTrangThai(string id, string trangThai) =>
        Db.Execute("UPDATE dbo.Giuong SET TrangThai = @tt WHERE MaGiuong = @id",
            Db.P("tt", trangThai), Db.P("id", id));

    private static GiuongRow Map(Microsoft.Data.SqlClient.SqlDataReader r) => new()
    {
        MaGiuong = r.GetString("MaGiuong")!,
        MaPhong = r.GetString("MaPhong")!,
        TenPhong = r.GetString("TenPhong")!,
        TenKhoa = r.GetString("TenKhoa")!,
        TenGiuong = r.GetString("TenGiuong")!,
        LoaiGiuong = r.GetString("LoaiGiuong"),
        GiaGiuong = r.GetDecimal("GiaGiuong"),
        TrangThai = r.GetString("TrangThai")!,
        MaBenhNhan = r.GetString("MaBenhNhan"),
        HoTenBenhNhan = r.GetString("HoTenBenhNhan")
    };

    private static object NullIfEmpty(string? value) =>
        string.IsNullOrWhiteSpace(value) ? DBNull.Value : value;
}
