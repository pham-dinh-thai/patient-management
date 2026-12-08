using QuanLyBenhNhan.Common;
using QuanLyBenhNhan.Models;

namespace QuanLyBenhNhan.Views;

public sealed class MainForm : Form
{
    public bool LogoutRequested { get; private set; }

    public Button BtnPatients { get; }
    public Button BtnAdmissions { get; }
    public Button BtnDischarges { get; }
    public Button BtnReports { get; }
    public Button BtnAdvances { get; }
    public Button BtnCostSheets { get; }
    public Button BtnInvoices { get; }
    public Button BtnUsers { get; }
    public Button BtnPermissions { get; }
    public Button BtnAudit { get; }
    public Button BtnServices { get; }
    public Button BtnDepartments { get; }
    public Button BtnRooms { get; }
    public Button BtnBeds { get; }
    public Button BtnPayerTypes { get; }
    public Button BtnLogout { get; }

    public MainForm()
    {
        Text = "Hệ thống quản lý bệnh nhân";
        WindowState = FormWindowState.Maximized;
        MinimumSize = new Size(1100, 720);
        StartPosition = FormStartPosition.CenterScreen;
        AppTheme.Apply(this);
        Icon = SystemIcons.Application;

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            BackColor = AppTheme.Background
        };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 96));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        Controls.Add(root);

        // Top navigation
        var top = new Panel { Dock = DockStyle.Fill, BackColor = AppTheme.PrimaryDark, Padding = new Padding(14, 8, 14, 8) };
        root.Controls.Add(top, 0, 0);
        var nav = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            BackColor = Color.Transparent
        };
        top.Controls.Add(nav);

        nav.Controls.Add(NavLabel("Hệ thống quản lý bệnh nhân", true));
        nav.Controls.Add(NavButton("Hệ thống"));
        nav.Controls.Add(NavButton("Tiếp nhận"));
        nav.Controls.Add(NavButton("Điều trị"));
        nav.Controls.Add(NavButton("Báo cáo thống kê"));
        nav.Controls.Add(NavButton("Quản trị danh mục"));

        var right = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            Width = 320,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            BackColor = Color.Transparent
        };
        top.Controls.Add(right);
        BtnLogout = NavButton("Đăng xuất");
        BtnLogout.Click += (_, _) =>
        {
            if (MessageBox.Show(this, "Bạn có chắc muốn đăng xuất?", "Xác nhận",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                LogoutRequested = true;
                Close();
            }
        };
        right.Controls.Add(BtnLogout);
        var userLabel = new Label
        {
            Text = Session.UserName + "\n" + Session.RoleText,
            AutoSize = false,
            Width = 210,
            Height = 34,
            ForeColor = Color.White,
            TextAlign = ContentAlignment.MiddleRight,
            Font = AppTheme.FontSmall
        };
        right.Controls.Add(userLabel);

        // Hero
        var hero = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(24, 14, 24, 10) };
        root.Controls.Add(hero, 0, 1);
        var heroTitle = new Label
        {
            Text = "GIAO DIỆN CHÍNH CỦA ỨNG DỤNG QUẢN LÝ BỆNH NHÂN",
            Dock = DockStyle.Top,
            Height = 38,
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Segoe UI", 16F, FontStyle.Bold),
            ForeColor = AppTheme.PrimaryDark
        };
        hero.Controls.Add(heroTitle);
        var heroSub = new Label
        {
            Text = "Chọn một chức năng bên dưới. Menu được hiển thị theo quyền của tài khoản đang đăng nhập.",
            Dock = DockStyle.Top,
            Height = 28,
            TextAlign = ContentAlignment.MiddleLeft,
            ForeColor = AppTheme.MutedText
        };
        hero.Controls.Add(heroSub);
        heroSub.BringToFront();
        heroTitle.BringToFront();

        // Dashboard
        var content = new Panel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            Padding = new Padding(16, 8, 16, 16),
            BackColor = AppTheme.Background
        };
        root.Controls.Add(content, 0, 2);

        var cards = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            ColumnCount = 2,
            RowCount = 2,
            Padding = new Padding(0)
        };
        cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        cards.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        cards.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        content.Controls.Add(cards);

        var reception = GroupCard("Nhân viên tiếp nhận");
        BtnPatients = FunctionButton("Quản lý bệnh nhân", Modules.BenhNhan);
        BtnAdmissions = FunctionButton("Quản lý phiếu nhập viện", Modules.PhieuNhap);
        reception.Controls.Add(BtnPatients);
        reception.Controls.Add(BtnAdmissions);

        var doctor = GroupCard("Bác sĩ & Ban quản lý");
        BtnDischarges = FunctionButton("Quản lý phiếu xuất viện", Modules.PhieuXuat);
        BtnReports = FunctionButton("Lập báo cáo thống kê", Modules.BaoCao);
        BtnCostSheets = FunctionButton("Quản lý bảng kê chi phí", Modules.BangKe);
        doctor.Controls.Add(BtnDischarges);
        doctor.Controls.Add(BtnReports);
        doctor.Controls.Add(BtnCostSheets);

        var cashier = GroupCard("Thu ngân");
        BtnAdvances = FunctionButton("Quản lý phiếu thu tạm ứng", Modules.TamUng);
        BtnInvoices = FunctionButton("Quản lý hoá đơn viện phí", Modules.HoaDon);
        cashier.Controls.Add(BtnAdvances);
        cashier.Controls.Add(BtnInvoices);

        var admin = GroupCard("Quản trị viên hệ thống");
        BtnUsers = FunctionButton("Quản lý người dùng", Modules.NguoiDung);
        BtnPermissions = FunctionButton("Phân quyền người dùng", Modules.PhanQuyen);
        BtnAudit = FunctionButton("Theo dõi nhật ký hoạt động", Modules.NhatKy);
        BtnServices = FunctionButton("Quản lý dịch vụ", Modules.DichVu);
        BtnDepartments = FunctionButton("Quản lý khoa", Modules.Khoa);
        BtnRooms = FunctionButton("Quản lý phòng", Modules.Phong);
        BtnBeds = FunctionButton("Quản lý giường", Modules.Giuong);
        BtnPayerTypes = FunctionButton("Quản lý đối tượng thanh toán", Modules.LoaiDoiTuong);
        admin.Controls.Add(BtnUsers);
        admin.Controls.Add(BtnPermissions);
        admin.Controls.Add(BtnAudit);
        admin.Controls.Add(BtnServices);
        admin.Controls.Add(BtnDepartments);
        admin.Controls.Add(BtnRooms);
        admin.Controls.Add(BtnBeds);
        admin.Controls.Add(BtnPayerTypes);

        cards.Controls.Add(reception, 0, 0);
        cards.Controls.Add(doctor, 1, 0);
        cards.Controls.Add(cashier, 0, 1);
        cards.Controls.Add(admin, 1, 1);

        ApplyPermissions();
    }

    private void ApplyPermissions()
    {
        SetVisible(BtnPatients, Modules.BenhNhan);
        SetVisible(BtnAdmissions, Modules.PhieuNhap);
        SetVisible(BtnDischarges, Modules.PhieuXuat);
        SetVisible(BtnReports, Modules.BaoCao);
        SetVisible(BtnCostSheets, Modules.BangKe);
        SetVisible(BtnAdvances, Modules.TamUng);
        SetVisible(BtnInvoices, Modules.HoaDon);
        SetVisible(BtnUsers, Modules.NguoiDung);
        SetVisible(BtnPermissions, Modules.PhanQuyen);
        SetVisible(BtnAudit, Modules.NhatKy);
        SetVisible(BtnServices, Modules.DichVu);
        SetVisible(BtnDepartments, Modules.Khoa);
        SetVisible(BtnRooms, Modules.Phong);
        SetVisible(BtnBeds, Modules.Giuong);
        SetVisible(BtnPayerTypes, Modules.LoaiDoiTuong);
    }

    private static void SetVisible(Button button, string module) =>
        button.Visible = Session.HasAny(module);

    private static Label NavLabel(string text, bool bold) => new()
    {
        Text = text,
        AutoSize = true,
        ForeColor = Color.White,
        Font = new Font("Segoe UI", bold ? 12F : 10F, bold ? FontStyle.Bold : FontStyle.Regular),
        Margin = new Padding(4, 8, 22, 0)
    };

    private static Button NavButton(string text)
    {
        var button = new Button
        {
            Text = text,
            AutoSize = true,
            Height = 30,
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.Transparent,
            ForeColor = Color.White,
            Font = AppTheme.FontRegular,
            Margin = new Padding(2, 3, 8, 3),
            Cursor = Cursors.Hand
        };
        button.FlatAppearance.BorderSize = 0;
        button.FlatAppearance.MouseOverBackColor = AppTheme.Primary;
        return button;
    }

    private static FlowLayoutPanel GroupCard(string title)
    {
        var card = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            BackColor = Color.White,
            Margin = new Padding(6),
            Padding = new Padding(14, 10, 14, 10),
            MinimumSize = new Size(500, 10)
        };
        card.Controls.Add(new Label
        {
            Text = title,
            AutoSize = true,
            Font = AppTheme.FontSubtitle,
            ForeColor = AppTheme.PrimaryDark,
            Margin = new Padding(0, 0, 0, 6)
        });
        return card;
    }

    private static Button FunctionButton(string text, string module)
    {
        var button = new Button
        {
            Text = text,
            Width = 440,
            Height = 38,
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(242, 247, 252),
            ForeColor = AppTheme.TextColor,
            Font = AppTheme.FontRegular,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(12, 0, 0, 0),
            Margin = new Padding(0, 0, 0, 6),
            Cursor = Cursors.Hand,
            Tag = module
        };
        button.FlatAppearance.BorderSize = 1;
        button.FlatAppearance.BorderColor = AppTheme.Border;
        button.FlatAppearance.MouseOverBackColor = Color.FromArgb(220, 235, 248);
        return button;
    }
}
