# 4. Các đối tượng dữ liệu (thực thể nghiệp vụ)

Danh sách đối tượng được nêu trong bài toán:

- Bệnh nhân
- Người thân (họ tên, số điện thoại liên hệ — lưu cùng hồ sơ bệnh nhân)
- Loại đối tượng thanh toán
- Phiếu nhập viện
- Đợt điều trị
- Phiếu thu tạm ứng
- Giường
- Khoa
- Phòng
- Dịch vụ
- Bảng kê chi phí
- Phiếu xuất viện
- Hóa đơn viện phí
- Người dùng
- Nhật ký hoạt động

> Ghi chú: Đây là danh sách khái niệm theo yêu cầu; chi tiết thuộc tính/cấu trúc bảng cần được đặc tả thêm khi thiết kế CSDL SQL Server.
> **Người thân** là thông tin liên hệ của người cần gọi khi cấp cứu (họ tên, số điện thoại),
> được lưu cùng hồ sơ bệnh nhân. **Vai trò** và **quyền** được mô hình hoá trong phần
> quản trị người dùng ([mục 5](05-quan-tri-phan-quyen-nhat-ky.md)), không tách thành đối tượng
> nghiệp vụ riêng trong danh sách 1.2.3.
> **Đợt điều trị** là đối tượng trung tâm của một lần nằm viện, liên kết phiếu nhập viện,
> phiếu xuất viện, phiếu thu tạm ứng, bảng kê chi phí và hoá đơn viện phí; có ba trạng thái
> **Đang điều trị**, **Đã ra viện**, **Đã đóng** (chi tiết ở [mục 8](08-bieu-do-lop.md)).
> Xem thêm: [08 — Biểu đồ lớp phân tích và thiết kế](08-bieu-do-lop.md).