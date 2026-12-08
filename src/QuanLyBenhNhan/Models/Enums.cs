namespace QuanLyBenhNhan.Models;

public enum LoaiPhong { Thuong, DichVu }
public enum TrangThaiGiuong { Trong, DangSuDung, BaoTri }
public enum HinhThucRaVien { RaVien, ChuyenVien, XinVe, TuVong }
public enum TrangThaiDotDieuTri { DangDieuTri, DaRaVien, DaDong }
public enum TrangThaiBangKe { ChuaChot, DaChot }
public enum TrangThaiHoaDon { ChuaThanhToan, DaThanhToan, DaHuy }
public enum HanhDongQuyen { Xem, Them, Sua, Xoa, Duyet, In }
public enum TrangThaiTaiKhoan { HoatDong, BiKhoa }

/// <summary>Giá trị trạng thái lưu trong CSDL (PascalCase, không dấu).</summary>
public static class TT
{
    public const string HoatDong = "HoatDong";
    public const string BiKhoa = "BiKhoa";
    public const string Ngung = "Ngung";

    public const string Trong = "Trong";
    public const string DangSuDung = "DangSuDung";
    public const string BaoTri = "BaoTri";

    public const string DangDieuTri = "DangDieuTri";
    public const string DaRaVien = "DaRaVien";
    public const string DaDong = "DaDong";

    public const string ChuaChot = "ChuaChot";
    public const string DaChot = "DaChot";

    public const string ChuaThanhToan = "ChuaThanhToan";
    public const string DaThanhToan = "DaThanhToan";
    public const string DaHuy = "DaHuy";

    public const string DaTiepNhan = "DaTiepNhan";
    public const string DaHuyPhieu = "DaHuy";

    public static string Text(string value) => value switch
    {
        Trong => "Còn trống",
        DangSuDung => "Đang sử dụng",
        BaoTri => "Bảo trì",
        DangDieuTri => "Đang điều trị",
        DaRaVien => "Đã ra viện",
        DaDong => "Đã đóng",
        ChuaChot => "Chưa chốt",
        DaChot => "Đã chốt",
        ChuaThanhToan => "Chưa thanh toán",
        DaThanhToan => "Đã thanh toán",
        DaHuy => "Đã huỷ",
        DaTiepNhan => "Đã tiếp nhận",
        HoatDong => "Hoạt động",
        BiKhoa => "Bị khoá",
        Ngung => "Ngừng hoạt động",
        _ => value
    };
}

public static class ActionText
{
    public static string Text(string action) => action switch
    {
        nameof(HanhDongQuyen.Xem) => "Xem",
        nameof(HanhDongQuyen.Them) => "Thêm",
        nameof(HanhDongQuyen.Sua) => "Sửa",
        nameof(HanhDongQuyen.Xoa) => "Xoá",
        nameof(HanhDongQuyen.Duyet) => "Duyệt",
        nameof(HanhDongQuyen.In) => "In",
        _ => action
    };
}
