using QuanLyBenhNhan.Common;
using QuanLyBenhNhan.Models;

namespace QuanLyBenhNhan.Data;

public static class DichVuRepository
{
    private const string SelectSql = """
        SELECT MaDichVu, TenDichVu, NhomDichVu, DonViTinh, DonGia, TrongPhamViBHYT, DaXoa
        FROM dbo.DichVu
        """;

    public static List<DichVu> Search(string? keyword, bool? daXoa)
    {
        var kw = string.IsNullOrWhiteSpace(keyword) ? null : "%" + keyword.Trim() + "%";
        return Db.Query(SelectSql + """
            WHERE (@kw IS NULL OR MaDichVu LIKE @kw OR TenDichVu LIKE @kw OR NhomDichVu LIKE @kw)
              AND (@dx IS NULL OR DaXoa = @dx)
            ORDER BY MaDichVu
            """, Map, Db.P("kw", kw),
            Db.P("dx", daXoa.HasValue ? (daXoa.Value ? 1 : 0) : DBNull.Value));
    }

    public static List<DichVu> All(bool includeDeleted = false) =>
        Db.Query(SelectSql + (includeDeleted ? "" : " WHERE DaXoa = 0") + " ORDER BY TenDichVu", Map);

    public static DichVu? Get(string id) =>
        Db.Query(SelectSql + " WHERE MaDichVu = @id", Map, Db.P("id", id)).FirstOrDefault();

    public static List<LookupItem> Lookup() =>
        Db.Query(SelectSql + " WHERE DaXoa = 0 ORDER BY TenDichVu",
            r => new LookupItem
            {
                Id = r.GetString("MaDichVu")!,
                Name = r.GetString("TenDichVu")!,
                Tag = Map(r)
            });

    public static string Insert(DichVu dv)
    {
        if (string.IsNullOrWhiteSpace(dv.TenDichVu))
            throw new BusinessException("Tên dịch vụ không được để trống.");
        if (dv.DonGia < 0)
            throw new BusinessException("Đơn giá không hợp lệ.");
        dv.MaDichVu = IdGenerator.NextSimple("DV", "DichVu", "MaDichVu", 2);
        Db.Execute("""
            INSERT INTO dbo.DichVu (MaDichVu, TenDichVu, NhomDichVu, DonViTinh, DonGia, TrongPhamViBHYT, DaXoa)
            VALUES (@id, @ten, @nhom, @dvt, @gia, @bhyt, 0)
            """, Db.P("id", dv.MaDichVu), Db.P("ten", dv.TenDichVu), Db.P("nhom", dv.NhomDichVu),
            Db.P("dvt", dv.DonViTinh), Db.P("gia", dv.DonGia), Db.P("bhyt", dv.TrongPhamViBHYT));
        return dv.MaDichVu;
    }

    public static void Update(DichVu dv)
    {
        if (string.IsNullOrWhiteSpace(dv.TenDichVu))
            throw new BusinessException("Tên dịch vụ không được để trống.");
        if (dv.DonGia < 0)
            throw new BusinessException("Đơn giá không hợp lệ.");
        Db.Execute("""
            UPDATE dbo.DichVu SET TenDichVu = @ten, NhomDichVu = @nhom, DonViTinh = @dvt,
                   DonGia = @gia, TrongPhamViBHYT = @bhyt
            WHERE MaDichVu = @id
            """, Db.P("id", dv.MaDichVu), Db.P("ten", dv.TenDichVu), Db.P("nhom", dv.NhomDichVu),
            Db.P("dvt", dv.DonViTinh), Db.P("gia", dv.DonGia), Db.P("bhyt", dv.TrongPhamViBHYT));
    }

    public static void SoftDelete(string id)
    {
        if (Db.Scalar<int>("SELECT COUNT(*) FROM dbo.ChiTietBangKe WHERE MaDichVu = @id", Db.P("id", id)) > 0)
        {
            Db.Execute("UPDATE dbo.DichVu SET DaXoa = 1 WHERE MaDichVu = @id", Db.P("id", id));
            return;
        }
        Db.Execute("UPDATE dbo.DichVu SET DaXoa = 1 WHERE MaDichVu = @id", Db.P("id", id));
    }

    public static void Restore(string id) =>
        Db.Execute("UPDATE dbo.DichVu SET DaXoa = 0 WHERE MaDichVu = @id", Db.P("id", id));

    private static DichVu Map(Microsoft.Data.SqlClient.SqlDataReader r) => new()
    {
        MaDichVu = r.GetString("MaDichVu")!,
        TenDichVu = r.GetString("TenDichVu")!,
        NhomDichVu = r.GetString("NhomDichVu"),
        DonViTinh = r.GetString("DonViTinh"),
        DonGia = r.GetDecimal("DonGia"),
        TrongPhamViBHYT = r.GetBool("TrongPhamViBHYT"),
        DaXoa = r.GetBool("DaXoa")
    };
}

public static class LoaiDoiTuongRepository
{
    private const string SelectSql = """
        SELECT MaLoai, TenLoai, TyLeHuong, LaBHYT, MoTa
        FROM dbo.LoaiDoiTuongThanhToan
        """;

    public static List<LoaiDoiTuongThanhToan> Search(string? keyword, bool? laBhyt)
    {
        var kw = string.IsNullOrWhiteSpace(keyword) ? null : "%" + keyword.Trim() + "%";
        return Db.Query(SelectSql + """
            WHERE (@kw IS NULL OR MaLoai LIKE @kw OR TenLoai LIKE @kw)
              AND (@b IS NULL OR LaBHYT = @b)
            ORDER BY MaLoai
            """, Map, Db.P("kw", kw),
            Db.P("b", laBhyt.HasValue ? (laBhyt.Value ? 1 : 0) : DBNull.Value));
    }

    public static List<LoaiDoiTuongThanhToan> All() => Db.Query(SelectSql + " ORDER BY MaLoai", Map);

    public static LoaiDoiTuongThanhToan? Get(string id) =>
        Db.Query(SelectSql + " WHERE MaLoai = @id", Map, Db.P("id", id)).FirstOrDefault();

    public static List<LookupItem> Lookup() =>
        Db.Query(SelectSql + " ORDER BY TenLoai",
            r => new LookupItem
            {
                Id = r.GetString("MaLoai")!,
                Name = r.GetString("TenLoai")!,
                Tag = Map(r)
            });

    public static string Insert(LoaiDoiTuongThanhToan l)
    {
        Validate(l);
        l.MaLoai = IdGenerator.NextSimple("L", "LoaiDoiTuongThanhToan", "MaLoai", 2);
        Db.Execute("""
            INSERT INTO dbo.LoaiDoiTuongThanhToan (MaLoai, TenLoai, TyLeHuong, LaBHYT, MoTa)
            VALUES (@id, @ten, @tyle, @bhyt, @mt)
            """, Db.P("id", l.MaLoai), Db.P("ten", l.TenLoai), Db.P("tyle", l.TyLeHuong),
            Db.P("bhyt", l.LaBHYT), Db.P("mt", l.MoTa));
        return l.MaLoai;
    }

    public static void Update(LoaiDoiTuongThanhToan l)
    {
        Validate(l);
        Db.Execute("""
            UPDATE dbo.LoaiDoiTuongThanhToan SET TenLoai = @ten, TyLeHuong = @tyle,
                   LaBHYT = @bhyt, MoTa = @mt
            WHERE MaLoai = @id
            """, Db.P("id", l.MaLoai), Db.P("ten", l.TenLoai), Db.P("tyle", l.TyLeHuong),
            Db.P("bhyt", l.LaBHYT), Db.P("mt", l.MoTa));
    }

    public static void Delete(string id)
    {
        if (Db.Scalar<int>("SELECT COUNT(*) FROM dbo.PhieuNhapVien WHERE MaDoiTuongThanhToan = @id", Db.P("id", id)) > 0)
            throw new BusinessException("Loại đối tượng đã được sử dụng, không thể xóa.");
        Db.Execute("DELETE FROM dbo.LoaiDoiTuongThanhToan WHERE MaLoai = @id", Db.P("id", id));
    }

    private static void Validate(LoaiDoiTuongThanhToan l)
    {
        if (string.IsNullOrWhiteSpace(l.TenLoai))
            throw new BusinessException("Tên loại đối tượng không được để trống.");
        if (l.TyLeHuong < 0 || l.TyLeHuong > 1)
            throw new BusinessException("Tỷ lệ hưởng phải nằm trong khoảng 0..1.");
        if (!l.LaBHYT && l.TyLeHuong != 0)
            throw new BusinessException("Đối tượng không phải BHYT phải có tỷ lệ hưởng bằng 0.");
    }

    private static LoaiDoiTuongThanhToan Map(Microsoft.Data.SqlClient.SqlDataReader r) => new()
    {
        MaLoai = r.GetString("MaLoai")!,
        TenLoai = r.GetString("TenLoai")!,
        TyLeHuong = r.GetDecimal("TyLeHuong"),
        LaBHYT = r.GetBool("LaBHYT"),
        MoTa = r.GetString("MoTa")
    };
}
