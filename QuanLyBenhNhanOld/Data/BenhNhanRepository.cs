using QuanLyBenhNhan.Common;
using QuanLyBenhNhan.Models;

namespace QuanLyBenhNhan.Data;

public static class BenhNhanRepository
{
    private const string SelectColumns = """
        SELECT MaBenhNhan, HoTen, NgaySinh, GioiTinh, SoCCCD, SoBHYT,
               DiaChi, NgheNghiep, DanToc, NguoiThanLienHe, SoDienThoai
        FROM dbo.BenhNhan
        """;

    public static List<BenhNhan> Search(string? keyword)
    {
        var kw = string.IsNullOrWhiteSpace(keyword) ? null : "%" + keyword.Trim() + "%";
        var sql = SelectColumns + """
            WHERE (@kw IS NULL OR MaBenhNhan LIKE @kw OR HoTen LIKE @kw
                   OR SoCCCD LIKE @kw OR SoBHYT LIKE @kw OR SoDienThoai LIKE @kw)
            ORDER BY HoTen
            """;
        return Db.Query(sql, Map, Db.P("kw", kw));
    }

    public static BenhNhan? Get(string maBenhNhan) =>
        Db.Query(SelectColumns + " WHERE MaBenhNhan = @id", Map, Db.P("id", maBenhNhan))
          .FirstOrDefault();

    public static List<LookupItem> Lookup() =>
        Db.Query("SELECT MaBenhNhan, HoTen FROM dbo.BenhNhan ORDER BY HoTen",
            r => new LookupItem { Id = r.GetString("MaBenhNhan")!, Name = r.GetString("HoTen")! });

    public static string Insert(BenhNhan bn)
    {
        bn.MaBenhNhan = IdGenerator.NextSimple("BN", "BenhNhan", "MaBenhNhan", 4);
        Db.Execute("""
            INSERT INTO dbo.BenhNhan
                (MaBenhNhan, HoTen, NgaySinh, GioiTinh, SoCCCD, SoBHYT,
                 DiaChi, NgheNghiep, DanToc, NguoiThanLienHe, SoDienThoai)
            VALUES (@id, @ten, @ns, @gt, @cccd, @bhyt, @dc, @nn, @dt, @nt, @sdt)
            """,
            Db.P("id", bn.MaBenhNhan), Db.P("ten", bn.HoTen), Db.P("ns", bn.NgaySinh),
            Db.P("gt", bn.GioiTinh), Db.P("cccd", EmptyToNull(bn.SoCCCD)), Db.P("bhyt", bn.SoBHYT),
            Db.P("dc", bn.DiaChi), Db.P("nn", bn.NgheNghiep), Db.P("dt", bn.DanToc),
            Db.P("nt", bn.NguoiThanLienHe), Db.P("sdt", bn.SoDienThoai));
        return bn.MaBenhNhan;
    }

    public static void Update(BenhNhan bn)
    {
        Db.Execute("""
            UPDATE dbo.BenhNhan
            SET HoTen = @ten, NgaySinh = @ns, GioiTinh = @gt, SoCCCD = @cccd, SoBHYT = @bhyt,
                DiaChi = @dc, NgheNghiep = @nn, DanToc = @dt, NguoiThanLienHe = @nt, SoDienThoai = @sdt
            WHERE MaBenhNhan = @id
            """,
            Db.P("id", bn.MaBenhNhan), Db.P("ten", bn.HoTen), Db.P("ns", bn.NgaySinh),
            Db.P("gt", bn.GioiTinh), Db.P("cccd", EmptyToNull(bn.SoCCCD)), Db.P("bhyt", bn.SoBHYT),
            Db.P("dc", bn.DiaChi), Db.P("nn", bn.NgheNghiep), Db.P("dt", bn.DanToc),
            Db.P("nt", bn.NguoiThanLienHe), Db.P("sdt", bn.SoDienThoai));
    }

    public static void Delete(string maBenhNhan)
    {
        var dots = Db.Scalar<int>("SELECT COUNT(*) FROM dbo.DotDieuTri WHERE MaBenhNhan = @id",
            Db.P("id", maBenhNhan));
        if (dots > 0)
            throw new BusinessException("Bệnh nhân đã có đợt điều trị, không thể xóa. Hãy giữ hồ sơ để truy vết.");
        Db.Execute("DELETE FROM dbo.BenhNhan WHERE MaBenhNhan = @id", Db.P("id", maBenhNhan));
    }

    public static bool CccdExists(string? cccd, string? exceptId = null)
    {
        if (string.IsNullOrWhiteSpace(cccd))
            return false;
        return Db.Scalar<int>("""
            SELECT COUNT(*) FROM dbo.BenhNhan
            WHERE SoCCCD = @c AND (@e IS NULL OR MaBenhNhan <> @e)
            """, Db.P("c", cccd.Trim()), Db.P("e", exceptId)) > 0;
    }

    private static BenhNhan Map(Microsoft.Data.SqlClient.SqlDataReader r) => new()
    {
        MaBenhNhan = r.GetString("MaBenhNhan")!,
        HoTen = r.GetString("HoTen")!,
        NgaySinh = r.GetNullableDate("NgaySinh"),
        GioiTinh = r.GetString("GioiTinh"),
        SoCCCD = r.GetString("SoCCCD"),
        SoBHYT = r.GetString("SoBHYT"),
        DiaChi = r.GetString("DiaChi"),
        NgheNghiep = r.GetString("NgheNghiep"),
        DanToc = r.GetString("DanToc"),
        NguoiThanLienHe = r.GetString("NguoiThanLienHe"),
        SoDienThoai = r.GetString("SoDienThoai")
    };

    private static object EmptyToNull(string? value) =>
        string.IsNullOrWhiteSpace(value) ? DBNull.Value : value.Trim();
}
