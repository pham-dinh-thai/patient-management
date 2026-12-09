# 8. Biểu đồ lớp (Class Diagram)

Hai biểu đồ dưới đây được vẽ bằng **PlantUML**, dựa trên danh sách đối tượng ở
[mục 4](04-doi-tuong-du-lieu.md) và tiến trình nghiệp vụ ở
[mục 2](02-tien-trinh-nghiep-vu.md). Bản vẽ tay/UMLet tương ứng nằm cạnh mã nguồn
(`BieuDoLopPhanTich.uxf`, `BieuDoLopThietKe.uxf`). Bản `.uxf` của biểu đồ thiết kế là
bản được chỉnh gần nhất và đã bổ sung **Đợt điều trị** cùng **Chi tiết bảng kê chi phí**;
bản `.uxf` của biểu đồ phân tích là bản nháp ban đầu, còn bản PlantUML mới là bản đã
đồng bộ theo cấu trúc đó.

| Biểu đồ | Mục đích | PlantUML | Ảnh | UMLet |
|---|---|---|---|---|
| Lớp phân tích | Mô hình khái niệm: thực thể + thuộc tính + phương thức nghiệp vụ, chưa gắn kiểu dữ liệu | [`phan_tich/lop-phan-tich.puml`](../diagrams/classes/phan_tich/lop-phan-tich.puml) | [`phan_tich/lop-phan-tich.png`](../diagrams/classes/phan_tich/lop-phan-tich.png) | [`phan_tich/BieuDoLopPhanTich.uxf`](../diagrams/classes/phan_tich/BieuDoLopPhanTich.uxf) |
| Lớp thiết kế | Chi tiết hoá cho C#/SQL Server: kiểu dữ liệu, tham số/kiểu trả về, lớp `TaiKhoan`, enum | [`thiet_ke/lop-thiet-ke.puml`](../diagrams/classes/thiet_ke/lop-thiet-ke.puml) | [`thiet_ke/lop-thiet-ke.png`](../diagrams/classes/thiet_ke/lop-thiet-ke.png) | [`thiet_ke/BieuDoLopThietKe.uxf`](../diagrams/classes/thiet_ke/BieuDoLopThietKe.uxf) |

## 8.1. Biểu đồ lớp phân tích

![Biểu đồ lớp phân tích](../diagrams/classes/phan_tich/lop-phan-tich.png)

Đặc điểm:

- Xuất phát từ 15 đối tượng nghiệp vụ trong `datbaitoan.md` (1.2.3).
- Chỉ giữ **thuộc tính khái niệm** và **phương thức nghiệp vụ**, chưa gắn kiểu dữ liệu
  và chưa ghi tham số/kiểu trả về chi tiết.
- Thể hiện bội số (multiplicity) và tên quan hệ giữa các lớp.
- **Người thân** được thể hiện bằng hai thuộc tính `nguoiThanLienHe` và `soDienThoai`
  trên lớp **Bệnh nhân** (không tách thành lớp riêng).
- Ba lớp chi tiết hoá/liên kết cần cho nghiệp vụ:
  - **Đợt điều trị** (đã có trong danh sách 1.2.3): gom một lần nằm viện (ngày vào, ngày ra)
    và liên kết phiếu nhập viện, phiếu xuất viện, bảng kê chi phí, hóa đơn viện phí.
  - **Chi tiết bảng kê**: mỗi dòng dịch vụ trong bảng kê chi phí.
  - **Phân giường** (lớp liên kết): lưu lịch sử phân giường để phục vụ chuyển khoa/chuyển giường.

Các quan hệ chính:

- `Bệnh nhân 1 — 0..* Đợt điều trị`
- `Đợt điều trị 1 — 1 Phiếu nhập viện` (đợt bắt đầu bằng phiếu nhập viện)
- `Đợt điều trị 1 — 0..1 Phiếu xuất viện`
- `Đợt điều trị 1 — 0..* Phiếu thu tạm ứng`
- `Đợt điều trị 1 — 0..1 Bảng kê chi phí` ; `Bảng kê chi phí 1 *-- 1..* Chi tiết bảng kê`
- `Đợt điều trị 1 — 0..1 Hóa đơn viện phí`
- `Phiếu nhập viện 0..* — 1 Loại đối tượng thanh toán`
- `Chi tiết bảng kê 0..* — 1 Dịch vụ`
- `Khoa 1 — 1..* Phòng` ; `Phòng 1 — 1..* Giường`
- `Đợt điều trị 0..* — 0..* Giường` (kèm lớp liên kết `Phân giường`)
- `Người dùng 0..* — 0..* Vai trò` ; `Vai trò 0..* — 0..* Quyền`
- `Người dùng 1 — 0..* Nhật ký hoạt động`

**Trạng thái đợt điều trị (`TrangThaiDotDieuTri`):**

- `DangDieuTri` — tạo tự động khi lưu phiếu nhập viện.
- `DaRaVien` — chỉ do **Kết thúc đợt điều trị** chuyển, sau khi đã có phiếu xuất viện và
  chứng từ tài chính (nếu có) đã hoàn tất.
- `DaDong` — khi huỷ phiếu nhập viện (đợt không phát sinh điều trị).

Chỉ `Kết thúc đợt điều trị` được đóng đợt; lập phiếu xuất viện chỉ ghi nhận thông tin xuất
viện và giữ nguyên trạng thái `DangDieuTri`.

## 8.2. Biểu đồ lớp thiết kế

![Biểu đồ lớp thiết kế](../diagrams/classes/thiet_ke/lop-thiet-ke.png)

Bổ sung/hoàn thiện so với biểu đồ phân tích:

1. **Đợt điều trị (`DotDieuTri`)** — lớp trung tâm của một lần nằm viện:
   - `MaDotDieuTri`, `MaBenhNhan`, `MaPhieuNhap`, `MaPhieuXuat`, `MaBangKe`,
     `NgayVao`, `NgayRa`, `TrangThai`.
   - Phương thức: `MoDotDieuTri()`, `DongDotDieuTri()`, `LayThongTinDotDieuTri()`.
   - `TrangThai` dùng enum `TrangThaiDotDieuTri` (`DangDieuTri`, `DaRaVien`, `DaDong`);
     chỉ `DongDotDieuTri()` chuyển `DangDieuTri` → `DaRaVien`.
   - Các phiếu/bảng kê/hóa đơn trỏ về đợt thay vì trỏ trực tiếp vào phiếu nhập viện.
2. **Lớp `TaiKhoan` (Account)** — tách khỏi `NguoiDung`, quan hệ `1 — 1`:
   - `TenDangNhap`, `MatKhauHash`, `Salt`, `NgayTao`, `LanDangNhapCuoi`, `TrangThai`.
   - Phương thức: `DangNhap`, `DangXuat`, `DoiMatKhau`, `KhoaTaiKhoan`, `MoKhoaTaiKhoan`.
   - Chỉ lưu **mật khẩu đã băm**, không lưu mật khẩu thô.
3. **Chi tiết bảng kê (`ChiTietBangKe`)** — mỗi dòng hàng/dịch vụ trong bảng kê:
   `MaChiTiet`, `MaBangKe`, `MaDichVu`, `SoLuong`, `DonGia`, `ThanhTien`,
   `TrongPhamViBHYT`, phương thức `TinhThanhTien()`.
4. **Kiểu dữ liệu C#** cho toàn bộ thuộc tính (`string`, `int`, `decimal`, `DateTime`, `DateTime?`, `bool`).
5. **Chi tiết hoá phương thức**: thêm tham số và kiểu trả về C#, ví dụ:
   - `PhieuNhapVien.PhanGiuong(Giuong) : bool`, `XuatVien() : bool`
   - `BangKeChiPhi.ThemChiTiet(ChiTietBangKe) : bool`, `TinhTong() : void`
   - `HoaDonVienPhi.TinhVienPhi() : void`, `ThanhToan() : bool`
   - `TaiKhoan.DangNhap(string, string) : bool`, `DoiMatKhau(string, string) : bool`
6. **Enum** dùng trong nghiệp vụ: `LoaiPhong`, `TrangThaiGiuong`, `HinhThucRaVien`,
   `TrangThaiDotDieuTri`, `TrangThaiBangKe`, `TrangThaiHoaDon`, `HanhDongQuyen`, `TrangThaiTaiKhoan`.
7. **Quan hệ phân quyền**: `NguoiDung — VaiTro — Quyen` (nhiều-nhiều) để kiểm tra quyền khi đăng nhập.

Công thức tiền tệ được giữ trong lớp `HoaDonVienPhi`:

```
TienBHYTTra       = ChiPhiBHYT × TyLeHuong
TienBenhNhanTra   = TongChiPhi − TienBHYTTra
TienConLai        = TienBenhNhanTra − TienTamUng
```

## 8.3. Cách render lại

Yêu cầu: Java + PlantUML + Graphviz (`dot`).

```bash
# Ảnh PNG
java -jar plantuml.jar -charset UTF-8 -tpng \
  docs/diagrams/classes/phan_tich/lop-phan-tich.puml \
  docs/diagrams/classes/thiet_ke/lop-thiet-ke.puml

# Ảnh SVG (nét, phóng to không vỡ)
java -jar plantuml.jar -charset UTF-8 -tsvg \
  docs/diagrams/classes/phan_tich/lop-phan-tich.puml \
  docs/diagrams/classes/thiet_ke/lop-thiet-ke.puml
```

## 8.4. Ghi chú khi đưa vào báo cáo

- Có thể chèn biểu đồ phân tích vào mục **3.2.6** và biểu đồ thiết kế vào mục **3.3.1**
  của báo cáo (theo cấu trúc tham khảo).
- Biểu đồ phân tích dùng tên lớp có dấu tiếng Việt để dễ đọc; khi sinh mã C# chỉ cần
  bỏ dấu (ví dụ `Bệnh nhân` → `BenhNhan`), đúng như alias trong file `.puml`.
- Biểu đồ thiết kế **chưa** đưa lớp giao diện (Form/WPF) và lớp truy cập dữ liệu
  (Repository/DAO) để tránh rối; nếu cần có thể vẽ thêm một biểu đồ kiến trúc riêng.
