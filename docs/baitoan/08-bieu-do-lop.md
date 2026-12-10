# 8. Biểu đồ lớp (Class Diagram)

Hai biểu đồ dưới đây có **nguồn UMLet (`.uxf`)** là bản dùng để xuất ảnh chèn vào báo cáo,
dựa trên danh sách đối tượng ở [mục 4](04-doi-tuong-du-lieu.md) và tiến trình nghiệp vụ ở
[mục 2](02-tien-trinh-nghiep-vu.md). Cả hai bản `.uxf` đã được đồng bộ với mô hình cuối:
biểu đồ phân tích có **Đợt điều trị**, **Phân giường**, **Chi tiết bảng kê**, **Vai trò/Quyền**
và hai thuộc tính người thân trên **Bệnh nhân**; biểu đồ thiết kế (bản UMLet rút gọn) có thêm
**Đợt điều trị** và **Chi tiết bảng kê chi phí**. Bản PlantUML bổ sung thêm lớp `TaiKhoan`
và các enum; file `.puml` được giữ như bản xem nhanh/thay thế.

| Biểu đồ | Mục đích | UMLet (nguồn) | Ảnh trong báo cáo | PlantUML (tham khảo) |
|---|---|---|---|---|
| Lớp phân tích | Mô hình khái niệm: thực thể + thuộc tính + phương thức nghiệp vụ, chưa gắn kiểu dữ liệu | [`phan_tich/BieuDoLopPhanTich.uxf`](../diagrams/classes/phan_tich/BieuDoLopPhanTich.uxf) | [`phan_tich/BieuDoLopPhanTich.png`](../diagrams/classes/phan_tich/BieuDoLopPhanTich.png) | [`phan_tich/lop-phan-tich.puml`](../diagrams/classes/phan_tich/lop-phan-tich.puml) |
| Lớp thiết kế | Chi tiết hoá cho C#/SQL Server: kiểu dữ liệu, tham số/kiểu trả về; bản PlantUML có thêm `TaiKhoan`, enum | [`thiet_ke/BieuDoLopThietKe.uxf`](../diagrams/classes/thiet_ke/BieuDoLopThietKe.uxf) | [`thiet_ke/BieuDoLopThietKe.png`](../diagrams/classes/thiet_ke/BieuDoLopThietKe.png) | [`thiet_ke/lop-thiet-ke.puml`](../diagrams/classes/thiet_ke/lop-thiet-ke.puml) |

## 8.1. Biểu đồ lớp phân tích

![Biểu đồ lớp phân tích](../diagrams/classes/phan_tich/BieuDoLopPhanTich.png)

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

**Tiền giường:** tính theo từng đoạn `Phân giường`, đơn giá theo loại giường
(`Giuong.LoaiGiuong`/`GiaGiuong`); hệ thống sinh dòng `Chi tiết bảng kê` tương ứng,
đơn vị tính là ngày (hoặc tuần/tháng nếu viện bán gói). Công thức chi tiết ở
[mục 2.2.1](02-tien-trinh-nghiep-vu.md).

**Trạng thái đợt điều trị (`TrangThaiDotDieuTri`):**

- `DangDieuTri` — tạo tự động khi lưu phiếu nhập viện.
- `DaRaVien` — chỉ do **Kết thúc đợt điều trị** chuyển, sau khi đã có phiếu xuất viện và
  chứng từ tài chính (nếu có) đã hoàn tất.
- `DaDong` — khi huỷ phiếu nhập viện (đợt không phát sinh điều trị).

Chỉ `Kết thúc đợt điều trị` được đóng đợt; lập phiếu xuất viện chỉ ghi nhận thông tin xuất
viện và giữ nguyên trạng thái `DangDieuTri`.

## 8.2. Biểu đồ lớp thiết kế

![Biểu đồ lớp thiết kế](../diagrams/classes/thiet_ke/BieuDoLopThietKe.png)

> Ảnh trên là bản UMLet dùng trong báo cáo (rút gọn). Các mục 1–7 dưới đây mô tả bản
> PlantUML đầy đủ — nơi có thêm lớp `TaiKhoan`, enum và một số quan hệ chi tiết.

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

**Phân biệt khoản BHYT (tránh nhầm chỗ lưu):**

- `LoaiDoiTuongThanhToan` (danh mục) chỉ giữ **`TyLeHuong`** và **`LaBHYT`**;
  không lưu số tiền.
- `BangKeChiPhi.ChiPhiBHYT` = tiền gốc **thuộc phạm vi BHYT** (chưa nhân tỷ lệ).
- `HoaDonVienPhi.TienBHYTTra` = `ChiPhiBHYT × TyLeHuong` — số tiền BHYT thực trả.
- `ChiTietBangKe.TrongPhamViBHYT` chỉ là cờ; với dòng có giá trần (giường), phần BHYT
  được tính `min(DonGia, GiaTran) × SoLuong` khi tổng hợp bảng kê.

**Danh mục loại đối tượng thanh toán (đơn giản hoá, không xử lý tuyến):**

| Mã | Tên loại | `TyLeHuong` | `LaBHYT` |
|---|---|---|---|
| BHYT_100 | BHYT mức 1 – hưởng 100% | 1.00 | true |
| BHYT_95 | BHYT mức 2 – hưởng 95% | 0.95 | true |
| BHYT_80 | BHYT mức 3 – hưởng 80% | 0.80 | true |
| VIEN_PHI | Viện phí (không BHYT) | 0 | false |

- Đúng tuyến/trái tuyến/chuyển tuyến/cấp cứu chỉ là căn cứ để chọn mức hưởng, không phải
  thuộc tính hay nhánh xử lý riêng; cần thể hiện trái tuyến thì thêm một dòng với tỷ lệ thấp hơn.
- `LaBHYT = false` ⇒ `TyLeHuong = 0`; công thức chung vẫn cho `TienBHYTTra = 0`, bệnh nhân trả toàn bộ.
- Không thêm `TyLeMienGiam` vì đề chỉ có miễn tạm ứng ban đầu, chưa có miễn giảm viện phí.

## 8.3. Cách render lại

**UMLet (bản dùng trong báo cáo):** cần Java + UMLet 15.x.

```bash
umlet -action=convert -format=png -filename=docs/diagrams/classes/phan_tich/BieuDoLopPhanTich.uxf
umlet -action=convert -format=png -filename=docs/diagrams/classes/thiet_ke/BieuDoLopThietKe.uxf
```

**PlantUML (bản tham khảo):** cần Java + PlantUML + Graphviz (`dot`).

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
- Ảnh trong báo cáo lấy từ **UMLet**, dùng tên lớp không dấu (`BenhNhan`, `DotDieuTri`,
  `PhieuNhapVien`...); phần chữ trong báo cáo ghi kèm tên tiếng Việt khi cần
  (ví dụ `DotDieuTri` — Đợt điều trị). File `.puml` dùng tên có dấu để đọc nhanh.
- Biểu đồ thiết kế **chưa** đưa lớp giao diện (Form/WPF) và lớp truy cập dữ liệu
  (Repository/DAO) để tránh rối; nếu cần có thể vẽ thêm một biểu đồ kiến trúc riêng.
