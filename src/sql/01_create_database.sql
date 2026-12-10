/* ============================================================
   01_create_database.sql
   Hệ thống quản lý bệnh nhân - Quản lý xuất nhập viện và viện phí
   SQL Server
   ------------------------------------------------------------
   Ghi chú:
   - Bám theo mô hình vật lý trong docs/diagrams/database/mo-hinh-vat-ly.puml.
   - Một số cột được bổ sung (có ghi chú "BỔ SUNG") để đáp ứng mockup
     giao diện mục 2.8 và các thao tác nghiệp vụ (người lập, hủy phiếu...).
   ============================================================ */

IF DB_ID(N'QuanLyVienPhi') IS NULL
BEGIN
    CREATE DATABASE QuanLyVienPhi;
END;
GO

USE QuanLyVienPhi;
GO

/* ---------- Xóa bảng cũ (theo thứ tự phụ thuộc) ---------- */
IF OBJECT_ID(N'dbo.NhatKyHoatDong', N'U') IS NOT NULL DROP TABLE dbo.NhatKyHoatDong;
IF OBJECT_ID(N'dbo.VaiTroQuyen', N'U') IS NOT NULL DROP TABLE dbo.VaiTroQuyen;
IF OBJECT_ID(N'dbo.NguoiDungVaiTro', N'U') IS NOT NULL DROP TABLE dbo.NguoiDungVaiTro;
IF OBJECT_ID(N'dbo.Quyen', N'U') IS NOT NULL DROP TABLE dbo.Quyen;
IF OBJECT_ID(N'dbo.VaiTro', N'U') IS NOT NULL DROP TABLE dbo.VaiTro;
IF OBJECT_ID(N'dbo.TaiKhoan', N'U') IS NOT NULL DROP TABLE dbo.TaiKhoan;
IF OBJECT_ID(N'dbo.HoaDonVienPhi', N'U') IS NOT NULL DROP TABLE dbo.HoaDonVienPhi;
IF OBJECT_ID(N'dbo.ChiTietBangKe', N'U') IS NOT NULL DROP TABLE dbo.ChiTietBangKe;
IF OBJECT_ID(N'dbo.DotDieuTri', N'U') IS NOT NULL DROP TABLE dbo.DotDieuTri;
IF OBJECT_ID(N'dbo.BangKeChiPhi', N'U') IS NOT NULL DROP TABLE dbo.BangKeChiPhi;
IF OBJECT_ID(N'dbo.PhanGiuong', N'U') IS NOT NULL DROP TABLE dbo.PhanGiuong;
IF OBJECT_ID(N'dbo.PhieuThuTamUng', N'U') IS NOT NULL DROP TABLE dbo.PhieuThuTamUng;
IF OBJECT_ID(N'dbo.PhieuXuatVien', N'U') IS NOT NULL DROP TABLE dbo.PhieuXuatVien;
IF OBJECT_ID(N'dbo.PhieuNhapVien', N'U') IS NOT NULL DROP TABLE dbo.PhieuNhapVien;
IF OBJECT_ID(N'dbo.NguoiDung', N'U') IS NOT NULL DROP TABLE dbo.NguoiDung;
IF OBJECT_ID(N'dbo.BenhNhan', N'U') IS NOT NULL DROP TABLE dbo.BenhNhan;
IF OBJECT_ID(N'dbo.LoaiDoiTuongThanhToan', N'U') IS NOT NULL DROP TABLE dbo.LoaiDoiTuongThanhToan;
IF OBJECT_ID(N'dbo.Giuong', N'U') IS NOT NULL DROP TABLE dbo.Giuong;
IF OBJECT_ID(N'dbo.Phong', N'U') IS NOT NULL DROP TABLE dbo.Phong;
IF OBJECT_ID(N'dbo.DichVu', N'U') IS NOT NULL DROP TABLE dbo.DichVu;
IF OBJECT_ID(N'dbo.Khoa', N'U') IS NOT NULL DROP TABLE dbo.Khoa;
GO

/* ================= DANH MỤC ================= */

CREATE TABLE dbo.Khoa
(
    MaKhoa      NVARCHAR(20)  NOT NULL CONSTRAINT PK_Khoa PRIMARY KEY,
    TenKhoa     NVARCHAR(100) NOT NULL,
    TruongKhoa  NVARCHAR(20)  NULL,
    SoDienThoai NVARCHAR(20)  NULL,
    MoTa        NVARCHAR(200) NULL,                 -- BỔ SUNG theo mockup
    TrangThai   NVARCHAR(20)  NOT NULL CONSTRAINT DF_Khoa_TrangThai DEFAULT N'HoatDong' -- BỔ SUNG
);
GO

CREATE TABLE dbo.Phong
(
    MaPhong    NVARCHAR(20)  NOT NULL CONSTRAINT PK_Phong PRIMARY KEY,
    MaKhoa     NVARCHAR(20)  NOT NULL,
    TenPhong   NVARCHAR(100) NOT NULL,
    LoaiPhong  NVARCHAR(20)  NULL,
    SoGiuong   INT           NULL,
    TrangThai  NVARCHAR(20)  NOT NULL CONSTRAINT DF_Phong_TrangThai DEFAULT N'HoatDong', -- BỔ SUNG
    CONSTRAINT FK_Phong_Khoa FOREIGN KEY (MaKhoa) REFERENCES dbo.Khoa (MaKhoa)
);
GO

CREATE TABLE dbo.Giuong
(
    MaGiuong  NVARCHAR(20)   NOT NULL CONSTRAINT PK_Giuong PRIMARY KEY,
    MaPhong   NVARCHAR(20)   NOT NULL,
    TenGiuong NVARCHAR(20)   NOT NULL,
    LoaiGiuong NVARCHAR(50)  NULL,
    GiaGiuong DECIMAL(18,2)  NOT NULL CONSTRAINT DF_Giuong_Gia DEFAULT 0,
    TrangThai NVARCHAR(20)   NOT NULL CONSTRAINT DF_Giuong_TrangThai DEFAULT N'Trong',
    CONSTRAINT FK_Giuong_Phong FOREIGN KEY (MaPhong) REFERENCES dbo.Phong (MaPhong)
);
GO

CREATE TABLE dbo.DichVu
(
    MaDichVu        NVARCHAR(20)  NOT NULL CONSTRAINT PK_DichVu PRIMARY KEY,
    TenDichVu       NVARCHAR(100) NOT NULL,
    NhomDichVu      NVARCHAR(50)  NULL,
    DonViTinh       NVARCHAR(20)  NULL,
    DonGia          DECIMAL(18,2) NOT NULL CONSTRAINT DF_DichVu_DonGia DEFAULT 0,
    TrongPhamViBHYT BIT           NOT NULL CONSTRAINT DF_DichVu_BHYT DEFAULT 0,
    DaXoa           BIT           NOT NULL CONSTRAINT DF_DichVu_DaXoa DEFAULT 0 -- BỔ SUNG theo mockup
);
GO

/* ================= TIẾP NHẬN VÀ ĐIỀU TRỊ ================= */

CREATE TABLE dbo.BenhNhan
(
    MaBenhNhan       NVARCHAR(20)  NOT NULL CONSTRAINT PK_BenhNhan PRIMARY KEY,
    HoTen            NVARCHAR(100) NOT NULL,
    NgaySinh         DATE          NULL,
    GioiTinh         NVARCHAR(10)  NULL,
    SoCCCD           NVARCHAR(20)  NULL,
    SoBHYT           NVARCHAR(20)  NULL,
    DiaChi           NVARCHAR(200) NULL,
    NgheNghiep       NVARCHAR(100) NULL,
    DanToc           NVARCHAR(50)  NULL,
    NguoiThanLienHe  NVARCHAR(100) NULL,
    SoDienThoai      NVARCHAR(20)  NULL
);
GO
CREATE UNIQUE INDEX UX_BenhNhan_SoCCCD ON dbo.BenhNhan (SoCCCD) WHERE SoCCCD IS NOT NULL;
GO

CREATE TABLE dbo.LoaiDoiTuongThanhToan
(
    MaLoai    NVARCHAR(20)  NOT NULL CONSTRAINT PK_LoaiDoiTuongThanhToan PRIMARY KEY,
    TenLoai   NVARCHAR(100) NOT NULL,
    TyLeHuong DECIMAL(5,2)  NOT NULL CONSTRAINT DF_LoaiDoiTuong_TyLe DEFAULT 0, -- 0..1
    LaBHYT    BIT           NOT NULL CONSTRAINT DF_LoaiDoiTuong_LaBHYT DEFAULT 0,
    MoTa      NVARCHAR(200) NULL
);
GO

CREATE TABLE dbo.NguoiDung
(
    MaNguoiDung NVARCHAR(20)  NOT NULL CONSTRAINT PK_NguoiDung PRIMARY KEY,
    HoTen       NVARCHAR(100) NOT NULL,
    MaNhanVien  NVARCHAR(20)  NULL,
    KhoaPhong   NVARCHAR(100) NULL,
    ChucDanh    NVARCHAR(50)  NULL,
    DienThoai   NVARCHAR(20)  NULL,
    Email       NVARCHAR(100) NULL, -- BỔ SUNG theo mockup
    TrangThai   NVARCHAR(20)  NOT NULL CONSTRAINT DF_NguoiDung_TrangThai DEFAULT N'HoatDong'
);
GO

CREATE TABLE dbo.PhieuNhapVien
(
    MaPhieuNhap           NVARCHAR(20)  NOT NULL CONSTRAINT PK_PhieuNhapVien PRIMARY KEY,
    MaBenhNhan            NVARCHAR(20)  NOT NULL,
    MaDoiTuongThanhToan   NVARCHAR(20)  NOT NULL,
    NgayNhap              DATETIME2(0)  NOT NULL CONSTRAINT DF_PhieuNhap_Ngay DEFAULT SYSDATETIME(),
    LyDoVaoVien           NVARCHAR(200) NULL,
    ChanDoanSoBo          NVARCHAR(200) NULL,
    TinhTrangLucVao       NVARCHAR(200) NULL,
    SoBenhAn              NVARCHAR(20)  NULL,
    TrangThai             NVARCHAR(20)  NOT NULL CONSTRAINT DF_PhieuNhap_TrangThai DEFAULT N'DaTiepNhan',
    NgayLapPhieu          DATETIME2(0)  NULL CONSTRAINT DF_PhieuNhap_NgayLap DEFAULT SYSDATETIME(), -- BỔ SUNG
    NguoiLap              NVARCHAR(20)  NULL, -- BỔ SUNG
    DaBiXoa               BIT           NOT NULL CONSTRAINT DF_PhieuNhap_DaBiXoa DEFAULT 0, -- BỔ SUNG
    CONSTRAINT FK_PhieuNhap_BenhNhan FOREIGN KEY (MaBenhNhan) REFERENCES dbo.BenhNhan (MaBenhNhan),
    CONSTRAINT FK_PhieuNhap_LoaiDoiTuong FOREIGN KEY (MaDoiTuongThanhToan) REFERENCES dbo.LoaiDoiTuongThanhToan (MaLoai),
    CONSTRAINT FK_PhieuNhap_NguoiDung FOREIGN KEY (NguoiLap) REFERENCES dbo.NguoiDung (MaNguoiDung)
);
GO

CREATE TABLE dbo.PhieuXuatVien
(
    MaPhieuXuat          NVARCHAR(20)  NOT NULL CONSTRAINT PK_PhieuXuatVien PRIMARY KEY,
    NgayXuat             DATETIME2(0)  NOT NULL CONSTRAINT DF_PhieuXuat_Ngay DEFAULT SYSDATETIME(),
    ChanDoanRaVien       NVARCHAR(200) NULL,
    TinhTrangRa          NVARCHAR(200) NULL,
    HinhThucRaVien       NVARCHAR(20)  NOT NULL CONSTRAINT DF_PhieuXuat_HinhThuc DEFAULT N'RaVien',
    GhiChu               NVARCHAR(200) NULL,
    MaBacSiQuyetDinh     NVARCHAR(20)  NULL, -- BỔ SUNG theo mockup
    NgayTaoPhieu         DATETIME2(0)  NULL CONSTRAINT DF_PhieuXuat_NgayTao DEFAULT SYSDATETIME(), -- BỔ SUNG
    DaBiXoa              BIT           NOT NULL CONSTRAINT DF_PhieuXuat_DaBiXoa DEFAULT 0, -- BỔ SUNG
    CONSTRAINT FK_PhieuXuat_BacSi FOREIGN KEY (MaBacSiQuyetDinh) REFERENCES dbo.NguoiDung (MaNguoiDung)
);
GO

CREATE TABLE dbo.BangKeChiPhi
(
    MaBangKe        NVARCHAR(20)  NOT NULL CONSTRAINT PK_BangKeChiPhi PRIMARY KEY,
    NgayLap         DATETIME2(0)  NOT NULL CONSTRAINT DF_BangKe_Ngay DEFAULT SYSDATETIME(),
    TongChiPhi      DECIMAL(18,2) NOT NULL CONSTRAINT DF_BangKe_Tong DEFAULT 0,
    ChiPhiBHYT      DECIMAL(18,2) NOT NULL CONSTRAINT DF_BangKe_BHYT DEFAULT 0,
    ChiPhiBenhNhan  DECIMAL(18,2) NOT NULL CONSTRAINT DF_BangKe_BenhNhan DEFAULT 0,
    TrangThai       NVARCHAR(20)  NOT NULL CONSTRAINT DF_BangKe_TrangThai DEFAULT N'ChuaChot',
    NguoiLap        NVARCHAR(20)  NULL, -- BỔ SUNG theo mockup
    CONSTRAINT FK_BangKe_NguoiDung FOREIGN KEY (NguoiLap) REFERENCES dbo.NguoiDung (MaNguoiDung)
);
GO

CREATE TABLE dbo.DotDieuTri
(
    MaDotDieuTri  NVARCHAR(20) NOT NULL CONSTRAINT PK_DotDieuTri PRIMARY KEY,
    MaBenhNhan    NVARCHAR(20) NOT NULL,
    MaPhieuNhap   NVARCHAR(20) NOT NULL,
    MaPhieuXuat   NVARCHAR(20) NULL,
    MaBangKe      NVARCHAR(20) NULL,
    NgayVao       DATETIME2(0) NOT NULL CONSTRAINT DF_DotDieuTri_NgayVao DEFAULT SYSDATETIME(),
    NgayRa        DATETIME2(0) NULL,
    TrangThai     NVARCHAR(20) NOT NULL CONSTRAINT DF_DotDieuTri_TrangThai DEFAULT N'DangDieuTri',
    CONSTRAINT FK_DotDieuTri_BenhNhan FOREIGN KEY (MaBenhNhan) REFERENCES dbo.BenhNhan (MaBenhNhan),
    CONSTRAINT FK_DotDieuTri_PhieuNhap FOREIGN KEY (MaPhieuNhap) REFERENCES dbo.PhieuNhapVien (MaPhieuNhap),
    CONSTRAINT FK_DotDieuTri_PhieuXuat FOREIGN KEY (MaPhieuXuat) REFERENCES dbo.PhieuXuatVien (MaPhieuXuat),
    CONSTRAINT FK_DotDieuTri_BangKe FOREIGN KEY (MaBangKe) REFERENCES dbo.BangKeChiPhi (MaBangKe)
);
GO
CREATE UNIQUE INDEX UX_DotDieuTri_MaPhieuNhap ON dbo.DotDieuTri (MaPhieuNhap);
CREATE UNIQUE INDEX UX_DotDieuTri_MaPhieuXuat ON dbo.DotDieuTri (MaPhieuXuat) WHERE MaPhieuXuat IS NOT NULL;
CREATE UNIQUE INDEX UX_DotDieuTri_MaBangKe ON dbo.DotDieuTri (MaBangKe) WHERE MaBangKe IS NOT NULL;
GO

CREATE TABLE dbo.PhieuThuTamUng
(
    MaPhieuThu         NVARCHAR(20)  NOT NULL CONSTRAINT PK_PhieuThuTamUng PRIMARY KEY,
    MaDotDieuTri       NVARCHAR(20)  NOT NULL,
    NgayThu            DATETIME2(0)  NOT NULL CONSTRAINT DF_PhieuThu_Ngay DEFAULT SYSDATETIME(),
    SoTien             DECIMAL(18,2) NOT NULL,
    HinhThucThanhToan  NVARCHAR(20)  NULL,
    NguoiThu           NVARCHAR(20)  NULL,
    TrangThai          NVARCHAR(20)  NOT NULL CONSTRAINT DF_PhieuThu_TrangThai DEFAULT N'HieuLuc', -- BỔ SUNG
    CONSTRAINT FK_PhieuThu_DotDieuTri FOREIGN KEY (MaDotDieuTri) REFERENCES dbo.DotDieuTri (MaDotDieuTri),
    CONSTRAINT FK_PhieuThu_NguoiDung FOREIGN KEY (NguoiThu) REFERENCES dbo.NguoiDung (MaNguoiDung),
    CONSTRAINT CK_PhieuThu_SoTien CHECK (SoTien > 0)
);
GO

CREATE TABLE dbo.PhanGiuong
(
    MaPhanGiuong NVARCHAR(20) NOT NULL CONSTRAINT PK_PhanGiuong PRIMARY KEY,
    MaDotDieuTri NVARCHAR(20) NOT NULL,
    MaGiuong     NVARCHAR(20) NOT NULL,
    NgayBatDau   DATETIME2(0) NOT NULL CONSTRAINT DF_PhanGiuong_BatDau DEFAULT SYSDATETIME(),
    NgayKetThuc  DATETIME2(0) NULL,
    CONSTRAINT FK_PhanGiuong_DotDieuTri FOREIGN KEY (MaDotDieuTri) REFERENCES dbo.DotDieuTri (MaDotDieuTri),
    CONSTRAINT FK_PhanGiuong_Giuong FOREIGN KEY (MaGiuong) REFERENCES dbo.Giuong (MaGiuong)
);
GO

CREATE TABLE dbo.ChiTietBangKe
(
    MaChiTiet       NVARCHAR(20)  NOT NULL CONSTRAINT PK_ChiTietBangKe PRIMARY KEY,
    MaBangKe        NVARCHAR(20)  NOT NULL,
    MaDichVu        NVARCHAR(20)  NOT NULL,
    SoLuong         INT           NOT NULL CONSTRAINT DF_ChiTiet_SoLuong DEFAULT 1,
    DonGia          DECIMAL(18,2) NOT NULL,
    ThanhTien       DECIMAL(18,2) NOT NULL,
    TrongPhamViBHYT BIT           NOT NULL CONSTRAINT DF_ChiTiet_BHYT DEFAULT 0,
    CONSTRAINT FK_ChiTiet_BangKe FOREIGN KEY (MaBangKe) REFERENCES dbo.BangKeChiPhi (MaBangKe),
    CONSTRAINT FK_ChiTiet_DichVu FOREIGN KEY (MaDichVu) REFERENCES dbo.DichVu (MaDichVu),
    CONSTRAINT CK_ChiTiet_SoLuong CHECK (SoLuong > 0)
);
GO

CREATE TABLE dbo.HoaDonVienPhi
(
    MaHoaDon         NVARCHAR(20)  NOT NULL CONSTRAINT PK_HoaDonVienPhi PRIMARY KEY,
    MaDotDieuTri     NVARCHAR(20)  NOT NULL,
    NgayLap          DATETIME2(0)  NOT NULL CONSTRAINT DF_HoaDon_Ngay DEFAULT SYSDATETIME(),
    TongChiPhi       DECIMAL(18,2) NOT NULL CONSTRAINT DF_HoaDon_Tong DEFAULT 0,
    TienBHYTTra      DECIMAL(18,2) NOT NULL CONSTRAINT DF_HoaDon_BHYT DEFAULT 0,
    TienBenhNhanTra  DECIMAL(18,2) NOT NULL CONSTRAINT DF_HoaDon_BenhNhan DEFAULT 0,
    TienTamUng       DECIMAL(18,2) NOT NULL CONSTRAINT DF_HoaDon_TamUng DEFAULT 0,
    TienConLai       DECIMAL(18,2) NOT NULL CONSTRAINT DF_HoaDon_ConLai DEFAULT 0,
    TrangThai        NVARCHAR(20)  NOT NULL CONSTRAINT DF_HoaDon_TrangThai DEFAULT N'ChuaThanhToan',
    NguoiLap         NVARCHAR(20)  NULL, -- BỔ SUNG theo mockup
    CONSTRAINT FK_HoaDon_DotDieuTri FOREIGN KEY (MaDotDieuTri) REFERENCES dbo.DotDieuTri (MaDotDieuTri),
    CONSTRAINT FK_HoaDon_NguoiDung FOREIGN KEY (NguoiLap) REFERENCES dbo.NguoiDung (MaNguoiDung)
);
GO
CREATE UNIQUE INDEX UX_HoaDon_DotDieuTri ON dbo.HoaDonVienPhi (MaDotDieuTri) WHERE TrangThai <> N'DaHuy';
GO

/* ================= QUẢN TRỊ VÀ BẢO MẬT ================= */

CREATE TABLE dbo.TaiKhoan
(
    MaTaiKhoan        NVARCHAR(20)  NOT NULL CONSTRAINT PK_TaiKhoan PRIMARY KEY,
    MaNguoiDung       NVARCHAR(20)  NOT NULL,
    TenDangNhap       NVARCHAR(50)  NOT NULL,
    MatKhauHash       NVARCHAR(256) NOT NULL,
    Salt              NVARCHAR(64)  NULL,
    NgayTao           DATETIME2(0)  NOT NULL CONSTRAINT DF_TaiKhoan_NgayTao DEFAULT SYSDATETIME(),
    LanDangNhapCuoi   DATETIME2(0)  NULL,
    TrangThai         NVARCHAR(20)  NOT NULL CONSTRAINT DF_TaiKhoan_TrangThai DEFAULT N'HoatDong',
    DoiMatKhauLanDau  BIT           NOT NULL CONSTRAINT DF_TaiKhoan_DoiMK DEFAULT 0, -- BỔ SUNG theo mockup
    CONSTRAINT FK_TaiKhoan_NguoiDung FOREIGN KEY (MaNguoiDung) REFERENCES dbo.NguoiDung (MaNguoiDung),
    CONSTRAINT UQ_TaiKhoan_NguoiDung UNIQUE (MaNguoiDung),
    CONSTRAINT UQ_TaiKhoan_TenDangNhap UNIQUE (TenDangNhap)
);
GO

CREATE TABLE dbo.VaiTro
(
    MaVaiTro NVARCHAR(20)  NOT NULL CONSTRAINT PK_VaiTro PRIMARY KEY,
    TenVaiTro NVARCHAR(50) NOT NULL,
    MoTa     NVARCHAR(200) NULL
);
GO

CREATE TABLE dbo.Quyen
(
    MaQuyen    NVARCHAR(20)  NOT NULL CONSTRAINT PK_Quyen PRIMARY KEY,
    TenQuyen   NVARCHAR(100) NOT NULL,
    MaChucNang NVARCHAR(50)  NOT NULL,
    HanhDong   NVARCHAR(20)  NOT NULL
);
GO

CREATE TABLE dbo.NguoiDungVaiTro
(
    MaNguoiDung NVARCHAR(20) NOT NULL,
    MaVaiTro    NVARCHAR(20) NOT NULL,
    CONSTRAINT PK_NguoiDungVaiTro PRIMARY KEY (MaNguoiDung, MaVaiTro),
    CONSTRAINT FK_NDVT_NguoiDung FOREIGN KEY (MaNguoiDung) REFERENCES dbo.NguoiDung (MaNguoiDung),
    CONSTRAINT FK_NDVT_VaiTro FOREIGN KEY (MaVaiTro) REFERENCES dbo.VaiTro (MaVaiTro)
);
GO

CREATE TABLE dbo.VaiTroQuyen
(
    MaVaiTro NVARCHAR(20) NOT NULL,
    MaQuyen  NVARCHAR(20) NOT NULL,
    CONSTRAINT PK_VaiTroQuyen PRIMARY KEY (MaVaiTro, MaQuyen),
    CONSTRAINT FK_VTQ_VaiTro FOREIGN KEY (MaVaiTro) REFERENCES dbo.VaiTro (MaVaiTro),
    CONSTRAINT FK_VTQ_Quyen FOREIGN KEY (MaQuyen) REFERENCES dbo.Quyen (MaQuyen)
);
GO

CREATE TABLE dbo.NhatKyHoatDong
(
    MaNhatKy        BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_NhatKyHoatDong PRIMARY KEY,
    MaNguoiDung     NVARCHAR(20)  NOT NULL,
    ThoiDiem        DATETIME2(0)  NOT NULL CONSTRAINT DF_NhatKy_ThoiDiem DEFAULT SYSDATETIME(),
    LoaiThaoTac     NVARCHAR(50)  NULL,
    DoiTuongTacDong NVARCHAR(100) NULL,
    GiaTriTruoc     NVARCHAR(MAX) NULL,
    GiaTriSau       NVARCHAR(MAX) NULL,
    DiaChiIP        NVARCHAR(45)  NULL,
    CONSTRAINT FK_NhatKy_NguoiDung FOREIGN KEY (MaNguoiDung) REFERENCES dbo.NguoiDung (MaNguoiDung)
);
GO
CREATE INDEX IX_NhatKy_ThoiDiem ON dbo.NhatKyHoatDong (ThoiDiem DESC);
CREATE INDEX IX_NhatKy_NguoiDung ON dbo.NhatKyHoatDong (MaNguoiDung);
GO

PRINT N'Đã tạo xong cơ sở dữ liệu QuanLyVienPhi.';
GO
