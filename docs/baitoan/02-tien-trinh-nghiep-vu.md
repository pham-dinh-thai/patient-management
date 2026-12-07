# 2. Tiến trình nghiệp vụ

## 2.1. Tiếp nhận và lập hồ sơ nhập viện

### 2.1.1. Chỉ định nhập viện

- Bác sĩ khám xong, cần điều trị nội trú: ghi chỉ định nhập viện (chẩn đoán sơ bộ, khoa điều trị).
- **Cấp cứu**: xử trí trước, thủ tục có thể làm sau hoặc người nhà làm song song.
- **Chuyển tuyến**: có giấy chuyển tuyến. **Hẹn nhập viện**: có giấy hẹn.

### 2.1.2. Tiếp nhận hành chính

- Kiểm tra giấy tờ: **CCCD**, **thẻ BHYT** (hoặc **CCCD gắn chip/VNeID** thay thẻ), **giấy chuyển tuyến** nếu có.
- Tìm hoặc tạo **mã bệnh nhân**. Nếu đã khám ở viện thì dùng lại mã cũ để tránh trùng hồ sơ.
- Nhập thông tin hành chính: họ tên, ngày sinh, giới tính, địa chỉ, người thân liên hệ, nghề nghiệp, dân tộc.

### 2.1.3. Xác định đối tượng thanh toán

- Kiểm tra thẻ BHYT trên **cổng giám định BHXH**: còn hạn không, mã quyền lợi (**100/95/80%**), nơi đăng ký ban đầu, đúng tuyến hay trái tuyến.
- Phân loại: **BHYT đúng tuyến**, **BHYT trái tuyến**, **chuyển tuyến**, **cấp cứu**, hay **viện phí/dịch vụ**.
- Hệ thống gán **tỷ lệ hưởng** để tính viện phí về sau.

### 2.1.4. Tạm ứng viện phí

- Thu tiền **tạm ứng** theo quy định của viện. Bệnh nhân BHYT đúng tuyến thường tạm ứng thấp hơn. Cấp cứu hoặc đối tượng miễn giảm có thể được miễn tạm ứng ban đầu.
- Phát hành **phiếu thu tạm ứng**.

### 2.1.5. Lập hồ sơ bệnh án

- Tạo **mã đợt điều trị nội trú** (số vào viện, mã bệnh án).
- Ghi các mục đầu bệnh án: lý do vào viện, ngày giờ vào viện, chẩn đoán lúc vào, tiền sử.
- In hoặc tạo giấy tờ: bìa bệnh án, giấy cam đoan/đồng ý điều trị, phiếu chăm sóc, thẻ bệnh nhân/vòng tay.

### 2.1.6. Phân giường và bàn giao khoa

- Chọn **khoa**, **phòng**, **giường** (kiểm tra giường trống, loại giường, phòng thường hay dịch vụ).
- Bàn giao bệnh nhân và hồ sơ cho khoa; điều dưỡng khoa nhận bệnh nhân và bắt đầu theo dõi.

---

## 2.2. Quản lý quá trình nằm viện và bảng kê chi phí

### 2.2.1. Ghi nhận chỉ định điều trị

- Bác sĩ khám hằng ngày, ghi diễn biến bệnh và chỉ định: thuốc, xét nghiệm, chẩn đoán hình ảnh, thủ thuật, phẫu thuật.
- Mỗi chỉ định gắn với **mã đợt điều trị**, **ngày giờ** và **người chỉ định**.

### 2.2.2. Thực hiện và ghi nhận dịch vụ

- Điều dưỡng thực hiện chỉ định và xác nhận.
- Hệ thống ghi: dịch vụ, số lượng, đơn giá, và đánh dấu khoản đó **thuộc hay không thuộc** danh mục BHYT.
- **Tính tiền giường**: hệ thống tự tính theo loại giường và số ngày nằm.
- **Chuyển khoa, chuyển giường**: khi bệnh nhân chuyển, giải phóng giường cũ, gán giường mới và lưu lịch sử.
- **Tạm ứng bổ sung**: khi chi phí vượt số đã tạm ứng, thu ngân thu thêm và phát hành phiếu thu.
- **Lập bảng kê chi phí**: tổng hợp theo ngày và theo đợt, phân nhóm (thuốc, xét nghiệm, giường, thủ thuật…), tách phần **trong** và **ngoài** phạm vi BHYT.

---

## 2.3. Lập thủ tục xuất viện và tính tiền viện phí

### 2.3.1. Quyết định xuất viện

- Bác sĩ điều trị xác định bệnh nhân đủ điều kiện ra viện, ghi: chẩn đoán ra viện, tình trạng khi ra, hình thức ra viện (**ra viện**, **chuyển viện**, **xin về**, **tử vong**).

### 2.3.2. Chốt bảng kê và tính viện phí

- Hệ thống chốt bảng kê chi phí, tính phần **BHYT chi trả** và phần **bệnh nhân phải trả**.

Công thức (theo tài liệu):

- `Tiền BHYT chi trả = Chi phí thuộc phạm vi BHYT × Tỷ lệ hưởng`  
  - Bệnh nhân không có BHYT thì **tỷ lệ hưởng = 0**.
- `Tiền bệnh nhân phải trả = Tổng chi phí − Tiền BHYT chi trả`

### 2.3.3. Đối trừ tạm ứng và thanh toán

- Thu ngân trừ số tiền **tạm ứng** đã thu.
- Còn thiếu thì thu thêm.
- Phát hành **hóa đơn**, **bảng kê** và **phiếu thu** (theo luồng nghiệp vụ).

### 2.3.4. Hoàn tất xuất viện

- Ghi ngày giờ ra viện, giải phóng giường, đóng đợt điều trị và khóa hồ sơ.
- Bệnh nhân nhận **phiếu xuất viện**.
- **Hóa đơn viện phí** lưu số tiền BHYT chi trả để làm căn cứ đề nghị quỹ BHYT thanh toán.

---

## 2.4. Quản trị hệ thống và phân quyền người dùng (theo tiến trình)

Xem chi tiết tại: [05 — Quản trị, phân quyền và nhật ký hoạt động](05-quan-tri-phan-quyen-nhat-ky.md).

---

## 2.5. Báo cáo thống kê

Xem chi tiết tại: [06 — Báo cáo thống kê](06-bao-cao-thong-ke.md).