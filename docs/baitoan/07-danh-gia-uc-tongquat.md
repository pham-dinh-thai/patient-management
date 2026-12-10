# 7. Đánh giá Use Case tổng quát (`uc_tongquat.uxf` / `uc_tongquat.png`)

## 7.1. Nguồn đối chiếu

- `datbaitoan.md` (bản rút gọn): **1.2.1 Tác nhân**, **1.2.2 Chức năng**, **1.2.3 Đối tượng**.
- Sơ đồ: `docs/diagrams/use-cases/bieudotongquat/uc_tongquat.uxf` (và ảnh `uc_tongquat.png`).

> Bản rút gọn đã bỏ tác nhân **Điều dưỡng**, bỏ đối tượng **Chỉ định điều trị** và rút gọn tiến trình 1.1; nội dung dưới đây phản ánh đúng bản hiện tại.

## 7.2. Tác nhân (Actors)

| Trong sơ đồ (.uxf) | Trong `datbaitoan.md` 1.2.1 | Nhận xét |
|---|---|---|
| Nhân viên tiếp nhận | Nhân viên tiếp nhận | Khớp |
| Bác sĩ | Bác sĩ | Khớp |
| Thu ngân | Thu ngân | Khớp |
| Ban quản lý | Ban quản lý | Khớp |
| Quản trị viên | Quản trị viên | Khớp |

**Kết luận:** 5/5 tác nhân **khớp**. Sơ đồ không còn Điều dưỡng, đúng với bản rút gọn.

## 7.3. Chức năng / Use cases (so với 1.2.2)

### 7.3.1. Có trong sơ đồ và khớp tên

- Đăng nhập, Đăng xuất
- Quản lý bệnh nhân
- Quản lý loại đối tượng thanh toán
- Quản lý phiếu nhập viện
- **Quản lý đợt điều trị** (bổ sung mới, nối với Nhân viên tiếp nhận; gồm 4 UC con:
  Lập, Cập nhật, Kết thúc và Tra cứu đợt điều trị)
- Quản lý phiếu thu tạm ứng
- Quản lý giường
- Quản lý khoa
- Quản lý phòng
- Quản lý dịch vụ
- Quản lý bảng kê chi phí
- Quản lý phiếu xuất viện
- Quản lý hoá đơn viện phí
- Quản lý người dùng
- Phân quyền người dùng
- Theo dõi lịch sử nhật ký hoạt động
- Lập báo cáo thống kê

→ **18 UC** bao phủ **19/19 chức năng**: "Phân giường cho bệnh nhân" được ghi chú
trong UC **Lập phiếu nhập viện** (bước chọn khoa/phòng/giường).

### 7.3.2. Chênh lệch so với 1.2.2

- **Phân giường cho bệnh nhân** — không có UC riêng trong sơ đồ. Nghiệp vụ này nằm ngay
  trong **Lập phiếu nhập viện** (chọn khoa, phòng, giường) và đã được ghi chú rõ trong
  mục 2.3.4a của báo cáo; không cần tách UC riêng.

### 7.3.3. Các điểm đã được xử lý ở bản rút gọn

- **Điều dưỡng**: đã bỏ khỏi 1.2.1 và sơ đồ → không còn là thiếu sót.
- **Quản lý Chỉ định điều trị / Chỉ định điều trị**: đã bỏ khỏi 1.2.2 và 1.2.3; sơ đồ cũng không còn "Quyết định chỉ định điều trị"/"Tiếp nhận chỉ định điều trị" → không còn lệch tên.
- **Phân giường**: nghiệp vụ chọn giường nằm trong "Lập phiếu nhập viện" (bước chọn khoa/phòng/giường, đã ghi chú ở 2.3.4a); sơ đồ không cần UC riêng.

### 7.3.4. Điểm cần lưu ý

- **Đăng nhập/Đăng xuất**: các UC nghiệp vụ đều `<<include>>` "Đăng nhập" (nhất quán). Tuy nhiên:
  - "Đăng xuất" **chưa nối với tác nhân nào**.
  - Trong .uxf vẫn có `Đăng xuất --include--> Đăng nhập`, không hợp lý về ngữ nghĩa.
  - Nên bỏ include này và nối "Đăng xuất" với tác nhân (hoặc ghi chú mọi tác nhân đều có thể đăng xuất).
- **Lập báo cáo thống kê**: sơ đồ chỉ nối **Ban quản lý**; tiến trình 1.1.5 nói **Thu ngân** cũng chọn/xem báo cáo. Nếu muốn khớp tiến trình, thêm liên kết Thu ngân → UC này.
- **Quản lý loại đối tượng thanh toán**: sơ đồ nối **Quản trị viên** (quản lý danh mục). Bước **"Xác định đối tượng thanh toán"** của Nhân viên tiếp nhận (1.1.1) không có UC riêng; có thể coi là nằm trong "Quản lý phiếu nhập viện" và ghi chú.
- **Hóa đơn viện phí**: là đối tượng 1.2.3 nhưng không có UC riêng; cần đảm bảo "Tính viện phí"/"Quản lý phiếu xuất viện" bao phủ phát hành hóa đơn.

## 7.4. Đối tượng (1.2.3) trong sơ đồ

Sơ đồ Use Case không cần vẽ entity. Bản rút gọn 1.2.3 hiện có 15 đối tượng, **không còn "Chỉ định điều trị"**; sơ đồ không cần bổ sung entity. Chỉ cần đảm bảo các UC bao phủ nghiệp vụ quanh các đối tượng (đặc biệt "Hóa đơn viện phí").

## 7.5. Kết luận ngắn gọn

- **Đã khớp:** 5/5 tác nhân; 18 UC bao phủ 19/19 chức năng (Phân giường nằm trong Lập phiếu nhập viện); bố cục có khung hệ thống "Hệ thống quản lý bệnh nhân"; các UC chính đều có tác nhân.
- **Còn lại:**
  1. Sửa **"Đăng xuất"**: thêm tác nhân, bỏ include sang "Đăng nhập".
  2. (Tùy chọn) Thêm **Thu ngân** vào "Lập báo cáo thống kê"; ghi chú "Xác định đối tượng thanh toán" và "Hóa đơn viện phí".

Nếu bạn muốn, bước tiếp theo mình có thể sửa trực tiếp `uc_tongquat.uxf` theo các mục trên rồi export lại ảnh.
