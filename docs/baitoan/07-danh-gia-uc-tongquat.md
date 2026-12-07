# 7. Đánh giá Use Case tổng quát (`uc_tongquat.uxf` / `uc_tongquat.png`)

## 7.1. Nguồn đối chiếu

- `datbaitoan.md` (mục **1.2.1 Tác nhân**, **1.2.2 Chức năng**, **1.2.3 Đối tượng**)
- Sơ đồ: `docs/diagrams/use-cases/bieudotongquat/uc_tongquat.uxf` (và ảnh `uc_tongquat.png`)

## 7.2. Tác nhân (Actors)

| Trong sơ đồ (.uxf) | Trong `datbaitoan.md` 1.2.1 | Nhận xét |
|---|---|---|
| Nhân viên tiếp nhận | Nhân viên tiếp nhận | Khớp |
| Bác sĩ | Bác sĩ | Khớp |
| Điều dưỡng | Điều dưỡng | Khớp |
| Thu ngân | Thu ngân | Khớp |
| Quản trị viên | Quản trị viên | Khớp |
| Ban quản lý | Ban quản lý | Khớp |

**Kết luận:** Danh sách tác nhân **khớp** 1.2.1.

## 7.3. Chức năng / Use cases (so với 1.2.2)

### 7.3.1. Các UC có trong sơ đồ và tương ứng tốt

- Đăng nhập, Đăng xuất
- Quản lý bệnh nhân (Nhân viên tiếp nhận)
- Quản lý loại đối tượng thanh toán (liên kết từ Quản trị viên trong sơ đồ; cần kiểm tra nghiệp vụ ai được phép — nhưng tên UC khớp ý “Quản lý loại đối tượng thanh toán” 1.2.2)
- Quản lý phiếu nhập viện (Nhân viên tiếp nhận)
- Phân giường cho bệnh nhân (Nhân viên tiếp nhận) — liên quan “Phân giường…” 1.2.2
- Quản lý phiếu thu tạm ứng (Thu ngân)
- Quản lý giường, Quản lý khoa, Quản lý phòng (liên kết từ Quản trị viên)
- Quản lý dịch vụ và bảng giá (Quản trị viên)
- Quản lý bảng kê chi phí (Thu ngân)
- Quản lý phiếu xuất viện (Bác sĩ)
- Tính viện phí (Thu ngân)
- Quản lý người dùng, Quản lý vai trò, Quản lý quyền (Quản trị viên)
- Theo dõi lịch sử nhật ký hoạt động (Quản trị viên)
- Lập báo cáo thống kê (Ban quản lý)

### 7.3.2. Khác tên / khác cách tách so với 1.2.2

| 1.2.2 (datbaitoan) | Trong sơ đồ | Nhận xét |
|---|---|---|
| Quản lý Chỉ định điều trị | “Quyết định chỉ định điều trị” (Bác sĩ), “Tiếp nhận chỉ định điều trị” (Điều dưỡng) | **Cùng miền nghiệp vụ** nhưng **không dùng đúng tên** 1.2.2 và bị tách thành 2 UC. Cần quyết định: giữ tách (chi tiết hơn) và bổ sung chú thích, hoặc đổi tên/gộp cho khớp danh mục 1.2.2. |

### 7.3.3. Thiếu so với 1.2.2 (chưa thấy UC trùng tên)

- **Phân quyền người dùng** — 1.2.2 liệt kê riêng. Trong sơ đồ có **Quản lý vai trò**, **Quản lý quyền** (và Quản trị viên liên kết), nhưng **chưa có** use case tên **“Phân quyền người dùng”** (gán vai trò/quyền cho tài khoản theo cách diễn đạt 1.2.2). Có thể đã “ẩn” trong Quản lý người dùng, nhưng nên **bổ sung UC rõ ràng** hoặc ghi chú để khỏi sót khi thiết kế.

### 7.3.4. Điểm cần lưu ý khác (để kiểm tra chéo)

- **`include` sang “Đăng nhập”** từ nhiều UC: hợp lý về hình thức, nhưng cần thống nhất quy ước (mọi UC đều cần đăng nhập hay chỉ một số). Không mâu thuẫn trực tiếp với 1.2.2.
- **“Quản lý loại đối tượng thanh toán”** nằm dưới liên kết của **Quản trị viên** trong sơ đồ: so với tiến trình (xác định đối tượng thanh toán ở tiếp nhận, kiểm tra BHYT…), cần xác nhận **ai được cấu hình danh mục** vs **ai được chọn khi tiếp nhận** — có thể cần tách “cấu hình loại đối tượng thanh toán” (quản trị) và “chọn/xác định đối tượng khi lập phiếu nhập viện” nếu muốn sát nghiệp vụ hơn (hiện sơ đồ thể hiện 1 UC quản lý).
- **“Tính viện phí”** là UC của **Thu ngân**: khớp ý “tính/đối soát tại quầy” trong tiến trình; quy trình chi tiết vẫn nằm ở 2.3.

## 7.4. Đối tượng (1.2.3) trong sơ đồ

Sơ đồ **Use Case tổng quát** thường **không liệt kê entity** như danh sách 1.2.3; 1.2.3 phù hợp hơn với **lược đồ dữ liệu / class/entity**. Vì vậy **không coi là thiếu UC** nếu 1.2.3 chưa vẽ trong `.uxf` này — nhưng nên đảm bảo các UC trên **bao phủ** các nghiệp vụ quanh các đối tượng đó (đã có nhiều UC tương ứng tên).

## 7.5. Kết luận ngắn gọn

- **Khớp tương đối tốt:** tác nhân, phần lớn nhóm chức năng quản lý và các bước chính (nhập viện, tạm ứng, bảng kê, xuất viện, tính viện phí, báo cáo, quản trị/người dùng/vai trò/quyền/nhật ký).
- **Cần chỉnh/bổ sung khi hoàn thiện UC tổng quát:**
  1. Đồng nhất tên với **1.2.2**: thay/ bổ sung để có **“Quản lý Chỉ định điều trị”** (hoặc ghi chú mapping rõ ràng giữa “Quyết định…” và “Tiếp nhận…” với tên trong 1.2.2).
  2. Bổ sung **“Phân quyền người dùng”** (UC) hoặc làm rõ nó nằm trong UC nào trên sơ đồ.
  3. (Tuỳ chọn) Rà soát lại phân công actor cho **“Quản lý loại đối tượng thanh toán”** so với thao tác nghiệp vụ thực tế (cấu hình vs sử dụng).

Nếu bạn muốn, bước tiếp theo mình có thể **sửa trực tiếp `uc_tongquat.uxf`** theo các mục trên (đổi tên UC, thêm UC “Phân quyền người dùng”) rồi bạn mở lại bằng Umlet để căn chỉnh bố cục.