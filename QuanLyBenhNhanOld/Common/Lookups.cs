using QuanLyBenhNhan.Models;

namespace QuanLyBenhNhan.Common;

public static class Lookups
{
    public static List<LookupItem> Of(params (string Id, string Name)[] values) =>
        values.Select(v => new LookupItem { Id = v.Id, Name = v.Name }).ToList();

    public static List<LookupItem> Gender() => Of(("Nam", "Nam"), ("Nữ", "Nữ"), ("Khác", "Khác"));

    public static List<LookupItem> AccountStatus() => Of((TT.HoatDong, "Hoạt động"), (TT.BiKhoa, "Bị khóa"));

    public static List<LookupItem> ActiveStatus() => Of((TT.HoatDong, "Hoạt động"), (TT.Ngung, "Ngừng hoạt động"));

    public static List<LookupItem> RoomType() => Of((nameof(LoaiPhong.Thuong), "Phòng thường"), (nameof(LoaiPhong.DichVu), "Phòng dịch vụ"));

    public static List<LookupItem> BedType() => Of(("Thường", "Giường thường"), ("Dịch vụ", "Giường dịch vụ"));

    public static List<LookupItem> BedStatus() => Of((TT.Trong, "Còn trống"), (TT.DangSuDung, "Đang sử dụng"), (TT.BaoTri, "Bảo trì"));

    public static List<LookupItem> DischargeType() => Of(
        (nameof(HinhThucRaVien.RaVien), "Ra viện"),
        (nameof(HinhThucRaVien.ChuyenVien), "Chuyển viện"),
        (nameof(HinhThucRaVien.XinVe), "Xin về"),
        (nameof(HinhThucRaVien.TuVong), "Tử vong"));

    public static List<LookupItem> PaymentMethod() => Of(
        ("Tiền mặt", "Tiền mặt"), ("Chuyển khoản", "Chuyển khoản"),
        ("Thẻ ngân hàng", "Thẻ ngân hàng"), ("Ví điện tử", "Ví điện tử"));

    public static List<LookupItem> BangKeStatus() => Of(
        (TT.ChuaChot, "Chưa chốt"), (TT.DaChot, "Đã chốt"), (TT.DaHuy, "Đã hủy"));

    public static List<LookupItem> InvoiceStatus() => Of(
        (TT.ChuaThanhToan, "Chưa thanh toán"), (TT.DaThanhToan, "Đã thanh toán"), (TT.DaHuy, "Đã hủy"));

    public static List<LookupItem> AdvanceStatus() => Of(("HieuLuc", "Hiệu lực"), ("DaHuy", "Đã hủy"));

    public static List<LookupItem> BoolText(string yes = "Có", string no = "Không") =>
        Of(("true", yes), ("false", no));
}

public static class Vals
{
    public static string? Str(IReadOnlyDictionary<string, object?> values, string key) =>
        values.TryGetValue(key, out var value) ? value?.ToString()?.Trim() : null;

    public static string StrOrEmpty(IReadOnlyDictionary<string, object?> values, string key) =>
        Str(values, key) ?? "";

    public static decimal Dec(IReadOnlyDictionary<string, object?> values, string key)
    {
        if (!values.TryGetValue(key, out var value) || value is null)
            return 0;
        return value switch
        {
            decimal d => d,
            int i => i,
            long l => l,
            double db => (decimal)db,
            string s => Ui.ParseDecimal(s) ?? 0,
            _ => 0
        };
    }

    public static decimal? DecOrNull(IReadOnlyDictionary<string, object?> values, string key)
    {
        if (!values.TryGetValue(key, out var value) || value is null)
            return null;
        return value switch
        {
            decimal d => d,
            int i => i,
            string s => Ui.ParseDecimal(s),
            _ => null
        };
    }

    public static int Int(IReadOnlyDictionary<string, object?> values, string key) => (int)Dec(values, key);

    public static bool Bool(IReadOnlyDictionary<string, object?> values, string key) =>
        values.TryGetValue(key, out var value) && value is bool b && b;

    public static DateTime? Date(IReadOnlyDictionary<string, object?> values, string key) =>
        values.TryGetValue(key, out var value) && value is DateTime date ? date : null;

    public static DateTime DateOrNow(IReadOnlyDictionary<string, object?> values, string key) =>
        Date(values, key) ?? DateTime.Now;
}
