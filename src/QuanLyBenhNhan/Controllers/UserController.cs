using QuanLyBenhNhan.Common;
using QuanLyBenhNhan.Data;
using QuanLyBenhNhan.Models;
using QuanLyBenhNhan.Views.Base;

namespace QuanLyBenhNhan.Controllers;

public static class UserController
{
    public static void Open(IWin32Window owner)
    {
        var model = new GridEditorModel
        {
            Title = "Quản lý người dùng",
            Subtitle = "Tài khoản đăng nhập, vai trò và trạng thái sử dụng của nhân viên",
            DetailTitle = "Thông tin người dùng",
            FormWidth = 1280,
            FormHeight = 780,
            DetailHeight = 250,
            SearchFields =
            {
                new FieldSpec { Key = "kw", Label = "Từ khóa (mã, họ tên, tên đăng nhập, email)", Width = 320 },
                new FieldSpec
                {
                    Key = "vaiTro", Label = "Vai trò", Kind = FieldKind.Combo, Width = 220,
                    Items = UserRepository.Roles
                },
                new FieldSpec
                {
                    Key = "trangThai", Label = "Trạng thái", Kind = FieldKind.Combo, Width = 170,
                    Items = Lookups.AccountStatus
                }
            },
            Columns =
            {
                new ColumnSpec { Header = "Mã ND", Property = nameof(NguoiDungRow.MaNguoiDung), Width = 80 },
                new ColumnSpec { Header = "Họ tên", Property = nameof(NguoiDungRow.HoTen), Width = 190, Fill = true },
                new ColumnSpec { Header = "Tên đăng nhập", Property = nameof(NguoiDungRow.TenDangNhap), Width = 140 },
                new ColumnSpec { Header = "Vai trò", Property = nameof(NguoiDungRow.VaiTroText), Width = 170 },
                new ColumnSpec { Header = "Chức danh", Property = nameof(NguoiDungRow.ChucDanh), Width = 150 },
                new ColumnSpec { Header = "Khoa phòng", Property = nameof(NguoiDungRow.KhoaPhong), Width = 150 },
                new ColumnSpec { Header = "Điện thoại", Property = nameof(NguoiDungRow.DienThoai), Width = 120 },
                new ColumnSpec { Header = "Email", Property = nameof(NguoiDungRow.Email), Width = 190 },
                new ColumnSpec { Header = "Trạng thái", Property = nameof(NguoiDungRow.TrangThaiText), Width = 110 }
            },
            DetailFields =
            {
                new FieldSpec { Key = "ma", Label = "Mã người dùng", Kind = FieldKind.ReadOnly, Width = 160 },
                new FieldSpec { Key = "ten", Label = "Họ tên", Kind = FieldKind.ReadOnly, Width = 240 },
                new FieldSpec { Key = "dangNhap", Label = "Tên đăng nhập", Kind = FieldKind.ReadOnly, Width = 200 },
                new FieldSpec { Key = "vaiTro", Label = "Vai trò", Kind = FieldKind.ReadOnly, Width = 240 },
                new FieldSpec { Key = "chucDanh", Label = "Chức danh", Kind = FieldKind.ReadOnly, Width = 220 },
                new FieldSpec { Key = "khoaPhong", Label = "Khoa phòng", Kind = FieldKind.ReadOnly, Width = 220 },
                new FieldSpec { Key = "dienThoai", Label = "Điện thoại", Kind = FieldKind.ReadOnly, Width = 180 },
                new FieldSpec { Key = "email", Label = "Email", Kind = FieldKind.ReadOnly, Width = 260 },
                new FieldSpec { Key = "trangThai", Label = "Trạng thái", Kind = FieldKind.ReadOnly, Width = 150 },
                new FieldSpec { Key = "doiMatKhau", Label = "Đổi mật khẩu lần đầu", Kind = FieldKind.ReadOnly, Width = 120 }
            },
            Actions =
            {
                new ActionSpec
                {
                    Text = "Thêm người dùng", Style = ActionStyle.Primary, RequiresSelection = false,
                    Module = Modules.NguoiDung, PermissionAction = nameof(HanhDongQuyen.Them),
                    Handler = Create
                },
                new ActionSpec
                {
                    Text = "Sửa người dùng", Module = Modules.NguoiDung,
                    PermissionAction = nameof(HanhDongQuyen.Sua), Handler = Edit
                },
                new ActionSpec
                {
                    Text = "Đặt lại mật khẩu", Module = Modules.NguoiDung,
                    PermissionAction = nameof(HanhDongQuyen.Sua), Handler = ResetPassword
                },
                new ActionSpec
                {
                    Text = "Khóa tài khoản", Style = ActionStyle.Danger, Module = Modules.NguoiDung,
                    PermissionAction = nameof(HanhDongQuyen.Sua),
                    Handler = (form, entity) =>
                    {
                        if (entity is not NguoiDungRow row) return;
                        if (!form.Confirm($"Khóa tài khoản {row.TenDangNhap} của {row.HoTen}?")) return;
                        UserRepository.Lock(row.MaNguoiDung);
                        ControllerHelpers.Log("KhoaTaiKhoan", "TaiKhoan: " + row.TenDangNhap, row.TrangThai, TT.BiKhoa);
                        form.LoadData();
                    }
                },
                new ActionSpec
                {
                    Text = "Mở khóa tài khoản", Module = Modules.NguoiDung,
                    PermissionAction = nameof(HanhDongQuyen.Sua),
                    Handler = (form, entity) =>
                    {
                        if (entity is not NguoiDungRow row) return;
                        UserRepository.Unlock(row.MaNguoiDung);
                        ControllerHelpers.Log("MoKhoaTaiKhoan", "TaiKhoan: " + row.TenDangNhap, row.TrangThai, TT.HoatDong);
                        form.LoadData();
                    }
                }
            },
            LoadRows = values => UserRepository.Search(
                Vals.Str(values, "kw"), Vals.Str(values, "vaiTro"), Vals.Str(values, "trangThai")),
            LoadDetail = entity =>
            {
                var nd = (NguoiDungRow)entity;
                return ControllerHelpers.Values(
                    ("ma", nd.MaNguoiDung), ("ten", nd.HoTen), ("dangNhap", nd.TenDangNhap),
                    ("vaiTro", nd.VaiTroText), ("chucDanh", nd.ChucDanh), ("khoaPhong", nd.KhoaPhong),
                    ("dienThoai", nd.DienThoai), ("email", nd.Email), ("trangThai", nd.TrangThaiText),
                    ("doiMatKhau", nd.DoiMatKhauText));
            }
        };

        ControllerHelpers.Open(owner, model);
    }

    private static void Create(GridEditorForm form, object? entity)
    {
        var fields = new List<FieldSpec>
        {
            new() { Key = "ten", Label = "Họ và tên", Width = 280 },
            new() { Key = "dangNhap", Label = "Tên đăng nhập", Width = 200 },
            new() { Key = "matKhau", Label = "Mật khẩu", Kind = FieldKind.Password, Width = 200 },
            new() { Key = "vaiTro", Label = "Vai trò", Kind = FieldKind.Combo, Width = 240, Items = UserRepository.Roles },
            new() { Key = "chucDanh", Label = "Chức danh", Width = 220 },
            new() { Key = "khoaPhong", Label = "Khoa phòng", Width = 220 },
            new() { Key = "dienThoai", Label = "Điện thoại", Width = 180 },
            new() { Key = "email", Label = "Email", Width = 280 },
            new()
            {
                Key = "doiMatKhau", Label = "Đổi mật khẩu lần đầu", Kind = FieldKind.Check,
                DefaultText = "Bắt buộc đổi khi đăng nhập"
            },
            new()
            {
                Key = "trangThai", Label = "Trạng thái", Kind = FieldKind.Combo, Width = 160,
                Items = Lookups.AccountStatus
            }
        };
        using var dialog = new EntryForm("Thêm người dùng", fields, values =>
            ControllerHelpers.Require(values, "ten", "họ tên")
            ?? ControllerHelpers.Require(values, "dangNhap", "tên đăng nhập")
            ?? ControllerHelpers.Require(values, "vaiTro", "vai trò"),
            "Mật khẩu để trống sẽ dùng mặc định Abc@123.");
        dialog.SetValues(ControllerHelpers.Values(
            ("trangThai", TT.HoatDong), ("doiMatKhau", true)));
        if (dialog.ShowDialog(form) != DialogResult.OK)
            return;

        var values = dialog.Values;
        var ma = UserRepository.Insert(
            Vals.Str(values, "ten")!,
            Vals.Str(values, "dangNhap")!,
            Vals.Str(values, "matKhau") ?? "Abc@123",
            Vals.Str(values, "vaiTro"),
            Vals.Str(values, "email"),
            Vals.Str(values, "chucDanh"),
            Vals.Str(values, "khoaPhong"),
            Vals.Str(values, "dienThoai"),
            Vals.Bool(values, "doiMatKhau"),
            Vals.Str(values, "trangThai") ?? TT.HoatDong);
        ControllerHelpers.Log("ThemNguoiDung", "NguoiDung: " + ma, null, Vals.Str(values, "dangNhap"));
        form.LoadData();
        form.ShowInfo("Đã thêm người dùng " + ma + ".");
    }

    private static void Edit(GridEditorForm form, object? entity)
    {
        if (entity is not NguoiDungRow row)
            return;
        var fields = new List<FieldSpec>
        {
            new() { Key = "ma", Label = "Mã người dùng", Kind = FieldKind.ReadOnly, Width = 180 },
            new() { Key = "ten", Label = "Họ và tên", Width = 280 },
            new() { Key = "vaiTro", Label = "Vai trò", Kind = FieldKind.Combo, Width = 240, Items = UserRepository.Roles },
            new() { Key = "chucDanh", Label = "Chức danh", Width = 220 },
            new() { Key = "khoaPhong", Label = "Khoa phòng", Width = 220 },
            new() { Key = "dienThoai", Label = "Điện thoại", Width = 180 },
            new() { Key = "email", Label = "Email", Width = 280 },
            new() { Key = "matKhau", Label = "Mật khẩu mới (bỏ trống = giữ nguyên)", Kind = FieldKind.Password, Width = 240 },
            new()
            {
                Key = "doiMatKhau", Label = "Đổi mật khẩu lần đầu", Kind = FieldKind.Check,
                DefaultText = "Bắt buộc đổi khi đăng nhập"
            },
            new()
            {
                Key = "trangThai", Label = "Trạng thái", Kind = FieldKind.Combo, Width = 160,
                Items = Lookups.AccountStatus
            }
        };
        using var dialog = new EntryForm("Sửa người dùng", fields, values =>
            ControllerHelpers.Require(values, "ten", "họ tên")
            ?? ControllerHelpers.Require(values, "vaiTro", "vai trò"));
        dialog.SetValues(ControllerHelpers.Values(
            ("ma", row.MaNguoiDung), ("ten", row.HoTen), ("vaiTro", row.MaVaiTro),
            ("chucDanh", row.ChucDanh), ("khoaPhong", row.KhoaPhong), ("dienThoai", row.DienThoai),
            ("email", row.Email), ("doiMatKhau", row.DoiMatKhauLanDau), ("trangThai", row.TrangThai)));
        if (dialog.ShowDialog(form) != DialogResult.OK)
            return;

        var values = dialog.Values;
        UserRepository.Update(row.MaNguoiDung, Vals.Str(values, "ten")!, Vals.Str(values, "vaiTro"),
            Vals.Str(values, "email"), Vals.Str(values, "chucDanh"), Vals.Str(values, "khoaPhong"),
            Vals.Str(values, "dienThoai"), Vals.Bool(values, "doiMatKhau"),
            Vals.Str(values, "trangThai") ?? TT.HoatDong, Vals.Str(values, "matKhau"));
        ControllerHelpers.Log("SuaNguoiDung", "NguoiDung: " + row.MaNguoiDung, row.HoTen, Vals.Str(values, "ten"));
        form.LoadData();
        form.ShowInfo("Đã cập nhật người dùng " + row.MaNguoiDung + ".");
    }

    private static void ResetPassword(GridEditorForm form, object? entity)
    {
        if (entity is not NguoiDungRow row)
            return;
        if (!form.Confirm($"Đặt lại mật khẩu của {row.HoTen} ({row.TenDangNhap}) về Abc@123?"))
            return;
        UserRepository.ResetPassword(row.MaNguoiDung);
        ControllerHelpers.Log("DatLaiMatKhau", "TaiKhoan: " + row.TenDangNhap, null, "Đặt lại mật khẩu");
        form.ShowInfo("Đã đặt lại mật khẩu. Người dùng sẽ phải đổi mật khẩu khi đăng nhập.");
        form.LoadData();
    }
}
