/* ============================================================
   02_seed_data.sql
   Dữ liệu mẫu cho hệ thống Quản lý bệnh nhân.
   - Tài khoản mặc định: admin / tiepnhan / bacsi / thungan / banql
   - Mật khẩu chung    : Abc@123  (PBKDF2-SHA256, 100.000 vòng)
   ============================================================ */

USE QuanLyVienPhi;
GO

/* ================= DANH MỤC ================= */
INSERT INTO dbo.Khoa (MaKhoa, TenKhoa, TruongKhoa, SoDienThoai, MoTa, TrangThai) VALUES
(N'K01', N'Khoa Nội tổng quát', N'ND03', N'02838111111', N'Điều trị nội trú các bệnh nội khoa', N'HoatDong'),
(N'K02', N'Khoa Ngoại khoa',     N'ND03', N'02838111112', N'Phẫu thuật và điều trị ngoại khoa', N'HoatDong'),
(N'K03', N'Khoa Sản phụ khoa',   N'ND03', N'02838111113', N'Chăm sóc sản phụ và thai nhi',      N'HoatDong'),
(N'K04', N'Khoa Nhi',            N'ND03', N'02838111114', N'Điều trị bệnh nhi',                  N'HoatDong'),
(N'K05', N'Khoa Tim mạch',       N'ND03', N'02838111115', N'Chẩn đoán và điều trị tim mạch',     N'HoatDong');

INSERT INTO dbo.Phong (MaPhong, MaKhoa, TenPhong, LoaiPhong, SoGiuong, TrangThai) VALUES
(N'P01', N'K01', N'Phòng 101', N'Thuong',  4, N'HoatDong'),
(N'P02', N'K01', N'Phòng 102', N'DichVu',  2, N'HoatDong'),
(N'P03', N'K02', N'Phòng 201', N'Thuong',  4, N'HoatDong'),
(N'P04', N'K03', N'Phòng 301', N'DichVu',  2, N'HoatDong'),
(N'P05', N'K04', N'Phòng 401', N'Thuong',  6, N'HoatDong'),
(N'P06', N'K05', N'Phòng 501', N'DichVu',  2, N'HoatDong');

INSERT INTO dbo.Giuong (MaGiuong, MaPhong, TenGiuong, LoaiGiuong, GiaGiuong, TrangThai) VALUES
(N'G01', N'P01', N'Giường 1', N'Thường', 150000, N'DangSuDung'),
(N'G02', N'P01', N'Giường 2', N'Thường', 150000, N'Trong'),
(N'G03', N'P01', N'Giường 3', N'Thường', 150000, N'Trong'),
(N'G04', N'P01', N'Giường 4', N'Thường', 150000, N'Trong'),
(N'G05', N'P02', N'Giường 1', N'Dịch vụ', 350000, N'Trong'),
(N'G06', N'P02', N'Giường 2', N'Dịch vụ', 350000, N'Trong'),
(N'G07', N'P03', N'Giường 1', N'Thường', 150000, N'Trong'),
(N'G08', N'P03', N'Giường 2', N'Thường', 150000, N'Trong'),
(N'G09', N'P04', N'Giường 1', N'Dịch vụ', 400000, N'Trong'),
(N'G10', N'P05', N'Giường 1', N'Thường', 120000, N'Trong'),
(N'G11', N'P05', N'Giường 2', N'Thường', 120000, N'Trong'),
(N'G12', N'P06', N'Giường 1', N'Dịch vụ', 450000, N'Trong');

INSERT INTO dbo.DichVu (MaDichVu, TenDichVu, NhomDichVu, DonViTinh, DonGia, TrongPhamViBHYT, DaXoa) VALUES
(N'DV01', N'Khám bệnh',              N'Khám bệnh',  N'Lần',  50000,  1, 0),
(N'DV02', N'Xét nghiệm công thức máu', N'Xét nghiệm', N'Lần', 120000, 1, 0),
(N'DV03', N'Chụp X-quang phổi',       N'Chẩn đoán hình ảnh', N'Lần', 200000, 1, 0),
(N'DV04', N'Siêu âm ổ bụng',         N'Chẩn đoán hình ảnh', N'Lần', 300000, 1, 0),
(N'DV05', N'Thuốc kháng sinh',       N'Thuốc',      N'Liều', 80000,  1, 0),
(N'DV06', N'Phẫu thuật nội soi',     N'Thủ thuật',  N'Ca',   2000000, 1, 0),
(N'DV07', N'Dịch vụ chăm sóc đặc biệt', N'Chăm sóc', N'Ngày', 100000, 0, 0),
(N'DV08', N'Vật tư y tế tiêu hao',   N'Vật tư',     N'Bộ',   60000,  0, 0),
(N'DV09', N'Điện tim',               N'Chẩn đoán hình ảnh', N'Lần', 90000, 1, 0),
(N'DV10', N'Xét nghiệm đường huyết', N'Xét nghiệm', N'Lần',  70000,  1, 0),
(N'DV11', N'Tiền giường thường',     N'Giường',     N'Ngày', 150000, 1, 0),
(N'DV12', N'Tiền giường dịch vụ',    N'Giường',     N'Ngày', 350000, 1, 0);

INSERT INTO dbo.LoaiDoiTuongThanhToan (MaLoai, TenLoai, TyLeHuong, LaBHYT, MoTa) VALUES
(N'L01', N'BHYT đúng tuyến',    1.00, 1, N'Hưởng 100% chi phí trong phạm vi BHYT'),
(N'L02', N'BHYT trái tuyến',    0.80, 1, N'Hưởng 80% chi phí trong phạm vi BHYT'),
(N'L03', N'BHYT chuyển tuyến',  0.95, 1, N'Hưởng 95% chi phí trong phạm vi BHYT'),
(N'L04', N'Viện phí / dịch vụ', 0.00, 0, N'Bệnh nhân tự chi trả toàn bộ'),
(N'L05', N'Cấp cứu',            1.00, 1, N'Ưu tiên cấp cứu, hưởng 100%');

/* ================= NGƯỜI DÙNG VÀ TÀI KHOẢN ================= */
INSERT INTO dbo.NguoiDung (MaNguoiDung, HoTen, MaNhanVien, KhoaPhong, ChucDanh, DienThoai, Email, TrangThai) VALUES
(N'ND00', N'Hệ thống',              N'NV00', N'Phòng kỹ thuật',  N'Tiến trình hệ thống', N'', N'system@benhvien.vn', N'HoatDong'),
(N'ND01', N'Nguyễn Văn An',         N'NV01', N'Phòng kỹ thuật',  N'Quản trị viên',       N'0901000001', N'admin@benhvien.vn', N'HoatDong'),
(N'ND02', N'Trần Thị Bích',         N'NV02', N'Khoa Nội tổng quát', N'Nhân viên tiếp nhận', N'0901000002', N'tiepnhan@benhvien.vn', N'HoatDong'),
(N'ND03', N'Lê Văn Cường',          N'NV03', N'Khoa Nội tổng quát', N'Bác sĩ điều trị', N'0901000003', N'bacsi@benhvien.vn', N'HoatDong'),
(N'ND04', N'Phạm Thị Dung',         N'NV04', N'Phòng tài chính', N'Thu ngân',            N'0901000004', N'thungan@benhvien.vn', N'HoatDong'),
(N'ND05', N'Hoàng Văn Em',          N'NV05', N'Ban quản lý',     N'Ban quản lý',         N'0901000005', N'banql@benhvien.vn', N'HoatDong');

/* Mật khẩu Abc@123 */
INSERT INTO dbo.TaiKhoan (MaTaiKhoan, MaNguoiDung, TenDangNhap, MatKhauHash, Salt, NgayTao, TrangThai, DoiMatKhauLanDau) VALUES
(N'TK01', N'ND01', N'admin',    N'P8DCJz551XARo4fxNMSK/byLrnMjTd5RpwMTSxY/WZE=', N'AcUQAZFpVuwaZozX2Xmk+g==', SYSDATETIME(), N'HoatDong', 0),
(N'TK02', N'ND02', N'tiepnhan', N'OtPFwbVjwMuP2+4mVUDR02graKSXeILVs3raPz6oGS4=', N'lIdzmK7o/KKhMzkdw9HIyg==', SYSDATETIME(), N'HoatDong', 0),
(N'TK03', N'ND03', N'bacsi',    N'LTr99QOQPTpTkcBiuD/Wpvjph29DGKcJMTnw/Kdgh4A=', N'/IceiLWsarFB3gQ1lLzkVw==', SYSDATETIME(), N'HoatDong', 0),
(N'TK04', N'ND04', N'thungan',  N'g19d9GPsqT9bUG36vUIMY46hrZSCn4Aw4IonMaxeLPA=', N'aOKRogjfTFxztALddXl1jQ==', SYSDATETIME(), N'HoatDong', 0),
(N'TK05', N'ND05', N'banql',    N'Wid8ZWYYZfc1tmzBo91ORt3+FVwCGJuzzL6bv7wz27Y=', N'Nel5SAPyZ1OYnV460aVFcg==', SYSDATETIME(), N'HoatDong', 0);

/* ================= VAI TRÒ VÀ QUYỀN ================= */
INSERT INTO dbo.VaiTro (MaVaiTro, TenVaiTro, MoTa) VALUES
(N'VT01', N'Nhân viên tiếp nhận', N'Tiếp nhận bệnh nhân, lập phiếu nhập viện, thu tạm ứng'),
(N'VT02', N'Bác sĩ',              N'Chỉ định nhập viện, lập phiếu xuất viện'),
(N'VT03', N'Thu ngân',            N'Thu tạm ứng, lập hoá đơn viện phí'),
(N'VT04', N'Ban quản lý',         N'Xem báo cáo và dữ liệu tổng hợp'),
(N'VT05', N'Quản trị viên',       N'Quản trị người dùng, phân quyền và danh mục');

DECLARE @modules TABLE (MaChucNang NVARCHAR(50), TenChucNang NVARCHAR(100));
INSERT INTO @modules (MaChucNang, TenChucNang) VALUES
(N'BENH_NHAN',      N'Quản lý bệnh nhân'),
(N'PHIEU_NHAP',     N'Quản lý phiếu nhập viện'),
(N'PHIEU_XUAT',     N'Quản lý phiếu xuất viện'),
(N'TAM_UNG',        N'Quản lý phiếu thu tạm ứng'),
(N'BANG_KE',        N'Quản lý bảng kê chi phí'),
(N'HOA_DON',        N'Quản lý hoá đơn viện phí'),
(N'BAO_CAO',        N'Lập báo cáo thống kê'),
(N'NGUOI_DUNG',     N'Quản lý người dùng'),
(N'PHAN_QUYEN',     N'Phân quyền người dùng'),
(N'NHAT_KY',        N'Theo dõi nhật ký hoạt động'),
(N'DICH_VU',        N'Quản lý dịch vụ'),
(N'GIUONG',         N'Quản lý giường'),
(N'PHONG',          N'Quản lý phòng'),
(N'KHOA',           N'Quản lý khoa'),
(N'LOAI_DOI_TUONG', N'Quản lý loại đối tượng thanh toán');

DECLARE @actions TABLE (HanhDong NVARCHAR(20));
INSERT INTO @actions (HanhDong) VALUES (N'Xem'), (N'Them'), (N'Sua'), (N'Xoa'), (N'Duyet'), (N'In');

INSERT INTO dbo.Quyen (MaQuyen, TenQuyen, MaChucNang, HanhDong)
SELECT N'Q' + RIGHT(N'000' + CAST(ROW_NUMBER() OVER (ORDER BY m.MaChucNang, a.HanhDong) AS NVARCHAR(3)), 3),
       a.HanhDong + N' ' + m.TenChucNang,
       m.MaChucNang,
       a.HanhDong
FROM @modules m CROSS JOIN @actions a;

/* Quản trị viên: toàn bộ quyền */
INSERT INTO dbo.NguoiDungVaiTro (MaNguoiDung, MaVaiTro) VALUES (N'ND01', N'VT05');
INSERT INTO dbo.VaiTroQuyen (MaVaiTro, MaQuyen)
SELECT N'VT05', MaQuyen FROM dbo.Quyen;

/* Nhân viên tiếp nhận */
INSERT INTO dbo.NguoiDungVaiTro (MaNguoiDung, MaVaiTro) VALUES (N'ND02', N'VT01');
INSERT INTO dbo.VaiTroQuyen (MaVaiTro, MaQuyen)
SELECT N'VT01', MaQuyen FROM dbo.Quyen
WHERE MaChucNang = N'BENH_NHAN'
   OR (MaChucNang = N'PHIEU_NHAP' AND HanhDong IN (N'Xem', N'Them', N'Sua'))
   OR MaChucNang = N'TAM_UNG'
   OR (MaChucNang IN (N'BANG_KE', N'GIUONG', N'PHONG', N'KHOA', N'DICH_VU', N'LOAI_DOI_TUONG') AND HanhDong = N'Xem');

/* Bác sĩ */
INSERT INTO dbo.NguoiDungVaiTro (MaNguoiDung, MaVaiTro) VALUES (N'ND03', N'VT02');
INSERT INTO dbo.VaiTroQuyen (MaVaiTro, MaQuyen)
SELECT N'VT02', MaQuyen FROM dbo.Quyen
WHERE (MaChucNang = N'BENH_NHAN' AND HanhDong = N'Xem')
   OR (MaChucNang = N'PHIEU_NHAP' AND HanhDong = N'Xem')
   OR (MaChucNang = N'PHIEU_XUAT' AND HanhDong IN (N'Xem', N'Them', N'Sua'))
   OR (MaChucNang = N'BANG_KE' AND HanhDong IN (N'Xem', N'Sua'))
   OR (MaChucNang = N'GIUONG' AND HanhDong = N'Xem')
   OR (MaChucNang = N'KHOA' AND HanhDong = N'Xem')
   OR (MaChucNang = N'DICH_VU' AND HanhDong = N'Xem');

/* Thu ngân */
INSERT INTO dbo.NguoiDungVaiTro (MaNguoiDung, MaVaiTro) VALUES (N'ND04', N'VT03');
INSERT INTO dbo.VaiTroQuyen (MaVaiTro, MaQuyen)
SELECT N'VT03', MaQuyen FROM dbo.Quyen
WHERE MaChucNang IN (N'TAM_UNG', N'HOA_DON')
   OR (MaChucNang = N'BANG_KE' AND HanhDong = N'Xem')
   OR (MaChucNang = N'BAO_CAO' AND HanhDong IN (N'Xem', N'In'))
   OR (MaChucNang = N'BENH_NHAN' AND HanhDong = N'Xem');

/* Ban quản lý */
INSERT INTO dbo.NguoiDungVaiTro (MaNguoiDung, MaVaiTro) VALUES (N'ND05', N'VT04');
INSERT INTO dbo.VaiTroQuyen (MaVaiTro, MaQuyen)
SELECT N'VT04', MaQuyen FROM dbo.Quyen
WHERE MaChucNang = N'BAO_CAO'
   OR (MaChucNang IN (N'BENH_NHAN', N'PHIEU_NHAP', N'PHIEU_XUAT', N'BANG_KE', N'HOA_DON', N'TAM_UNG', N'NGUOI_DUNG', N'NHAT_KY') AND HanhDong = N'Xem');

/* ================= BỆNH NHÂN ================= */
INSERT INTO dbo.BenhNhan (MaBenhNhan, HoTen, NgaySinh, GioiTinh, SoCCCD, SoBHYT, DiaChi, NgheNghiep, DanToc, NguoiThanLienHe, SoDienThoai) VALUES
(N'BN0001', N'Nguyễn Thị Mai',   '1985-03-12', N'Nữ',  N'079185001234', N'HC4010123456789', N'12 Lê Lợi, Quận 1, TP.HCM',      N'Nhân viên văn phòng', N'Kinh', N'Nguyễn Văn Hùng', N'0912345678'),
(N'BN0002', N'Trần Quốc Bảo',    '1978-07-25', N'Nam', N'079178005678', N'HC4010987654321', N'45 Nguyễn Trãi, Quận 5, TP.HCM', N'Kỹ sư xây dựng',      N'Kinh', N'Trần Thị Lan',    N'0923456789'),
(N'BN0003', N'Lê Thị Hồng',      '1992-11-02', N'Nữ',  N'079192009876', NULL,               N'78 Cách Mạng Tháng 8, Quận 3',  N'Giáo viên',           N'Kinh', N'Lê Văn Tâm',      N'0934567890'),
(N'BN0004', N'Phạm Minh Tuấn',   '2015-05-18', N'Nam', N'079215003456', N'HC4010555666777', N'23 Điện Biên Phủ, Quận Bình Thạnh', N'Học sinh',      N'Kinh', N'Phạm Thị Nga',    N'0945678901'),
(N'BN0005', N'Võ Thị Kim Ngân',  '1960-01-30', N'Nữ',  N'079160007890', N'HC4010333444555', N'90 Hai Bà Trưng, Quận 1, TP.HCM', N'Hưu trí',       N'Kinh', N'Võ Văn Nam',      N'0956789012');

/* ================= DỮ LIỆU NGHIỆP VỤ MẪU ================= */

/* --- Đợt 1: bệnh nhân BN0001 đang điều trị --- */
INSERT INTO dbo.PhieuNhapVien (MaPhieuNhap, MaBenhNhan, MaDoiTuongThanhToan, NgayNhap, LyDoVaoVien, ChanDoanSoBo, TinhTrangLucVao, SoBenhAn, TrangThai, NgayLapPhieu, NguoiLap, DaBiXoa)
VALUES (N'PN2401010001', N'BN0001', N'L01', '2026-12-01 08:30', N'Đau bụng, sốt cao', N'Viêm dạ dày cấp', N'Tỉnh táo, sốt 38.5 độ', N'BA0001', N'DaTiepNhan', '2026-12-01 08:35', N'ND02', 0);

INSERT INTO dbo.BangKeChiPhi (MaBangKe, NgayLap, TongChiPhi, ChiPhiBHYT, ChiPhiBenhNhan, TrangThai, NguoiLap)
VALUES (N'BK2401010001', '2026-12-01 09:00', 170000, 170000, 0, N'ChuaChot', N'ND02');

INSERT INTO dbo.DotDieuTri (MaDotDieuTri, MaBenhNhan, MaPhieuNhap, MaPhieuXuat, MaBangKe, NgayVao, NgayRa, TrangThai)
VALUES (N'DDT2401010001', N'BN0001', N'PN2401010001', NULL, N'BK2401010001', '2026-12-01 08:30', NULL, N'DangDieuTri');

INSERT INTO dbo.ChiTietBangKe (MaChiTiet, MaBangKe, MaDichVu, SoLuong, DonGia, ThanhTien, TrongPhamViBHYT) VALUES
(N'CT2401010001', N'BK2401010001', N'DV01', 1, 50000, 50000, 1),
(N'CT2401010002', N'BK2401010001', N'DV02', 1, 120000, 120000, 1);

INSERT INTO dbo.PhanGiuong (MaPhanGiuong, MaDotDieuTri, MaGiuong, NgayBatDau, NgayKetThuc)
VALUES (N'PG2401010001', N'DDT2401010001', N'G01', '2026-12-01 08:45', NULL);

INSERT INTO dbo.PhieuThuTamUng (MaPhieuThu, MaDotDieuTri, NgayThu, SoTien, HinhThucThanhToan, NguoiThu, TrangThai)
VALUES (N'PT2401010001', N'DDT2401010001', '2026-12-01 09:10', 2000000, N'Tiền mặt', N'ND04', N'HieuLuc');

/* --- Đợt 2: bệnh nhân BN0002 đã xuất viện và thanh toán --- */
INSERT INTO dbo.PhieuNhapVien (MaPhieuNhap, MaBenhNhan, MaDoiTuongThanhToan, NgayNhap, LyDoVaoVien, ChanDoanSoBo, TinhTrangLucVao, SoBenhAn, TrangThai, NgayLapPhieu, NguoiLap, DaBiXoa)
VALUES (N'PN2401050001', N'BN0002', N'L02', '2026-12-05 10:00', N'Đau ngực, khó thở', N'Theo dõi nhồi máu cơ tim', N'Đau ngực, huyết áp cao', N'BA0002', N'DaTiepNhan', '2026-12-05 10:05', N'ND02', 0);

INSERT INTO dbo.BangKeChiPhi (MaBangKe, NgayLap, TongChiPhi, ChiPhiBHYT, ChiPhiBenhNhan, TrangThai, NguoiLap)
VALUES (N'BK2401050001', '2026-12-07 14:00', 470000, 470000, 0, N'DaChot', N'ND04');

INSERT INTO dbo.PhieuXuatVien (MaPhieuXuat, NgayXuat, ChanDoanRaVien, TinhTrangRa, HinhThucRaVien, GhiChu, MaBacSiQuyetDinh, NgayTaoPhieu, DaBiXoa)
VALUES (N'PX2401070001', '2026-12-07 15:30', N'Ổn định, hết đau ngực', N'Tỉnh táo, sinh hiệu ổn', N'RaVien', N'Tái khám sau 2 tuần', N'ND03', '2026-12-07 14:30', 0);

INSERT INTO dbo.DotDieuTri (MaDotDieuTri, MaBenhNhan, MaPhieuNhap, MaPhieuXuat, MaBangKe, NgayVao, NgayRa, TrangThai)
VALUES (N'DDT2401050001', N'BN0002', N'PN2401050001', N'PX2401070001', N'BK2401050001', '2026-12-05 10:00', '2026-12-07 15:30', N'DaRaVien');

INSERT INTO dbo.ChiTietBangKe (MaChiTiet, MaBangKe, MaDichVu, SoLuong, DonGia, ThanhTien, TrongPhamViBHYT) VALUES
(N'CT2401050001', N'BK2401050001', N'DV01', 1, 50000,  50000,  1),
(N'CT2401050002', N'BK2401050001', N'DV02', 1, 120000, 120000, 1),
(N'CT2401050003', N'BK2401050001', N'DV04', 1, 300000, 300000, 1);

INSERT INTO dbo.PhanGiuong (MaPhanGiuong, MaDotDieuTri, MaGiuong, NgayBatDau, NgayKetThuc)
VALUES (N'PG2401050001', N'DDT2401050001', N'G07', '2026-12-05 10:30', '2026-12-07 15:30');

INSERT INTO dbo.PhieuThuTamUng (MaPhieuThu, MaDotDieuTri, NgayThu, SoTien, HinhThucThanhToan, NguoiThu, TrangThai)
VALUES (N'PT2401050001', N'DDT2401050001', '2026-12-05 10:20', 50000, N'Tiền mặt', N'ND04', N'HieuLuc');

INSERT INTO dbo.HoaDonVienPhi (MaHoaDon, MaDotDieuTri, NgayLap, TongChiPhi, TienBHYTTra, TienBenhNhanTra, TienTamUng, TienConLai, TrangThai, NguoiLap)
VALUES (N'HD2401070001', N'DDT2401050001', '2026-12-07 15:00', 470000, 376000, 94000, 50000, 44000, N'DaThanhToan', N'ND04');

/* --- Đợt 3: bệnh nhân BN0003 đang điều trị, chưa có bảng kê --- */
INSERT INTO dbo.PhieuNhapVien (MaPhieuNhap, MaBenhNhan, MaDoiTuongThanhToan, NgayNhap, LyDoVaoVien, ChanDoanSoBo, TinhTrangLucVao, SoBenhAn, TrangThai, NgayLapPhieu, NguoiLap, DaBiXoa)
VALUES (N'PN2401080001', N'BN0003', N'L04', '2026-12-08 07:15', N'Mệt mỏi, chóng mặt', N'Thiếu máu nhẹ', N'Tỉnh táo, da xanh', N'BA0003', N'DaTiepNhan', '2026-12-08 07:20', N'ND02', 0);

INSERT INTO dbo.DotDieuTri (MaDotDieuTri, MaBenhNhan, MaPhieuNhap, MaPhieuXuat, MaBangKe, NgayVao, NgayRa, TrangThai)
VALUES (N'DDT2401080001', N'BN0003', N'PN2401080001', NULL, NULL, '2026-12-08 07:15', NULL, N'DangDieuTri');

INSERT INTO dbo.PhanGiuong (MaPhanGiuong, MaDotDieuTri, MaGiuong, NgayBatDau, NgayKetThuc)
VALUES (N'PG2401080001', N'DDT2401080001', N'G02', '2026-12-08 07:30', NULL);

UPDATE dbo.Giuong SET TrangThai = N'DangSuDung' WHERE MaGiuong = N'G02';

/* ================= NHẬT KÝ MẪU ================= */
INSERT INTO dbo.NhatKyHoatDong (MaNguoiDung, ThoiDiem, LoaiThaoTac, DoiTuongTacDong, GiaTriTruoc, GiaTriSau, DiaChiIP) VALUES
(N'ND01', '2026-12-08 07:00:00', N'DangNhap', N'TaiKhoan: admin', NULL, N'Đăng nhập thành công', N'127.0.0.1'),
(N'ND02', '2026-12-08 07:10:00', N'ThemBenhNhan', N'BenhNhan: BN0003', NULL, N'Thêm bệnh nhân Lê Thị Hồng', N'127.0.0.1'),
(N'ND04', '2026-12-07 15:00:00', N'ThanhToan', N'HoaDon: HD2401070001', N'ChuaThanhToan', N'DaThanhToan', N'127.0.0.1');

PRINT N'Đã nạp dữ liệu mẫu.';
GO
