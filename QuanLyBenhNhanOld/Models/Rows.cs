namespace QuanLyBenhNhan.Models;

public sealed class PhieuNhapRow
{
    public string MaPhieuNhap { get; set; } = "";
    public string MaDotDieuTri { get; set; } = "";
    public string MaBenhNhan { get; set; } = "";
    public string HoTenBenhNhan { get; set; } = "";
    public string MaDoiTuongThanhToan { get; set; } = "";
    public string TenLoai { get; set; } = "";
    public DateTime NgayNhap { get; set; }
    public string? LyDoVaoVien { get; set; }
    public string? ChanDoanSoBo { get; set; }
    public string? TinhTrangLucVao { get; set; }
    public string? SoBenhAn { get; set; }
    public string TrangThai { get; set; } = "";
    public string TenKhoa { get; set; } = "";
    public string TenPhong { get; set; } = "";
    public string TenGiuong { get; set; } = "";
    public string MaGiuong { get; set; } = "";
    public string MaKhoa { get; set; } = "";
    public string MaPhong { get; set; } = "";
    public string? MaPhieuThuTamUng { get; set; }
    public string? MaBangKe { get; set; }
    public DateTime? NgayLapPhieu { get; set; }
    public string? NguoiLap { get; set; }
    public string TenNguoiLap { get; set; } = "";
    public bool DaBiXoa { get; set; }
    public string DaBiXoaText => DaBiXoa ? "Có" : "Không";
    public string TrangThaiText => TT.Text(TrangThai);
}

public sealed class PhieuXuatRow
{
    public string MaPhieuXuat { get; set; } = "";
    public string MaDotDieuTri { get; set; } = "";
    public string MaBenhNhan { get; set; } = "";
    public string HoTenBenhNhan { get; set; } = "";
    public DateTime NgayXuat { get; set; }
    public string? ChanDoanRaVien { get; set; }
    public string? TinhTrangRa { get; set; }
    public string HinhThucRaVien { get; set; } = "";
    public string? GhiChu { get; set; }
    public string TenKhoa { get; set; } = "";
    public string TenPhong { get; set; } = "";
    public string TenGiuong { get; set; } = "";
    public string TrangThaiDot { get; set; } = "";
    public string TrangThaiDotText => TT.Text(TrangThaiDot);
    public string? MaBacSiQuyetDinh { get; set; }
    public string TenBacSi { get; set; } = "";
    public DateTime? NgayTaoPhieu { get; set; }
    public bool DaBiXoa { get; set; }
    public string DaBiXoaText => DaBiXoa ? "Có" : "Không";
    public string HinhThucText => HinhThucRaVien switch
    {
        nameof(Models.HinhThucRaVien.RaVien) => "Ra viện",
        nameof(Models.HinhThucRaVien.ChuyenVien) => "Chuyển viện",
        nameof(Models.HinhThucRaVien.XinVe) => "Xin về",
        nameof(Models.HinhThucRaVien.TuVong) => "Tử vong",
        _ => HinhThucRaVien
    };
}

public sealed class PhieuThuRow
{
    public string MaPhieuThu { get; set; } = "";
    public string MaDotDieuTri { get; set; } = "";
    public string MaBenhNhan { get; set; } = "";
    public string HoTenBenhNhan { get; set; } = "";
    public DateTime NgayThu { get; set; }
    public decimal SoTien { get; set; }
    public string? HinhThucThanhToan { get; set; }
    public string? NguoiThu { get; set; }
    public string TenNguoiThu { get; set; } = "";
    public string TrangThaiDot { get; set; } = "";
    public string TrangThai { get; set; } = "HieuLuc";
    public string TrangThaiText => TrangThai == "DaHuy" ? "Đã hủy" : "Hiệu lực";
}

public sealed class BangKeRow
{
    public string MaBangKe { get; set; } = "";
    public string MaDotDieuTri { get; set; } = "";
    public string MaBenhNhan { get; set; } = "";
    public string HoTenBenhNhan { get; set; } = "";
    public DateTime NgayLap { get; set; }
    public decimal TongChiPhi { get; set; }
    public decimal ChiPhiBHYT { get; set; }
    public decimal ChiPhiBenhNhan { get; set; }
    public string TrangThai { get; set; } = "";
    public string? NguoiLap { get; set; }
    public string TenNguoiLap { get; set; } = "";
    public string TrangThaiText => TT.Text(TrangThai);
}

public sealed class ChiTietRow
{
    public string MaChiTiet { get; set; } = "";
    public string MaBangKe { get; set; } = "";
    public string MaDichVu { get; set; } = "";
    public string TenDichVu { get; set; } = "";
    public int SoLuong { get; set; }
    public decimal DonGia { get; set; }
    public decimal ThanhTien { get; set; }
    public bool TrongPhamViBHYT { get; set; }
    public string BHYTText => TrongPhamViBHYT ? "Có" : "Không";
}

public sealed class HoaDonRow
{
    public string MaHoaDon { get; set; } = "";
    public string MaDotDieuTri { get; set; } = "";
    public string MaBenhNhan { get; set; } = "";
    public string HoTenBenhNhan { get; set; } = "";
    public DateTime NgayLap { get; set; }
    public decimal TongChiPhi { get; set; }
    public decimal TienBHYTTra { get; set; }
    public decimal TienBenhNhanTra { get; set; }
    public decimal TienTamUng { get; set; }
    public decimal TienConLai { get; set; }
    public string TrangThai { get; set; } = "";
    public string? NguoiLap { get; set; }
    public string TenNguoiLap { get; set; } = "";
    public string TrangThaiText => TT.Text(TrangThai);
}

public sealed class InvoicePreview
{
    public string MaDotDieuTri { get; set; } = "";
    public string MaBenhNhan { get; set; } = "";
    public string HoTenBenhNhan { get; set; } = "";
    public string TenLoai { get; set; } = "";
    public decimal TyLeHuong { get; set; }
    public decimal TongChiPhi { get; set; }
    public decimal ChiPhiBHYT { get; set; }
    public decimal TienBHYTTra { get; set; }
    public decimal TienBenhNhanTra { get; set; }
    public decimal TienTamUng { get; set; }
    public decimal TienConLai { get; set; }
}

public sealed class NguoiDungRow
{
    public string MaNguoiDung { get; set; } = "";
    public string MaTaiKhoan { get; set; } = "";
    public string HoTen { get; set; } = "";
    public string TenDangNhap { get; set; } = "";
    public string? Email { get; set; }
    public string? ChucDanh { get; set; }
    public string? KhoaPhong { get; set; }
    public string? DienThoai { get; set; }
    public string TrangThai { get; set; } = "";
    public string VaiTroText { get; set; } = "";
    public string? MaVaiTro { get; set; }
    public bool DoiMatKhauLanDau { get; set; }
    public string TrangThaiText => TT.Text(TrangThai);
    public string DoiMatKhauText => DoiMatKhauLanDau ? "Có" : "Không";
}

public sealed class NhatKyRow
{
    public long MaNhatKy { get; set; }
    public DateTime ThoiDiem { get; set; }
    public string? TenNguoiDung { get; set; }
    public string? TenDangNhap { get; set; }
    public string? LoaiThaoTac { get; set; }
    public string? DoiTuongTacDong { get; set; }
    public string? GiaTriTruoc { get; set; }
    public string? GiaTriSau { get; set; }
    public string? DiaChiIP { get; set; }
}

public sealed class ReportRow
{
    public string MaChungTu { get; set; } = "";
    public DateTime NgayLap { get; set; }
    public string LoaiNghiepVu { get; set; } = "";
    public decimal SoTien { get; set; }
    public string NguoiLap { get; set; } = "";
    public string TrangThai { get; set; } = "";
    public string TrangThaiText => TT.Text(TrangThai);
}

public sealed class ReportSummary
{
    public int SoLuotNhap { get; set; }
    public int SoLuotXuat { get; set; }
    public int TongBanGhi { get; set; }
    public decimal TongSoTien { get; set; }
}

public sealed class PhongRow
{
    public string MaPhong { get; set; } = "";
    public string MaKhoa { get; set; } = "";
    public string TenKhoa { get; set; } = "";
    public string TenPhong { get; set; } = "";
    public string LoaiPhong { get; set; } = "";
    public int SoGiuong { get; set; }
    public string TrangThai { get; set; } = "";
    public string LoaiPhongText => LoaiPhong == nameof(Models.LoaiPhong.DichVu) ? "Phòng dịch vụ" : "Phòng thường";
    public string TrangThaiText => TT.Text(TrangThai);
}

public sealed class GiuongRow
{
    public string MaGiuong { get; set; } = "";
    public string MaPhong { get; set; } = "";
    public string TenPhong { get; set; } = "";
    public string TenKhoa { get; set; } = "";
    public string TenGiuong { get; set; } = "";
    public string? LoaiGiuong { get; set; }
    public decimal GiaGiuong { get; set; }
    public string TrangThai { get; set; } = "";
    public string? MaBenhNhan { get; set; }
    public string? HoTenBenhNhan { get; set; }
    public bool ConTrong => TrangThai == TT.Trong;
    public string ConTrongText => ConTrong ? "Có" : "Không";
    public string TrangThaiText => TT.Text(TrangThai);
}

public sealed class DotLookup
{
    public string MaDotDieuTri { get; set; } = "";
    public string MaBenhNhan { get; set; } = "";
    public string HoTenBenhNhan { get; set; } = "";
    public DateTime NgayVao { get; set; }
    public string TrangThai { get; set; } = "";
    public string Display => $"{MaDotDieuTri} - {HoTenBenhNhan} ({NgayVao:dd/MM/yyyy})";
    public override string ToString() => Display;
}

public sealed class PermissionModule
{
    public string Module { get; set; } = "";
    public string TenChucNang { get; set; } = "";
    public List<Quyen> Permissions { get; set; } = new();
}
