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

- Kiểm tra thẻ BHYT (hoặc CCCD gắn chip/VNeID): còn hạn không, **mức quyền lợi** (100/95/80%),
  nơi đăng ký ban đầu.
- Chọn **loại đối tượng thanh toán** cho đợt điều trị. Hệ thống lấy **tỷ lệ hưởng** từ loại này
  để tính viện phí về sau.
- **Đơn giản hoá:** chỉ quản lý **mức hưởng**, không xử lý logic tuyến. Đúng tuyến/trái
  tuyến/chuyển tuyến/cấp cứu chỉ là **căn cứ để nhân viên chọn mức hưởng phù hợp** (ghi lý do
  ở `MoTa`), không phải thuộc tính phải lưu hay một nhánh xử lý riêng.

Danh mục mẫu:

| Mã | Tên loại | `TyLeHuong` | `LaBHYT` |
|---|---|---|---|
| BHYT_100 | BHYT mức 1 – hưởng 100% | 1.00 | true |
| BHYT_95 | BHYT mức 2 – hưởng 95% | 0.95 | true |
| BHYT_80 | BHYT mức 3 – hưởng 80% | 0.80 | true |
| VIEN_PHI | Viện phí (không BHYT) | 0 | false |

- Cấp cứu/chuyển tuyến hưởng như đúng tuyến → dùng một trong các mức trên, **không tạo dòng riêng**.
- Nếu cần thể hiện trái tuyến, chỉ thêm **một dòng** với tỷ lệ thấp hơn và ghi chú ở `MoTa`;
  không thêm cột `DungTuyen`/`TraiTuyen`.
- Khi `LaBHYT = false` thì `TyLeHuong = 0`; công thức tính tiền chung vẫn chạy, không cần
  nhánh riêng: `ChiPhiBHYT = 0`, `TienBHYTTra = 0`, bệnh nhân trả toàn bộ.
- Chưa cần `TyLeMienGiam`/miễn giảm viện phí vì đề chỉ nhắc **miễn tạm ứng ban đầu** (1.1.1d).

### 2.1.4. Tạm ứng viện phí

- Thu tiền **tạm ứng** theo quy định của viện (mức tạm ứng do viện quy định, có thể thấp hơn với
  bệnh nhân có BHYT). Cấp cứu hoặc đối tượng miễn giảm có thể được miễn tạm ứng ban đầu.
- Phát hành **phiếu thu tạm ứng**.

### 2.1.5. Lập hồ sơ bệnh án

- Tạo **mã đợt điều trị nội trú** (số vào viện, mã bệnh án). Đợt điều trị được hệ thống
  **sinh tự động khi lưu phiếu nhập viện**, ở trạng thái **Đang điều trị**.
- Ghi các mục đầu bệnh án: lý do vào viện, ngày giờ vào viện, chẩn đoán lúc vào, tiền sử.
- In hoặc tạo giấy tờ: bìa bệnh án, giấy cam đoan/đồng ý điều trị, phiếu chăm sóc, thẻ bệnh nhân/vòng tay.

### 2.1.6. Phân giường

- Nhân viên tiếp nhận chọn **khoa**, **phòng**, **giường** cho bệnh nhân (kiểm tra giường trống, loại giường, phòng thường hay dịch vụ).

---

## 2.2. Quản lý quá trình nằm viện và bảng kê chi phí

### 2.2.1. Tính tiền giường

Tiền giường được tính theo **từng đoạn nằm giường**: mỗi lần phân giường/chuyển giường là một
đoạn `Phân giường` (ngày bắt đầu → ngày kết thúc); đoạn cuối kết thúc tại ngày ra viện.
Đơn giá lấy theo **loại giường** tương ứng (phòng thường, phòng dịch vụ, hạng giường...).

**Công thức chung:**

```
Tiền giường = Σ (Số lượng đơn vị tính của đoạn i × Đơn giá của đoạn i)
```

**Cách xác định số lượng đơn vị tính:**

**Theo ngày (mặc định):**

```
Số ngày = Ngày kết thúc − Ngày bắt đầu   (theo ngày)
```

- Tính **ngày vào**, **không tính ngày ra**; **ngày chuyển giường tính cho giường mới**.
- Vào và ra trong cùng ngày: **tối thiểu 1 ngày**.
- Đây là quy ước mặc định, có thể cấu hình; nếu viện tính cả ngày ra thì cộng thêm 1 ngày cho đoạn cuối.

**Theo gói tuần/tháng (nếu có bán gói):**

```
Số gói     = Số ngày // Số ngày của gói     (tuần = 7, tháng = 30)
Số ngày lẻ = Số ngày %  Số ngày của gói
Tiền gói   = Số gói × Đơn giá gói + Số ngày lẻ × Đơn giá ngày lẻ
```

Nếu viện quy định mua gói tròn kỳ: `Số gói = ceil(Số ngày / Số ngày của gói)` và
`Tiền gói = Số gói × Đơn giá gói`; chỉ dùng một trong hai quy tắc.

**Tách phần BHYT (theo trần giá giường):**

```
Chi phí BHYT của đoạn i = min(Đơn giá đoạn i, Giá trần BHYT của loại giường) × Số ngày của đoạn i
Tiền BHYT chi trả        = Σ Chi phí BHYT của đoạn i × Tỷ lệ hưởng
Tiền bệnh nhân trả       = Tổng tiền giường − Tiền BHYT chi trả
```

Phần đơn giá vượt trần BHYT (ví dụ giường dịch vụ tự chọn) do bệnh nhân tự trả.

**Ví dụ:** bệnh nhân vào 10/03, ra 13/03; nằm giường A (200.000đ/ngày) đến hết 11/03,
chuyển sang giường B (500.000đ/ngày) từ 12/03.

- Đoạn A: 10/03 → 12/03 = 2 ngày → 400.000đ
- Đoạn B: 12/03 → 13/03 = 1 ngày → 500.000đ
- Tổng tiền giường = 900.000đ
- Trần BHYT 150.000đ/ngày, tỷ lệ hưởng 80%: BHYT trả `(150.000 × 3) × 80% = 360.000đ`;
  bệnh nhân trả `900.000 − 360.000 = 540.000đ`.

### 2.2.2. Chuyển khoa, chuyển giường

- Khi bệnh nhân chuyển, hệ thống giải phóng giường cũ, gán giường mới và lưu lịch sử.
- Mỗi lần chuyển tạo một **đoạn `Phân giường`** mới; tiền giường được tính theo từng đoạn
  (đơn giá theo loại giường tương ứng), không tính gộp cả đợt theo một giá.

### 2.2.3. Lập bảng kê chi phí

- Hệ thống tổng hợp theo ngày và theo đợt, phân nhóm (thuốc, xét nghiệm, giường, thủ thuật…), tách phần **trong** và **ngoài** phạm vi BHYT.

---

## 2.3. Lập thủ tục xuất viện và tính tiền viện phí

> **Trạng thái đợt điều trị:** `Đang điều trị` → `Đã ra viện` (kết thúc điều trị) hoặc
> `Đã đóng` (huỷ phiếu nhập viện, không phát sinh điều trị).
>
> **Thứ tự xử lý chuẩn:** lập phiếu nhập viện → thu tạm ứng/phát sinh dịch vụ → lập phiếu
> xuất viện → chốt bảng kê, lập hoá đơn/đối trừ → **kết thúc đợt điều trị** (ghi ngày ra,
> giải phóng giường, khoá hồ sơ). Đợt không phát sinh chi phí thì bỏ qua bước bảng kê,
> hoá đơn. Kết thúc đợt điều trị là **bước đóng đợt duy nhất**; lập phiếu xuất viện không
> tự đóng đợt.

### 2.3.1. Quyết định xuất viện

- Bác sĩ điều trị xác định bệnh nhân đủ điều kiện ra viện, ghi: chẩn đoán ra viện, tình trạng khi ra, hình thức ra viện (**ra viện**, **chuyển viện**, **xin về**, **tử vong**).

### 2.3.2. Chốt bảng kê và tính viện phí

- Hệ thống chốt bảng kê chi phí, tính phần **BHYT chi trả** và phần **bệnh nhân phải trả**.

Công thức (theo tài liệu):

- `Thành tiền một dòng = Số lượng × Đơn giá`
- `Tổng chi phí = Σ Thành tiền các dòng bảng kê` (đã bao gồm tiền giường; không cộng thêm lần nữa)
- `Chi phí thuộc phạm vi BHYT = Σ Thành tiền các dòng thuộc phạm vi BHYT`  
  - Với dòng có giá trần (giường): `Chi phí BHYT = min(Đơn giá, Giá trần) × Số lượng`.
- `Tiền BHYT chi trả = Chi phí thuộc phạm vi BHYT × Tỷ lệ hưởng`  
  - Bệnh nhân không có BHYT thì **tỷ lệ hưởng = 0**.
- `Tiền bệnh nhân phải trả = Tổng chi phí − Tiền BHYT chi trả`
- `Còn phải thu = Tiền bệnh nhân phải trả − Tạm ứng đã thu`

> **Lưu ý:** không nhân `Tổng chi phí` với tỷ lệ hưởng. Tỷ lệ hưởng chỉ áp cho phần
> **thuộc phạm vi BHYT**; phần ngoài phạm vi và phần vượt giá trần do bệnh nhân trả 100%.
> Tỷ lệ hưởng lấy từ **Loại đối tượng thanh toán** gắn với phiếu nhập viện/đợt điều trị.

### 2.3.3. Đối trừ tạm ứng và thanh toán

- Thu ngân trừ số tiền **tạm ứng** đã thu.
- Còn thiếu thì thu thêm.
- Phát hành **hóa đơn**, **bảng kê** và **phiếu thu** (theo luồng nghiệp vụ).

### 2.3.4. Hoàn tất xuất viện

- **Kết thúc đợt điều trị**: ghi ngày giờ ra viện, chuyển trạng thái đợt sang **Đã ra viện**,
  giải phóng giường và khóa hồ sơ.
- Bệnh nhân nhận **phiếu xuất viện**.
- **Hóa đơn viện phí** lưu số tiền BHYT chi trả để làm căn cứ đề nghị quỹ BHYT thanh toán.

---

## 2.4. Quản trị người dùng, phân quyền người dùng và nhật ký hoạt động (theo tiến trình)

Xem chi tiết tại: [05 — Quản trị người dùng, phân quyền và nhật ký hoạt động](05-quan-tri-phan-quyen-nhat-ky.md).

---

## 2.5. Báo cáo thống kê

Xem chi tiết tại: [06 — Báo cáo thống kê](06-bao-cao-thong-ke.md).