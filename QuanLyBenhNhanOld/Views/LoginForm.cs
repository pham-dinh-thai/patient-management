using QuanLyBenhNhan.Common;

namespace QuanLyBenhNhan.Views;

public sealed class LoginForm : Form
{
    public TextBox TxtUsername { get; }
    public TextBox TxtPassword { get; }
    public CheckBox ChkShowPassword { get; }
    public Button BtnLogin { get; }
    public Button BtnExit { get; }
    public Label LblError { get; }

    public LoginForm()
    {
        Text = "Đăng nhập";
        Width = 520;
        Height = 392;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        AppTheme.Apply(this);
        BackColor = Color.White;

        var banner = new Panel
        {
            Dock = DockStyle.Top,
            Height = 92,
            BackColor = AppTheme.Primary
        };
        var heading = new Label
        {
            Text = "HỆ THỐNG QUẢN LÝ BỆNH NHÂN\nTRONG BỆNH VIỆN",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            ForeColor = Color.White,
            Font = AppTheme.FontBanner
        };
        banner.Controls.Add(heading);

        var body = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(34, 18, 34, 16),
            BackColor = Color.White
        };
        Controls.Add(body);
        Controls.Add(banner);

        var group = AppTheme.Group("Thông tin đăng nhập");
        group.Dock = DockStyle.Fill;
        body.Controls.Add(group);

        var table = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 6,
            Padding = new Padding(8, 8, 8, 8)
        };
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 118));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
        table.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 20));
        group.Controls.Add(table);

        table.Controls.Add(new Label
        {
            Text = "Tên đăng nhập:",
            AutoSize = true,
            Margin = new Padding(2, 11, 4, 0),
            ForeColor = AppTheme.MutedText
        }, 0, 0);
        TxtUsername = new TextBox { Dock = DockStyle.Fill, Margin = new Padding(0, 8, 0, 4), Font = AppTheme.FontRegular };
        table.Controls.Add(TxtUsername, 1, 0);

        table.Controls.Add(new Label
        {
            Text = "Mật khẩu:",
            AutoSize = true,
            Margin = new Padding(2, 11, 4, 0),
            ForeColor = AppTheme.MutedText
        }, 0, 1);
        TxtPassword = new TextBox
        {
            Dock = DockStyle.Fill,
            PasswordChar = '●',
            Margin = new Padding(0, 8, 0, 4),
            Font = AppTheme.FontRegular
        };
        table.Controls.Add(TxtPassword, 1, 1);

        ChkShowPassword = new CheckBox
        {
            Text = "Hiện mật khẩu",
            AutoSize = true,
            ForeColor = AppTheme.MutedText,
            Cursor = Cursors.Hand,
            Margin = new Padding(0, 1, 0, 0)
        };
        ChkShowPassword.CheckedChanged += (_, _) =>
            TxtPassword.PasswordChar = ChkShowPassword.Checked ? '\0' : '●';
        table.Controls.Add(ChkShowPassword, 1, 2);

        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            Padding = new Padding(36, 5, 0, 0)
        };
        BtnLogin = AppTheme.PrimaryButton("Đăng nhập", 125);
        BtnLogin.Height = 34;
        BtnExit = AppTheme.MakeButton("Thoát", null, null, 100);
        BtnExit.Height = 34;
        buttons.Controls.Add(BtnLogin);
        buttons.Controls.Add(BtnExit);
        table.Controls.Add(buttons, 0, 3);
        table.SetColumnSpan(buttons, 2);

        LblError = new Label
        {
            Text = "",
            ForeColor = AppTheme.Danger,
            AutoSize = false,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.TopLeft
        };
        table.Controls.Add(LblError, 0, 4);
        table.SetColumnSpan(LblError, 2);

        var hint = new Label
        {
            Text = "Tài khoản demo: admin / Abc@123",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.BottomLeft,
            ForeColor = AppTheme.MutedText,
            Font = AppTheme.FontSmall
        };
        table.Controls.Add(hint, 0, 5);
        table.SetColumnSpan(hint, 2);

        AcceptButton = BtnLogin;
        CancelButton = BtnExit;
    }
}
