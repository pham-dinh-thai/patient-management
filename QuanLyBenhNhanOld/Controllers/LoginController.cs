using QuanLyBenhNhan.Common;
using QuanLyBenhNhan.Data;
using QuanLyBenhNhan.Models;
using QuanLyBenhNhan.Views;

namespace QuanLyBenhNhan.Controllers;

public sealed class LoginController
{
    private readonly LoginForm _view;

    public LoginController(LoginForm view)
    {
        _view = view;
        _view.BtnLogin.Click += (_, _) => Login();
        _view.BtnExit.Click += (_, _) =>
        {
            _view.DialogResult = DialogResult.Cancel;
            _view.Close();
        };
        _view.AcceptButton = _view.BtnLogin;
    }

    private void Login()
    {
        _view.LblError.Text = "";
        var username = _view.TxtUsername.Text.Trim();
        var password = _view.TxtPassword.Text;

        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            _view.LblError.Text = "Vui lòng nhập tên đăng nhập và mật khẩu.";
            return;
        }

        try
        {
            var account = AuthRepository.FindByUsername(username);
            if (account is null)
            {
                AuditRepository.Write(null, "DangNhapThatBai", "TaiKhoan: " + username, null,
                    "Tên đăng nhập không tồn tại");
                _view.LblError.Text = "Tên đăng nhập hoặc mật khẩu không đúng.";
                return;
            }

            if (account.Account.TrangThai != TT.HoatDong || account.User.TrangThai != TT.HoatDong)
            {
                AuditRepository.Write(account.User.MaNguoiDung, "DangNhapThatBai", "TaiKhoan: " + username,
                    null, "Tài khoản bị khóa");
                _view.LblError.Text = "Tài khoản đã bị khóa. Liên hệ quản trị viên.";
                return;
            }

            if (!PasswordHasher.Verify(password, account.Account.Salt ?? "", account.Account.MatKhauHash))
            {
                AuditRepository.Write(account.User.MaNguoiDung, "DangNhapThatBai", "TaiKhoan: " + username,
                    null, "Sai mật khẩu");
                _view.LblError.Text = "Tên đăng nhập hoặc mật khẩu không đúng.";
                return;
            }

            Session.Clear();
            Session.User = account.User;
            Session.Account = account.Account;
            Session.RoleNames.AddRange(AuthRepository.GetRoles(account.User.MaNguoiDung));
            foreach (var permission in AuthRepository.GetPermissions(account.User.MaNguoiDung))
                Session.Permissions.Add(permission);

            AuthRepository.TouchLogin(account.Account.MaTaiKhoan);
            AuditRepository.Write(account.User.MaNguoiDung, "DangNhap", "TaiKhoan: " + username,
                null, "Đăng nhập thành công");

            _view.DialogResult = DialogResult.OK;
            _view.Close();
        }
        catch (Exception ex)
        {
            _view.LblError.Text = "Lỗi đăng nhập: " + ex.Message;
        }
    }
}
