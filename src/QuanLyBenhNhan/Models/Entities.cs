namespace QuanLyBenhNhan.Models;

public sealed class Khoa
{
    public string MaKhoa { get; set; } = "";
    public string TenKhoa { get; set; } = "";
    public string? TruongKhoa { get; set; }
    public string? SoDienThoai { get; set; }
    public string? MoTa { get; set; }
    public string TrangThai { get; set; } = TT.HoatDong;
    public string TrangThaiText => TT.Text(TrangThai);
}

public sealed class Phong
{
    public string MaPhong { get; set; } = "";
    public string MaKhoa { get; set; } = "";
    public string TenPhong { get; set; } = "";
    public string LoaiPhong { get; set; } = nameof(Models.LoaiPhong.Thuong);
    public int SoGiuong { get; set; }
    public string TrangThai { get; set; } = TT.HoatDong;
}

public sealed class Giuong
{
    public string MaGiuong { get; set; } = "";
    public string MaPhong { get; set; } = "";
    public string TenGiuong { get; set; } = "";
    public string? LoaiGiuong { get; set; }
    public decimal GiaGiuong { get; set; }
    public string TrangThai { get; set; } = TT.Trong;
    public bool ConTrong => TrangThai == TT.Trong;
    public string TrangThaiText => TT.Text(TrangThai);
}

public sealed class DichVu
{
    public string MaDichVu { get; set; } = "";
    public string TenDichVu { get; set; } = "";
    public string? NhomDichVu { get; set; }
    public string? DonViTinh { get; set; }
    public decimal DonGia { get; set; }
    public bool TrongPhamViBHYT { get; set; }
    public bool DaXoa { get; set; }
    public string BHYTText => TrongPhamViBHYT ? "Có" : "Không";
    public string DaXoaText => DaXoa ? "Đã xóa" : "Đang dùng";
}

public sealed class BenhNhan
{
    public string MaBenhNhan { get; set; } = "";
    public string HoTen { get; set; } = "";
    public DateTime? NgaySinh { get; set; }
    public string? GioiTinh { get; set; }
    public string? SoCCCD { get; set; }
    public string? SoBHYT { get; set; }
    public string? DiaChi { get; set; }
    public string? NgheNghiep { get; set; }
    public string? DanToc { get; set; }
    public string? NguoiThanLienHe { get; set; }
    public string? SoDienThoai { get; set; }
}

public sealed class LoaiDoiTuongThanhToan
{
    public string MaLoai { get; set; } = "";
    public string TenLoai { get; set; } = "";
    public decimal TyLeHuong { get; set; }
    public bool LaBHYT { get; set; }
    public string? MoTa { get; set; }
    public string BHYTText => LaBHYT ? "Có" : "Không";
    public string TyLePercent => TyLeHuong.ToString("0.##") + " (" + (TyLeHuong * 100).ToString("0") + "%)";
}

public sealed class PhieuNhapVien
{
    public string MaPhieuNhap { get; set; } = "";
    public string MaBenhNhan { get; set; } = "";
    public string MaDoiTuongThanhToan { get; set; } = "";
    public DateTime NgayNhap { get; set; } = DateTime.Now;
    public string? LyDoVaoVien { get; set; }
    public string? ChanDoanSoBo { get; set; }
    public string? TinhTrangLucVao { get; set; }
    public string? SoBenhAn { get; set; }
    public string TrangThai { get; set; } = TT.DaTiepNhan;
    public DateTime? NgayLapPhieu { get; set; } = DateTime.Now;
    public string? NguoiLap { get; set; }
    public bool DaBiXoa { get; set; }
}

public sealed class PhieuXuatVien
{
    public string MaPhieuXuat { get; set; } = "";
    public DateTime NgayXuat { get; set; } = DateTime.Now;
    public string? ChanDoanRaVien { get; set; }
    public string? TinhTrangRa { get; set; }
    public string HinhThucRaVien { get; set; } = nameof(Models.HinhThucRaVien.RaVien);
    public string? GhiChu { get; set; }
    public string? MaBacSiQuyetDinh { get; set; }
    public DateTime? NgayTaoPhieu { get; set; } = DateTime.Now;
    public bool DaBiXoa { get; set; }
}

public sealed class DotDieuTri
{
    public string MaDotDieuTri { get; set; } = "";
    public string MaBenhNhan { get; set; } = "";
    public string MaPhieuNhap { get; set; } = "";
    public string? MaPhieuXuat { get; set; }
    public string? MaBangKe { get; set; }
    public DateTime NgayVao { get; set; } = DateTime.Now;
    public DateTime? NgayRa { get; set; }
    public string TrangThai { get; set; } = TT.DangDieuTri;
}

public sealed class PhieuThuTamUng
{
    public string MaPhieuThu { get; set; } = "";
    public string MaDotDieuTri { get; set; } = "";
    public DateTime NgayThu { get; set; } = DateTime.Now;
    public decimal SoTien { get; set; }
    public string? HinhThucThanhToan { get; set; }
    public string? NguoiThu { get; set; }
    public string TrangThai { get; set; } = "HieuLuc";
}

public sealed class PhanGiuong
{
    public string MaPhanGiuong { get; set; } = "";
    public string MaDotDieuTri { get; set; } = "";
    public string MaGiuong { get; set; } = "";
    public DateTime NgayBatDau { get; set; } = DateTime.Now;
    public DateTime? NgayKetThuc { get; set; }
}

public sealed class BangKeChiPhi
{
    public string MaBangKe { get; set; } = "";
    public DateTime NgayLap { get; set; } = DateTime.Now;
    public decimal TongChiPhi { get; set; }
    public decimal ChiPhiBHYT { get; set; }
    public decimal ChiPhiBenhNhan { get; set; }
    public string TrangThai { get; set; } = TT.ChuaChot;
    public string? NguoiLap { get; set; }
}

public sealed class ChiTietBangKe
{
    public string MaChiTiet { get; set; } = "";
    public string MaBangKe { get; set; } = "";
    public string MaDichVu { get; set; } = "";
    public int SoLuong { get; set; } = 1;
    public decimal DonGia { get; set; }
    public decimal ThanhTien { get; set; }
    public bool TrongPhamViBHYT { get; set; }
}

public sealed class HoaDonVienPhi
{
    public string MaHoaDon { get; set; } = "";
    public string MaDotDieuTri { get; set; } = "";
    public DateTime NgayLap { get; set; } = DateTime.Now;
    public decimal TongChiPhi { get; set; }
    public decimal TienBHYTTra { get; set; }
    public decimal TienBenhNhanTra { get; set; }
    public decimal TienTamUng { get; set; }
    public decimal TienConLai { get; set; }
    public string TrangThai { get; set; } = TT.ChuaThanhToan;
    public string? NguoiLap { get; set; }
}

public sealed class NguoiDung
{
    public string MaNguoiDung { get; set; } = "";
    public string HoTen { get; set; } = "";
    public string? MaNhanVien { get; set; }
    public string? KhoaPhong { get; set; }
    public string? ChucDanh { get; set; }
    public string? DienThoai { get; set; }
    public string? Email { get; set; }
    public string TrangThai { get; set; } = TT.HoatDong;
}

public sealed class TaiKhoan
{
    public string MaTaiKhoan { get; set; } = "";
    public string MaNguoiDung { get; set; } = "";
    public string TenDangNhap { get; set; } = "";
    public string MatKhauHash { get; set; } = "";
    public string? Salt { get; set; }
    public DateTime NgayTao { get; set; } = DateTime.Now;
    public DateTime? LanDangNhapCuoi { get; set; }
    public string TrangThai { get; set; } = TT.HoatDong;
    public bool DoiMatKhauLanDau { get; set; }
}

public sealed class VaiTro
{
    public string MaVaiTro { get; set; } = "";
    public string TenVaiTro { get; set; } = "";
    public string? MoTa { get; set; }
}

public sealed class Quyen
{
    public string MaQuyen { get; set; } = "";
    public string TenQuyen { get; set; } = "";
    public string MaChucNang { get; set; } = "";
    public string HanhDong { get; set; } = "";
}

public sealed class NhatKyHoatDong
{
    public long MaNhatKy { get; set; }
    public string? MaNguoiDung { get; set; }
    public DateTime ThoiDiem { get; set; }
    public string? LoaiThaoTac { get; set; }
    public string? DoiTuongTacDong { get; set; }
    public string? GiaTriTruoc { get; set; }
    public string? GiaTriSau { get; set; }
    public string? DiaChiIP { get; set; }
}

public sealed class LookupItem
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public object? Tag { get; set; }
    public override string ToString() => Name;
}
