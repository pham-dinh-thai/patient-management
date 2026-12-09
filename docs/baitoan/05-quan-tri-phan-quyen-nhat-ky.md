# 5. Quản trị người dùng, phân quyền người dùng và nhật ký hoạt động

## 5.1. Quản trị người dùng

- Quản trị viên tạo tài khoản cho nhân viên mới: họ tên, mã nhân viên, khoa/phòng, chức danh, tên đăng nhập, mật khẩu ban đầu.
- Cập nhật thông tin tài khoản khi nhân viên **chuyển khoa** hoặc **đổi chức danh**.
- **Khóa** tài khoản khi nhân viên nghỉ việc hoặc tạm dừng công tác; **mở khóa** khi quay lại.  
- **Không xóa hẳn** tài khoản vì cần truy vết lịch sử thao tác.

## 5.2. Phân quyền người dùng

- Quản trị viên định nghĩa các **vai trò**, ví dụ: nhân viên tiếp nhận, bác sĩ, thu ngân, quản trị, ban quản lý.
- Mỗi vai trò được gán một tập **quyền** theo chức năng (**xem, thêm, sửa, xóa, duyệt, in**).
- Quyền được khai báo theo từng nhóm chức năng, gồm cả **Quản lý đợt điều trị**
  (xem, lập, cập nhật, kết thúc, in); quyền **kết thúc đợt điều trị** chỉ gán cho
  nhân viên tiếp nhận để bảo đảm một điểm đóng đợt duy nhất.
- Gán vai trò cho từng tài khoản người dùng.
- Khi đăng nhập, hệ thống kiểm tra quyền và chỉ hiển thị chức năng được phép dùng.

## 5.3. Theo dõi nhật ký hoạt động

- Hệ thống tự động ghi lại các thao tác quan trọng, ví dụ:
  - Đăng nhập/đăng xuất (kể cả đăng nhập thất bại)
  - Tạo/sửa/hủy hồ sơ
  - Đổi đối tượng thanh toán
  - Sửa giá
  - Hủy phiếu thu
  - Kết thúc đợt điều trị
  - Khóa/mở khóa hồ sơ
  - Thay đổi phân quyền
- Mỗi dòng nhật ký gồm: **người thực hiện**, **thời điểm**, **loại thao tác**, **đối tượng bị tác động**, **giá trị trước** và **sau** khi sửa.
- Quản trị viên tra cứu nhật ký theo: **người dùng**, **thời gian**, **loại thao tác**, **mã bệnh nhân**.
- Nhật ký **chỉ được xem**, không ai được sửa hay xóa. Khi có sai sót hoặc nghi ngờ gian lận, dùng nhật ký để truy vết.