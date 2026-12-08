namespace QuanLyBenhNhan.Common;

/// <summary>Mã chức năng dùng thống nhất giữa CSDL, phân quyền và menu.</summary>
public static class Modules
{
    public const string BenhNhan = "BENH_NHAN";
    public const string PhieuNhap = "PHIEU_NHAP";
    public const string PhieuXuat = "PHIEU_XUAT";
    public const string TamUng = "TAM_UNG";
    public const string BangKe = "BANG_KE";
    public const string HoaDon = "HOA_DON";
    public const string BaoCao = "BAO_CAO";
    public const string NguoiDung = "NGUOI_DUNG";
    public const string PhanQuyen = "PHAN_QUYEN";
    public const string NhatKy = "NHAT_KY";
    public const string DichVu = "DICH_VU";
    public const string Giuong = "GIUONG";
    public const string Phong = "PHONG";
    public const string Khoa = "KHOA";
    public const string LoaiDoiTuong = "LOAI_DOI_TUONG";

    public static readonly (string Code, string Name)[] All =
    {
        (BenhNhan, "Quản lý bệnh nhân"),
        (PhieuNhap, "Quản lý phiếu nhập viện"),
        (PhieuXuat, "Quản lý phiếu xuất viện"),
        (TamUng, "Quản lý phiếu thu tạm ứng"),
        (BangKe, "Quản lý bảng kê chi phí"),
        (HoaDon, "Quản lý hoá đơn viện phí"),
        (BaoCao, "Lập báo cáo thống kê"),
        (NguoiDung, "Quản lý người dùng"),
        (PhanQuyen, "Phân quyền người dùng"),
        (NhatKy, "Theo dõi nhật ký hoạt động"),
        (DichVu, "Quản lý dịch vụ"),
        (Giuong, "Quản lý giường"),
        (Phong, "Quản lý phòng"),
        (Khoa, "Quản lý khoa"),
        (LoaiDoiTuong, "Quản lý loại đối tượng thanh toán")
    };

    public static string NameOf(string code) =>
        All.FirstOrDefault(m => m.Code == code).Name ?? code;
}
