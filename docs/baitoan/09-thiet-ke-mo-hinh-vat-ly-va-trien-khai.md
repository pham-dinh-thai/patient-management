# 9. Thiết kế mô hình vật lý và biểu đồ triển khai

Hai sơ đồ dưới đây được vẽ bằng **PlantUML**, tiếp nối biểu đồ lớp thiết kế ở
[mục 8](08-bieu-do-lop.md). Hệ thống dùng **C#** và **SQL Server**, triển khai theo
kiến trúc **3 lớp**: Client → Máy chủ ứng dụng → Máy chủ dữ liệu.

| Sơ đồ | Mục đích | Mã nguồn | Ảnh |
|---|---|---|---|
| Mô hình dữ liệu vật lý | Bảng, cột, kiểu dữ liệu SQL Server, khoá chính/khoá ngoại | [`database/mo-hinh-vat-ly.puml`](../diagrams/database/mo-hinh-vat-ly.puml) | [`database/mo-hinh-vat-ly.png`](../diagrams/database/mo-hinh-vat-ly.png) |
| Biểu đồ triển khai | Phân bố phần mềm trên các máy chủ/máy trạm và giao thức kết nối | [`deployment/bieu-do-trien-khai.puml`](../diagrams/deployment/bieu-do-trien-khai.puml) | [`deployment/bieu-do-trien-khai.png`](../diagrams/deployment/bieu-do-trien-khai.png) |

## 9.1. Mô hình dữ liệu vật lý

![Mô hình dữ liệu vật lý](../diagrams/database/mo-hinh-vat-ly.png)

Quy ước:

- Tên bảng/cột dùng **PascalCase, không dấu** để thuận tiện khi sinh mã C#/SQL.
- `<<PK>>` khoá chính, `<<FK>>` khoá ngoại, `<<UQ>>` ràng buộc duy nhất.
- Dấu `*` ở đầu cột thể hiện `NOT NULL`.
- Kiểu dữ liệu dùng của SQL Server: `NVARCHAR`, `INT`, `BIGINT`, `BIT`,
  `DATE`, `DATETIME2`, `DECIMAL(18,2)`.

Các nhóm bảng chính:

| Nhóm | Bảng |
|---|---|
| Danh mục | `Khoa`, `Phong`, `Giuong`, `DichVu` |
| Tiếp nhận và điều trị | `BenhNhan`, `LoaiDoiTuongThanhToan`, `PhieuNhapVien`, `DotDieuTri`, `PhieuXuatVien`, `PhieuThuTamUng`, `PhanGiuong` |
| Chi phí và thanh toán | `BangKeChiPhi`, `ChiTietBangKe`, `HoaDonVienPhi` |
| Quản trị và bảo mật | `NguoiDung`, `TaiKhoan`, `VaiTro`, `Quyen`, `NguoiDungVaiTro`, `VaiTroQuyen`, `NhatKyHoatDong` |

Quan hệ khoá ngoại chính:

- `Khoa 1 — N Phong` ; `Phong 1 — N Giuong`.
- `BenhNhan 1 — N DotDieuTri` ; mỗi `DotDieuTri` gắn với một `PhieuNhapVien`,
  tối đa một `PhieuXuatVien`, một `BangKeChiPhi` và một `HoaDonVienPhi`.
- `DotDieuTri 1 — N PhieuThuTamUng`.
- `DotDieuTri N — N Giuong` qua bảng `PhanGiuong` (lưu lịch sử phân giường,
  `NgayKetThuc` để đóng bản ghi khi chuyển giường).
- `BangKeChiPhi 1 — N ChiTietBangKe` ; `ChiTietBangKe N — 1 DichVu`.
- `NguoiDung 1 — 1 TaiKhoan` ; `NguoiDung N — N VaiTro` qua `NguoiDungVaiTro`;
  `VaiTro N — N Quyen` qua `VaiTroQuyen`.
- `NguoiDung 1 — N NhatKyHoatDong`.

Ghi chú thiết kế:

- `TaiKhoan` chỉ lưu `MatKhauHash` + `Salt`, không lưu mật khẩu thô.
- `NhatKyHoatDong` chỉ ghi thêm và tra cứu; không cập nhật/xoá để bảo toàn vết.
- Các bảng nghiệp vụ dùng khoá chính dạng `NVARCHAR(20)` (mã sinh theo quy tắc),
  riêng `NhatKyHoatDong` dùng `BIGINT` tự tăng.
- Có thể bổ sung cột `DaBiXoa BIT` hoặc `TrangThai` thay cho xoá vật lý nếu cần lưu vết.

## 9.2. Biểu đồ triển khai

![Biểu đồ triển khai](../diagrams/deployment/bieu-do-trien-khai.png)

Kiến trúc 3 lớp:

1. **Tầng Client** — 5 loại máy trạm, mỗi máy cài ứng dụng C# (WinForms/WPF):
   - Client Bác sĩ
   - Client Nhân viên tiếp nhận
   - Client Thu ngân
   - Client Ban quản lý
   - Client Quản trị viên

   Cả 5 client đều gọi **Máy chủ ứng dụng**, không kết nối trực tiếp tới CSDL.

2. **Tầng ứng dụng** — Máy chủ ứng dụng (Application Server) chạy dịch vụ WCF/REST,
   xử lý nghiệp vụ, kiểm tra đăng nhập/phân quyền, ghi nhật ký và truy cập dữ liệu
   qua ADO.NET.

3. **Tầng dữ liệu** — Máy chủ dữ liệu (Database Server) chạy SQL Server, lưu CSDL
   `QuanLyVienPhi`; chỉ Máy chủ ứng dụng được mở kết nối tới (TCP 1433).

Kết nối:

- Client → Máy chủ ứng dụng: WCF/REST (TCP 8080 hoặc HTTPS).
- Máy chủ ứng dụng → Máy chủ dữ liệu: ADO.NET (TCP 1433).
- Máy chủ dữ liệu → thiết bị sao lưu: job sao lưu định kỳ.
- Client Thu ngân → máy in: in hóa đơn/bảng kê.

## 9.3. Cách render lại

```bash
# Ảnh PNG
java -jar plantuml.jar -charset UTF-8 -tpng \
  docs/diagrams/database/mo-hinh-vat-ly.puml \
  docs/diagrams/deployment/bieu-do-trien-khai.puml

# Ảnh SVG (nét, phóng to không vỡ)
java -jar plantuml.jar -charset UTF-8 -tsvg \
  docs/diagrams/database/mo-hinh-vat-ly.puml \
  docs/diagrams/deployment/bieu-do-trien-khai.puml
```

Yêu cầu: Java + PlantUML (+ Graphviz `dot` nếu dùng layout mặc định).
