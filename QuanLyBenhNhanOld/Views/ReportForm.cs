using System.Drawing.Printing;
using System.Text;
using QuanLyBenhNhan.Common;
using QuanLyBenhNhan.Data;
using QuanLyBenhNhan.Models;

namespace QuanLyBenhNhan.Views;

/// <summary>Màn hình lập báo cáo thống kê theo loại và khoảng thời gian.</summary>
public sealed class ReportForm : Form
{
    private readonly ComboBox _typeCombo;
    private readonly DateTimePicker _fromPicker;
    private readonly DateTimePicker _toPicker;
    private readonly DataGridView _grid;
    private readonly Label _summaryLabel;
    private readonly Label _statusLabel;
    private readonly Button _runButton;
    private readonly Button _exportButton;
    private readonly Button _printButton;
    private List<ReportRow> _rows = new();

    public ReportForm()
    {
        Text = "Báo cáo thống kê";
        Width = 1180;
        Height = 740;
        MinimumSize = new Size(980, 600);
        StartPosition = FormStartPosition.CenterParent;
        AppTheme.Apply(this);
        Icon = SystemIcons.Application;

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 4,
            Padding = new Padding(12),
            BackColor = AppTheme.Background
        };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 84));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));
        Controls.Add(root);

        var header = new Panel { Dock = DockStyle.Fill, BackColor = AppTheme.Background };
        var title = AppTheme.TitleLabel("Báo cáo thống kê");
        title.Location = new Point(0, 2);
        header.Controls.Add(title);
        root.Controls.Add(header, 0, 0);

        var filterGroup = AppTheme.Group("Điều kiện báo cáo");
        filterGroup.Dock = DockStyle.Fill;
        root.Controls.Add(filterGroup, 0, 1);

        var filters = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            Padding = new Padding(2, 4, 2, 2)
        };
        filterGroup.Controls.Add(filters);

        filters.Controls.Add(FilterLabel("Loại báo cáo:"));
        _typeCombo = AppTheme.Combo(220);
        _typeCombo.DataSource = ReportRepository.Types
            .Select(t => new LookupItem { Id = t.Code, Name = t.Name }).ToList();
        _typeCombo.DisplayMember = nameof(LookupItem.Name);
        _typeCombo.ValueMember = nameof(LookupItem.Id);
        filters.Controls.Add(_typeCombo);

        filters.Controls.Add(FilterLabel("Từ ngày:"));
        _fromPicker = AppTheme.DatePicker(150);
        _fromPicker.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        filters.Controls.Add(_fromPicker);

        filters.Controls.Add(FilterLabel("Đến ngày:"));
        _toPicker = AppTheme.DatePicker(150);
        _toPicker.Value = DateTime.Today;
        filters.Controls.Add(_toPicker);

        _runButton = AppTheme.PrimaryButton("Xem báo cáo", 130);
        _runButton.Height = 30;
        _runButton.Margin = new Padding(8, 2, 0, 0);
        _runButton.Click += (_, _) => RunReport();
        filters.Controls.Add(_runButton);

        var listGroup = AppTheme.Group("Kết quả báo cáo");
        listGroup.Dock = DockStyle.Fill;
        root.Controls.Add(listGroup, 0, 2);

        var listLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3
        };
        listLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
        listLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        listLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
        listGroup.Controls.Add(listLayout);

        _summaryLabel = new Label
        {
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Font = AppTheme.FontBold,
            ForeColor = AppTheme.PrimaryDark,
            Text = "Chưa có dữ liệu báo cáo."
        };
        listLayout.Controls.Add(_summaryLabel, 0, 0);

        _grid = AppTheme.NewGrid();
        _grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "Ngày lập", DataPropertyName = nameof(ReportRow.NgayLap), Width = 110,
            DefaultCellStyle = { Format = "dd/MM/yyyy" }
        });
        _grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "Mã chứng từ", DataPropertyName = nameof(ReportRow.MaChungTu), Width = 150
        });
        _grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "Loại nghiệp vụ", DataPropertyName = nameof(ReportRow.LoaiNghiepVu), Width = 150
        });
        _grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "Số tiền", DataPropertyName = nameof(ReportRow.SoTien), Width = 140,
            DefaultCellStyle = { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight }
        });
        _grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "Người lập", DataPropertyName = nameof(ReportRow.NguoiLap), Width = 190,
            AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        });
        _grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "Trạng thái", DataPropertyName = nameof(ReportRow.TrangThaiText), Width = 130
        });
        listLayout.Controls.Add(_grid, 0, 1);

        _statusLabel = new Label
        {
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleRight,
            ForeColor = AppTheme.MutedText,
            Font = AppTheme.FontSmall,
            Text = "0 bản ghi"
        };
        listLayout.Controls.Add(_statusLabel, 0, 2);

        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false
        };
        root.Controls.Add(buttons, 0, 3);

        _exportButton = AppTheme.SuccessButton("Xuất CSV", 120);
        _exportButton.Height = 34;
        _exportButton.Click += (_, _) => ExportCsv();
        buttons.Controls.Add(_exportButton);

        _printButton = AppTheme.MakeButton("In báo cáo", null, null, 120);
        _printButton.Height = 34;
        _printButton.Click += (_, _) => PrintReport();
        buttons.Controls.Add(_printButton);

        var close = AppTheme.MakeButton("Đóng", null, null, 100);
        close.Height = 34;
        close.Margin = new Padding(20, 0, 0, 0);
        close.Click += (_, _) => Close();
        buttons.Controls.Add(close);

        ApplyPermissions();
        Load += (_, _) => RunReport();
    }

    private void ApplyPermissions()
    {
        var canView = Session.Has(Modules.BaoCao, nameof(HanhDongQuyen.Xem));
        var canPrint = Session.Has(Modules.BaoCao, nameof(HanhDongQuyen.In));
        _runButton.Enabled = canView;
        _exportButton.Enabled = canView;
        _printButton.Enabled = canPrint;
    }

    private void RunReport()
    {
        var from = _fromPicker.Value.Date;
        var to = _toPicker.Value.Date;
        if (from > to)
        {
            MessageBox.Show(this, "Từ ngày không được lớn hơn đến ngày.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            var type = (_typeCombo.SelectedItem as LookupItem)?.Id ?? ReportRepository.Types[0].Code;
            _rows = ReportRepository.Build(type, from, to);
            var summary = ReportRepository.Summarize(_rows);
            _grid.DataSource = null;
            _grid.DataSource = _rows;
            _summaryLabel.Text =
                $"Tổng bản ghi: {summary.TongBanGhi}    |    Nhập viện: {summary.SoLuotNhap}    |    " +
                $"Xuất viện: {summary.SoLuotXuat}    |    Tổng tiền: {Ui.Money(summary.TongSoTien)}";
            _statusLabel.Text = $"{_rows.Count} bản ghi từ {Ui.Date(from)} đến {Ui.Date(to)}";
            AuditRepository.Write(Session.UserId, "XemBaoCao", $"BaoCao: {type} ({Ui.Date(from)} - {Ui.Date(to)})",
                null, $"{_rows.Count} bản ghi");
        }
        catch (BusinessException ex)
        {
            MessageBox.Show(this, ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, "Không lập được báo cáo.\n" + ex.Message, "Lỗi",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ExportCsv()
    {
        if (!Session.Has(Modules.BaoCao, nameof(HanhDongQuyen.Xem)))
        {
            MessageBox.Show(this, "Bạn không có quyền xuất báo cáo.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (_rows.Count == 0)
        {
            MessageBox.Show(this, "Không có dữ liệu để xuất.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Filter = "Tệp CSV (*.csv)|*.csv",
            FileName = $"BaoCao_{DateTime.Now:yyyyMMdd_HHmm}.csv",
            Title = "Xuất báo cáo ra CSV"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        try
        {
            var builder = new StringBuilder();
            builder.AppendLine("Ngày lập,Mã chứng từ,Loại nghiệp vụ,Số tiền,Người lập,Trạng thái");
            foreach (var row in _rows)
            {
                builder.AppendLine(string.Join(",",
                    Escape(row.NgayLap.ToString("dd/MM/yyyy")),
                    Escape(row.MaChungTu),
                    Escape(row.LoaiNghiepVu),
                    row.SoTien.ToString("0"),
                    Escape(row.NguoiLap),
                    Escape(row.TrangThaiText)));
            }
            File.WriteAllText(dialog.FileName, builder.ToString(), new UTF8Encoding(true));
            AuditRepository.Write(Session.UserId, "XuatBaoCao", "BaoCao", null, Path.GetFileName(dialog.FileName));
            MessageBox.Show(this, "Đã xuất báo cáo ra:\n" + dialog.FileName, "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, "Không xuất được tệp.\n" + ex.Message, "Lỗi",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void PrintReport()
    {
        if (!Session.Has(Modules.BaoCao, nameof(HanhDongQuyen.In)))
        {
            MessageBox.Show(this, "Bạn không có quyền in báo cáo.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (_rows.Count == 0)
        {
            MessageBox.Show(this, "Không có dữ liệu để in.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var lines = new List<string>
        {
            "BÁO CÁO THỐNG KÊ - " + ((_typeCombo.SelectedItem as LookupItem)?.Name ?? ""),
            $"Từ ngày {Ui.Date(_fromPicker.Value)} đến ngày {Ui.Date(_toPicker.Value)}",
            $"Người lập: {Session.UserName} - Thời điểm: {Ui.DateTimeText(DateTime.Now)}",
            new string('-', 100)
        };
        lines.AddRange(_rows.Select(r =>
            $"{r.NgayLap:dd/MM/yyyy}  {r.MaChungTu,-16}  {r.LoaiNghiepVu,-18}  " +
            $"{Ui.Money(r.SoTien),16}  {r.NguoiLap,-25}  {r.TrangThaiText}"));
        var summary = ReportRepository.Summarize(_rows);
        lines.Add(new string('-', 100));
        lines.Add($"Tổng bản ghi: {summary.TongBanGhi} | Nhập viện: {summary.SoLuotNhap} | " +
                  $"Xuất viện: {summary.SoLuotXuat} | Tổng tiền: {Ui.Money(summary.TongSoTien)}");

        using var doc = new PrintDocument { DocumentName = "Bao cao thong ke" };
        var index = 0;
        doc.PrintPage += (_, e) =>
        {
            var font = new Font(AppTheme.UiFontFamily, 8.5F);
            var y = e.MarginBounds.Top;
            while (index < lines.Count && y < e.MarginBounds.Bottom - 16)
            {
                e.Graphics!.DrawString(lines[index], font, Brushes.Black, e.MarginBounds.Left, y);
                y += 16;
                index++;
            }
            e.HasMorePages = index < lines.Count;
        };
        using var dialog = new PrintDialog { Document = doc };
        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            doc.Print();
            AuditRepository.Write(Session.UserId, "InBaoCao", "BaoCao", null, $"{_rows.Count} bản ghi");
        }
    }

    private static Label FilterLabel(string text) => new()
    {
        Text = text,
        AutoSize = true,
        ForeColor = AppTheme.MutedText,
        Margin = new Padding(4, 8, 2, 0)
    };

    private static string Escape(string? value) =>
        "\"" + (value ?? "").Replace("\"", "\"\"") + "\"";
}
