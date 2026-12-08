# Quản lý bệnh nhân — Xuất nhập viện & Viện phí

Ứng dụng desktop **C# WinForms + SQL Server**, kiến trúc MVC, bám theo báo cáo
`nhom3_quanlybenhnhan_udthtcnh_final_final_final_final.docx` và thư mục `docs/`.

## 1. Yêu cầu

- .NET SDK 8.0 trở lên (`dotnet --version`)
- Docker + Docker Compose (để chạy SQL Server)
- Windows để mở giao diện. Trên Linux có thể chạy qua **Wine** (xem mục 4).

## 2. Khởi động SQL Server

```bash
docker compose up -d
```

Lần đầu chạy, container `db-init` sẽ tự tạo database `QuanLyVienPhi` và nạp dữ liệu mẫu.
Kiểm tra:

```bash
docker compose ps
docker logs qlbn-db-init
```

Muốn nạp lại dữ liệu mẫu từ đầu:

```bash
docker compose down -v
docker compose up -d
```

Mật khẩu `sa` mặc định là `Todo@12345`, khai báo trong file `.env`
(biến `MSSQL_SA_PASSWORD`).

## 3. Chạy ứng dụng trên Windows

```bash
dotnet run --project src/QuanLyBenhNhan
```

Chuỗi kết nối nằm trong `src/QuanLyBenhNhan/appsettings.json`:

```json
"QuanLyBenhNhan": "Server=127.0.0.1,1433;Database=QuanLyVienPhi;User Id=sa;Password=Todo@12345;TrustServerCertificate=True;Encrypt=False;"
```

Nếu dùng SQL Server local với Windows Authentication, đổi thành:

```json
"Server=localhost;Database=QuanLyVienPhi;Integrated Security=True;TrustServerCertificate=True;Encrypt=False;"
```

## 4. Chạy trên Linux bằng Wine

Build self-contained rồi chạy:

```bash
dotnet publish src/QuanLyBenhNhan/QuanLyBenhNhan.csproj \
  -c Release -r win-x64 --self-contained true -o /tmp/opencode/publish

cp src/QuanLyBenhNhan/appsettings.json /tmp/opencode/publish/
cd /tmp/opencode/publish
wine ./QuanLyBenhNhan.exe
```

Ứng dụng tự phát hiện Wine và dùng font **DejaVu Sans** đi kèm trong `Assets/`
để hiển thị đúng tiếng Việt. Trên Windows vẫn dùng **Segoe UI**.

## 5. Tài khoản mẫu

Tất cả tài khoản đều có mật khẩu **`Abc@123`**.

| Tên đăng nhập | Vai trò |
|---|---|
| `admin` | Quản trị viên (toàn quyền) |
| `tiepnhan` | Nhân viên tiếp nhận |
| `bacsi` | Bác sĩ |
| `thungan` | Thu ngân |
| `banql` | Ban quản lý |

## 6. Cấu trúc chính

```
src/
  Database/
    01_create_database.sql   # tạo schema
    02_seed_data.sql         # dữ liệu mẫu
  QuanLyBenhNhan/
    Controllers/             # điều khiển nghiệp vụ (MVC)
    Data/                    # repository ADO.NET
    Models/                  # entity + row + enum
    Views/                   # form WinForms
    Common/                  # theme, session, tiện ích
compose.yaml                 # SQL Server + job nạp dữ liệu
```

## 7. Ghi chú

- Nhật ký hoạt động chỉ ghi thêm, không sửa/xoá.
- Người dùng bị **khoá** thay vì xoá cứng.
- Hoá đơn chỉ lập được từ bảng kê chi phí đã **chốt**.
- Ứng dụng là WinForms `net8.0-windows`; trên Linux cần Wine để mở giao diện.
