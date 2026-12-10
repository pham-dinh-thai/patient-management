using System.Drawing.Drawing2D;
using System.Drawing.Text;
using Microsoft.Win32;

namespace QuanLyBenhNhan.Common;

/// <summary>Bảng màu và kiểu điều khiển dùng chung, bám theo mockup trong báo cáo.</summary>
public static class AppTheme
{
    public static readonly Color Primary = Color.FromArgb(31, 111, 178);
    public static readonly Color PrimaryDark = Color.FromArgb(22, 78, 128);
    public static readonly Color Accent = Color.FromArgb(46, 134, 193);
    public static readonly Color Danger = Color.FromArgb(192, 57, 43);
    public static readonly Color Success = Color.FromArgb(39, 132, 89);
    public static readonly Color Background = Color.FromArgb(244, 246, 248);
    public static readonly Color Card = Color.White;
    public static readonly Color TextColor = Color.FromArgb(36, 52, 71);
    public static readonly Color MutedText = Color.FromArgb(100, 115, 130);
    public static readonly Color Border = Color.FromArgb(214, 222, 230);
    public static readonly Color GridHeader = Color.FromArgb(31, 111, 178);
    public static readonly Color GridAlt = Color.FromArgb(247, 250, 252);

    private static PrivateFontCollection? _privateFonts;

    public static FontFamily UiFontFamily { get; }
    public static string UiFontFamilyName { get; }
    public static Font FontRegular { get; }
    public static Font FontBold { get; }
    public static Font FontTitle { get; }
    public static Font FontSubtitle { get; }
    public static Font FontSmall { get; }
    public static Font FontBanner { get; }
    public static Font FontHero { get; }

    static AppTheme()
    {
        UiFontFamily = ResolveFontFamily(out var name);
        UiFontFamilyName = name;
        FontRegular = new Font(UiFontFamily, 10F, FontStyle.Regular);
        FontBold = new Font(UiFontFamily, 10F, FontStyle.Bold);
        FontTitle = new Font(UiFontFamily, 15F, FontStyle.Bold);
        FontSubtitle = new Font(UiFontFamily, 12F, FontStyle.Bold);
        FontSmall = new Font(UiFontFamily, 8.5F, FontStyle.Regular);
        FontBanner = new Font(UiFontFamily, 13F, FontStyle.Bold);
        FontHero = new Font(UiFontFamily, 16F, FontStyle.Bold);

        var logPath = Environment.GetEnvironmentVariable("QLBN_FONT_LOG");
        if (!string.IsNullOrWhiteSpace(logPath))
        {
            try
            {
                File.WriteAllText(logPath,
                    $"Wine={IsWine()}{Environment.NewLine}Family={name}{Environment.NewLine}");
            }
            catch
            {
                // chỉ là log chẩn đoán
            }
        }
    }

    /// <summary>
    /// Windows dùng Segoe UI. Khi chạy bằng Wine (máy Linux) thì nạp DejaVu Sans
    /// đi kèm để hiển thị đủ dấu tiếng Việt, tránh lỗi font.
    /// </summary>
    private static FontFamily ResolveFontFamily(out string name)
    {
        if (IsWine())
        {
            var assets = Path.Combine(AppContext.BaseDirectory, "Assets");
            var regular = Path.Combine(assets, "DejaVuSans.ttf");
            var bold = Path.Combine(assets, "DejaVuSans-Bold.ttf");
            if (File.Exists(regular))
            {
                try
                {
                    _privateFonts = new PrivateFontCollection();
                    _privateFonts.AddFontFile(regular);
                    if (File.Exists(bold))
                        _privateFonts.AddFontFile(bold);
                    var family = _privateFonts.Families.FirstOrDefault(f =>
                                     f.Name.Contains("DejaVu Sans", StringComparison.OrdinalIgnoreCase))
                                 ?? _privateFonts.Families[0];
                    name = family.Name;
                    return family;
                }
                catch
                {
                    // thử các font cài sẵn bên dưới
                }
            }

            foreach (var candidate in new[] { "DejaVu Sans", "Noto Sans", "Liberation Sans", "Arial" })
            {
                var family = FontFamily.Families.FirstOrDefault(f =>
                    f.Name.Equals(candidate, StringComparison.OrdinalIgnoreCase));
                if (family is not null)
                {
                    name = family.Name;
                    return family;
                }
            }
        }

        var segoe = FontFamily.Families.FirstOrDefault(f =>
            f.Name.Equals("Segoe UI", StringComparison.OrdinalIgnoreCase));
        if (segoe is not null)
        {
            name = segoe.Name;
            return segoe;
        }

        var messageFont = SystemFonts.MessageBoxFont?.FontFamily;
        if (messageFont is not null)
        {
            name = messageFont.Name;
            return messageFont;
        }

        name = FontFamily.GenericSansSerif.Name;
        return FontFamily.GenericSansSerif;
    }

    private static bool IsWine()
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(@"Software\Wine");
            if (key is not null)
                return true;
        }
        catch
        {
            // không đọc được registry thì bỏ qua
        }

        return !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("WINEPREFIX"));
    }

    public static void Apply(Form form)
    {
        form.Font = FontRegular;
        form.BackColor = Background;
        form.ForeColor = TextColor;
    }

    public static Button MakeButton(string text, Color? back = null, Color? fore = null, int width = 130, int height = 34)
    {
        var button = new Button
        {
            Text = text,
            Width = width,
            Height = height,
            BackColor = back ?? Color.FromArgb(233, 238, 243),
            ForeColor = fore ?? TextColor,
            FlatStyle = FlatStyle.Flat,
            Font = FontBold,
            Cursor = Cursors.Hand,
            Margin = new Padding(0, 0, 0, 8),
            TextAlign = ContentAlignment.MiddleCenter
        };
        button.FlatAppearance.BorderSize = back is null ? 1 : 0;
        button.FlatAppearance.BorderColor = Border;
        button.FlatAppearance.MouseOverBackColor = back is null
            ? Color.FromArgb(220, 228, 236)
            : ControlPaint.Light(back.Value, 0.15f);
        return button;
    }

    public static Button PrimaryButton(string text, int width = 130) =>
        MakeButton(text, Primary, Color.White, width);

    public static Button DangerButton(string text, int width = 130) =>
        MakeButton(text, Danger, Color.White, width);

    public static Button SuccessButton(string text, int width = 130) =>
        MakeButton(text, Success, Color.White, width);

    public static Label TitleLabel(string text) => new()
    {
        Text = text,
        Font = FontTitle,
        ForeColor = PrimaryDark,
        AutoSize = true,
        Margin = new Padding(4, 0, 0, 4)
    };

    public static Label FieldLabel(string text) => new()
    {
        Text = text,
        Font = FontRegular,
        ForeColor = MutedText,
        AutoSize = true,
        Margin = new Padding(2, 6, 8, 0)
    };

    public static GroupBox Group(string text) => new()
    {
        Text = text,
        Font = FontSubtitle,
        ForeColor = PrimaryDark,
        BackColor = Card,
        Padding = new Padding(10),
        Margin = new Padding(0, 0, 0, 8)
    };

    public static DataGridView NewGrid()
    {
        var grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            BackgroundColor = Card,
            BorderStyle = BorderStyle.None,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            ReadOnly = true,
            MultiSelect = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoGenerateColumns = false,
            RowHeadersVisible = false,
            EnableHeadersVisualStyles = false,
            ColumnHeadersHeight = 34,
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
            RowTemplate = { Height = 28 },
            GridColor = Border
        };
        grid.ColumnHeadersDefaultCellStyle.BackColor = GridHeader;
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        grid.ColumnHeadersDefaultCellStyle.Font = FontBold;
        grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        grid.DefaultCellStyle.BackColor = Card;
        grid.DefaultCellStyle.ForeColor = TextColor;
        grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(210, 230, 247);
        grid.DefaultCellStyle.SelectionForeColor = TextColor;
        grid.AlternatingRowsDefaultCellStyle.BackColor = GridAlt;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        return grid;
    }

    public static TextBox TextBox(int width = 220) => new()
    {
        Width = width,
        Font = FontRegular,
        BorderStyle = BorderStyle.FixedSingle,
        Margin = new Padding(0, 3, 12, 3)
    };

    public static ComboBox Combo(int width = 220) => new()
    {
        Width = width,
        Font = FontRegular,
        DropDownStyle = ComboBoxStyle.DropDownList,
        Margin = new Padding(0, 3, 12, 3)
    };

    public static DateTimePicker DatePicker(int width = 150) => new()
    {
        Width = width,
        Font = FontRegular,
        Format = DateTimePickerFormat.Custom,
        CustomFormat = "dd/MM/yyyy",
        Margin = new Padding(0, 3, 12, 3)
    };

    public static Panel CardPanel() => new()
    {
        BackColor = Card,
        Padding = new Padding(16),
        Dock = DockStyle.Fill
    };

    public static void RoundRegion(Control control, int radius)
    {
        var path = new GraphicsPath();
        var r = new Rectangle(0, 0, control.Width, control.Height);
        int d = radius * 2;
        path.AddArc(r.X, r.Y, d, d, 180, 90);
        path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        control.Region = new Region(path);
    }
}
