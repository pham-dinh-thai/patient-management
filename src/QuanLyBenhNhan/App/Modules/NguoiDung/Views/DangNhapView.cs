using QuanLyBenhNhan.App.Database;
using QuanLyBenhNhan.App.Modules.XacThucNguoiDung;

namespace QuanLyBenhNhan.App.Modules.NguoiDung.Views;

public sealed class DangNhapView : Form
{
    private readonly TextBox _txtTenDangNhap = new();
    private readonly TextBox _txtMatKhau = new();
    private readonly CheckBox _chkHienMatKhau = new();
    private readonly Button _btnDangNhap = new();
    private readonly Button _btnThoat = new();
    private readonly Label _lblError = new();

    public DangNhapView()
    {
        InitForm();
    }

    private void InitForm()
    {
        Text = "Đăng nhập";
        Width = 520;
        Height = 390;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.White;

        var banner = new Panel
        {
            Dock = DockStyle.Top,
            Height = 92,
            BackColor = Color.FromArgb(0, 102, 204)
        };

        var heading = new Label
        {
            Text = "HỆ THỐNG QUẢN LÝ BỆNH NHÂN\nTRONG BỆNH VIỆN",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 12F, FontStyle.Bold)
        };
        banner.Controls.Add(heading);

        var body = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(34, 18, 34, 16),
            BackColor = Color.White
        };

        var group = new GroupBox
        {
            Text = "Thông tin đăng nhập",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9F, FontStyle.Regular),
            Padding = new Padding(8)
        };

        var table = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 5,
            Padding = new Padding(8, 8, 8, 8)
        };
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 118));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
        table.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        table.Controls.Add(new Label
        {
            Text = "Tên đăng nhập:",
            AutoSize = true,
            Margin = new Padding(2, 11, 4, 0),
            ForeColor = Color.FromArgb(64, 64, 64)
        }, 0, 0);

        _txtTenDangNhap.Dock = DockStyle.Fill;
        _txtTenDangNhap.Margin = new Padding(0, 8, 0, 4);
        _txtTenDangNhap.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        table.Controls.Add(_txtTenDangNhap, 1, 0);

        table.Controls.Add(new Label
        {
            Text = "Mật khẩu:",
            AutoSize = true,
            Margin = new Padding(2, 11, 4, 0),
            ForeColor = Color.FromArgb(64, 64, 64)
        }, 0, 1);

        _txtMatKhau.Dock = DockStyle.Fill;
        _txtMatKhau.Margin = new Padding(0, 8, 0, 4);
        _txtMatKhau.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        _txtMatKhau.UseSystemPasswordChar = true;
        table.Controls.Add(_txtMatKhau, 1, 1);

        _chkHienMatKhau.Text = "Hiện mật khẩu";
        _chkHienMatKhau.AutoSize = true;
        _chkHienMatKhau.ForeColor = Color.FromArgb(64, 64, 64);
        _chkHienMatKhau.Margin = new Padding(0, 1, 0, 0);
        _chkHienMatKhau.CheckedChanged += (_, _) =>
            _txtMatKhau.UseSystemPasswordChar = !_chkHienMatKhau.Checked;
        table.Controls.Add(_chkHienMatKhau, 1, 2);

        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            Padding = new Padding(36, 5, 0, 0)
        };

        _btnDangNhap.Text = "Đăng nhập";
        _btnDangNhap.Width = 125;
        _btnDangNhap.Height = 34;
        _btnDangNhap.BackColor = Color.FromArgb(0, 102, 204);
        _btnDangNhap.ForeColor = Color.White;
        _btnDangNhap.FlatStyle = FlatStyle.Flat;
        _btnDangNhap.FlatAppearance.BorderSize = 0;
        _btnDangNhap.Cursor = Cursors.Hand;
        _btnDangNhap.Click += (_, _) => DangNhap();

        _btnThoat.Text = "Thoát";
        _btnThoat.Width = 100;
        _btnThoat.Height = 34;
        _btnThoat.FlatStyle = FlatStyle.Flat;
        _btnThoat.Cursor = Cursors.Hand;
        _btnThoat.Click += (_, _) =>
        {
            DialogResult = DialogResult.Cancel;
            Close();
        };

        buttons.Controls.Add(_btnDangNhap);
        buttons.Controls.Add(_btnThoat);
        table.Controls.Add(buttons, 0, 3);
        table.SetColumnSpan(buttons, 2);

        _lblError.Text = "";
        _lblError.ForeColor = Color.FromArgb(192, 57, 43);
        _lblError.AutoSize = false;
        _lblError.Dock = DockStyle.Fill;
        _lblError.TextAlign = ContentAlignment.TopLeft;
        table.Controls.Add(_lblError, 0, 4);
        table.SetColumnSpan(_lblError, 2);

        group.Controls.Add(table);
        body.Controls.Add(group);

        Controls.Add(body);
        Controls.Add(banner);

        AcceptButton = _btnDangNhap;
        CancelButton = _btnThoat;
    }

    private void DangNhap()
    {
        _lblError.Text = "";

        try
        {
            var db = new DatabaseConnection();
            var controller = new XacThucNguoiDungController(
                new XacThucNguoiDungService(
                    new XacThucNguoiDungRepository(db)
                )
            );

            var ok = controller.Login(new LoginDto(_txtTenDangNhap.Text.Trim(), _txtMatKhau.Text));
            if (!ok)
            {
                _lblError.Text = "Tên đăng nhập hoặc mật khẩu không đúng.";
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            _lblError.Text = ex.Message;
        }
    }
}
