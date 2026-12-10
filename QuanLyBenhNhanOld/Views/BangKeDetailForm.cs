using QuanLyBenhNhan.Common;
using QuanLyBenhNhan.Data;
using QuanLyBenhNhan.Models;
using QuanLyBenhNhan.Views.Base;

namespace QuanLyBenhNhan.Views;

/// <summary>Chi tiết bảng kê chi phí: thêm/sửa/xóa dịch vụ, chốt và hủy bảng kê.</summary>
public sealed class BangKeDetailForm : Form
{
    private readonly string _maBangKe;
    private readonly DataGridView _grid;
    private readonly Label _infoLabel;
    private readonly Label _totalsLabel;
    private readonly Button _addButton;
    private readonly Button _editButton;
    private readonly Button _deleteButton;
    private readonly Button _closeButton;
    private readonly Button _cancelButton;
    private bool _loading;
    private BangKeRow? _header;

    public BangKeDetailForm(string maBangKe)
    {
        _maBangKe = maBangKe;
        Text = "Chi tiết bảng kê chi phí";
        Width = 1140;
        Height = 720;
        MinimumSize = new Size(920, 560);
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
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 92));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
        Controls.Add(root);

        var header = new Panel { Dock = DockStyle.Fill, BackColor = AppTheme.Background };
        var title = AppTheme.TitleLabel("Bảng kê chi phí " + maBangKe);
        title.Location = new Point(0, 2);
        header.Controls.Add(title);
        _infoLabel = new Label
        {
            AutoSize = false,
            Dock = DockStyle.Bottom,
            Height = 54,
            ForeColor = AppTheme.MutedText,
            Font = AppTheme.FontRegular
        };
        header.Controls.Add(_infoLabel);
        root.Controls.Add(header, 0, 0);

        var listGroup = AppTheme.Group("Chi tiết dịch vụ");
        listGroup.Dock = DockStyle.Fill;
        _grid = AppTheme.NewGrid();
        _grid.SelectionChanged += (_, _) => { if (!_loading) UpdateButtons(); };
        _grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "Mã chi tiết", DataPropertyName = nameof(ChiTietRow.MaChiTiet), Width = 120
        });
        _grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "Dịch vụ", DataPropertyName = nameof(ChiTietRow.TenDichVu), Width = 300,
            AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        });
        _grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "Số lượng", DataPropertyName = nameof(ChiTietRow.SoLuong), Width = 90,
            DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleRight }
        });
        _grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "Đơn giá", DataPropertyName = nameof(ChiTietRow.DonGia), Width = 130,
            DefaultCellStyle = { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight }
        });
        _grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "Thành tiền", DataPropertyName = nameof(ChiTietRow.ThanhTien), Width = 140,
            DefaultCellStyle = { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight }
        });
        _grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "BHYT", DataPropertyName = nameof(ChiTietRow.BHYTText), Width = 80,
            DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter }
        });
        listGroup.Controls.Add(_grid);
        root.Controls.Add(listGroup, 0, 1);

        _totalsLabel = new Label
        {
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleRight,
            Font = AppTheme.FontBold,
            ForeColor = AppTheme.PrimaryDark
        };
        root.Controls.Add(_totalsLabel, 0, 2);

        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false
        };
        root.Controls.Add(buttons, 0, 3);

        _addButton = AppTheme.PrimaryButton("Thêm dịch vụ", 130);
        _addButton.Height = 34;
        _addButton.Click += (_, _) => AddDetail();
        buttons.Controls.Add(_addButton);

        _editButton = AppTheme.MakeButton("Sửa dòng", null, null, 110);
        _editButton.Height = 34;
        _editButton.Click += (_, _) => EditDetail();
        buttons.Controls.Add(_editButton);

        _deleteButton = AppTheme.DangerButton("Xóa dòng", 105);
        _deleteButton.Height = 34;
        _deleteButton.Click += (_, _) => DeleteDetail();
        buttons.Controls.Add(_deleteButton);

        _closeButton = AppTheme.SuccessButton("Chốt bảng kê", 130);
        _closeButton.Height = 34;
        _closeButton.Click += (_, _) => CloseSheet();
        buttons.Controls.Add(_closeButton);

        _cancelButton = AppTheme.DangerButton("Hủy bảng kê", 125);
        _cancelButton.Height = 34;
        _cancelButton.Click += (_, _) => CancelSheet();
        buttons.Controls.Add(_cancelButton);

        var close = AppTheme.MakeButton("Đóng", null, null, 100);
        close.Height = 34;
        close.Margin = new Padding(20, 0, 0, 0);
        close.Click += (_, _) => Close();
        buttons.Controls.Add(close);

        Load += (_, _) => LoadData();
    }

    public void LoadData()
    {
        try
        {
            _loading = true;
            _header = BangKeRepository.GetRow(_maBangKe)
                      ?? throw new BusinessException("Bảng kê không tồn tại.");
            var details = BangKeRepository.Details(_maBangKe);
            _grid.DataSource = null;
            _grid.DataSource = details;
            _infoLabel.Text =
                $"Bệnh nhân: {_header.HoTenBenhNhan} ({_header.MaBenhNhan})    " +
                $"Đợt điều trị: {_header.MaDotDieuTri}    Ngày lập: {Ui.Date(_header.NgayLap)}    " +
                $"Người lập: {_header.TenNguoiLap}    Trạng thái: {_header.TrangThaiText}";
            _totalsLabel.Text =
                $"Tổng chi phí: {Ui.Money(_header.TongChiPhi)}    |    " +
                $"Chi phí BHYT: {Ui.Money(_header.ChiPhiBHYT)}    |    " +
                $"Bệnh nhân trả: {Ui.Money(_header.ChiPhiBenhNhan)}";
            UpdateButtons();
        }
        catch (BusinessException ex)
        {
            MessageBox.Show(this, ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, "Không tải được bảng kê.\n" + ex.Message, "Lỗi",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            _loading = false;
        }
    }

    private void UpdateButtons()
    {
        var editable = _header is { TrangThai: TT.ChuaChot };
        var canThem = Session.Has(Modules.BangKe, nameof(HanhDongQuyen.Them))
                      || Session.Has(Modules.BangKe, nameof(HanhDongQuyen.Sua));
        var canSua = Session.Has(Modules.BangKe, nameof(HanhDongQuyen.Sua));
        var canXoa = Session.Has(Modules.BangKe, nameof(HanhDongQuyen.Xoa))
                     || Session.Has(Modules.BangKe, nameof(HanhDongQuyen.Sua));
        _addButton.Enabled = editable && canThem;
        _editButton.Enabled = editable && canSua && _grid.CurrentRow is not null;
        _deleteButton.Enabled = editable && canXoa && _grid.CurrentRow is not null;
        _closeButton.Enabled = editable;
        _cancelButton.Enabled = _header is { TrangThai: not TT.DaHuy };
    }

    private void AddDetail()
    {
        if (_header is null)
            return;
        if (_header.TrangThai == TT.DaChot)
        {
            ShowInfo("Bảng kê đã chốt, không thể thêm dịch vụ.");
            return;
        }

        var services = DichVuRepository.Lookup();
        var fields = new List<FieldSpec>
        {
            new()
            {
                Key = "dichVu", Label = "Dịch vụ", Kind = FieldKind.Combo, Width = 420, FullRow = true,
                Items = () => services
            },
            new() { Key = "soLuong", Label = "Số lượng", Kind = FieldKind.Number, Width = 150 },
            new() { Key = "donGia", Label = "Đơn giá (bỏ trống = giá dịch vụ)", Kind = FieldKind.Number, Width = 200 },
            new()
            {
                Key = "bhyt", Label = "Trong phạm vi BHYT", Kind = FieldKind.Check,
                DefaultText = "Tính vào chi phí BHYT"
            }
        };
        using var dialog = new EntryForm("Thêm dịch vụ vào bảng kê", fields, values =>
        {
            if (Vals.Str(values, "dichVu") is null)
                return "Vui lòng chọn dịch vụ.";
            if (Vals.Int(values, "soLuong") <= 0)
                return "Số lượng phải lớn hơn 0.";
            return null;
        });
        dialog.SetValues(ControllerValues(("soLuong", 1), ("bhyt", true)));
        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        var values = dialog.Values;
        var maDichVu = Vals.Str(values, "dichVu")!;
        var service = services.FirstOrDefault(s => s.Id == maDichVu)?.Tag as DichVu;
        var price = Vals.DecOrNull(values, "donGia") ?? service?.DonGia;
        var bhyt = Vals.Bool(values, "bhyt");
        BangKeRepository.AddDetail(_maBangKe, maDichVu, Vals.Int(values, "soLuong"), price, bhyt);
        ControllerLog("ThemChiTietBangKe", "BangKe: " + _maBangKe, null, maDichVu);
        LoadData();
    }

    private void EditDetail()
    {
        if (_grid.CurrentRow?.DataBoundItem is not ChiTietRow detail)
            return;
        if (_header is { TrangThai: TT.DaChot })
        {
            ShowInfo("Bảng kê đã chốt, không thể sửa chi tiết.");
            return;
        }

        var fields = new List<FieldSpec>
        {
            new() { Key = "dichVu", Label = "Dịch vụ", Kind = FieldKind.ReadOnly, Width = 380, FullRow = true },
            new() { Key = "soLuong", Label = "Số lượng", Kind = FieldKind.Number, Width = 150 },
            new() { Key = "donGia", Label = "Đơn giá", Kind = FieldKind.Number, Width = 180 },
            new() { Key = "bhyt", Label = "Trong phạm vi BHYT", Kind = FieldKind.Check }
        };
        using var dialog = new EntryForm("Sửa chi tiết bảng kê", fields, values =>
        {
            if (Vals.Int(values, "soLuong") <= 0)
                return "Số lượng phải lớn hơn 0.";
            if (Vals.Dec(values, "donGia") < 0)
                return "Đơn giá không hợp lệ.";
            return null;
        });
        dialog.SetValues(ControllerValues(
            ("dichVu", detail.TenDichVu), ("soLuong", detail.SoLuong), ("donGia", detail.DonGia),
            ("bhyt", detail.TrongPhamViBHYT)));
        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        var values = dialog.Values;
        BangKeRepository.UpdateDetail(detail.MaChiTiet, Vals.Int(values, "soLuong"),
            Vals.Dec(values, "donGia"), Vals.Bool(values, "bhyt"));
        ControllerLog("SuaChiTietBangKe", "ChiTiet: " + detail.MaChiTiet, detail.ThanhTien.ToString("0"),
            (Vals.Int(values, "soLuong") * Vals.Dec(values, "donGia")).ToString("0"));
        LoadData();
    }

    private void DeleteDetail()
    {
        if (_grid.CurrentRow?.DataBoundItem is not ChiTietRow detail)
            return;
        if (_header is { TrangThai: TT.DaChot })
        {
            ShowInfo("Bảng kê đã chốt, không thể xóa chi tiết.");
            return;
        }
        if (MessageBox.Show(this, $"Xóa dịch vụ \"{detail.TenDichVu}\" khỏi bảng kê?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;
        BangKeRepository.DeleteDetail(detail.MaChiTiet);
        ControllerLog("XoaChiTietBangKe", "ChiTiet: " + detail.MaChiTiet, detail.TenDichVu, null);
        LoadData();
    }

    private void CloseSheet()
    {
        if (_header is null || _header.TrangThai == TT.DaChot)
            return;
        if (MessageBox.Show(this,
                "Chốt bảng kê chi phí? Sau khi chốt sẽ không thể thêm/sửa/xóa chi tiết.",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;
        BangKeRepository.Close(_maBangKe);
        ControllerLog("ChotBangKe", "BangKe: " + _maBangKe, TT.ChuaChot, TT.DaChot);
        LoadData();
        ShowInfo("Đã chốt bảng kê. Bạn có thể lập hoá đơn viện phí.");
    }

    private void CancelSheet()
    {
        if (MessageBox.Show(this,
                "Hủy bảng kê chi phí? Bảng kê sẽ không còn được dùng để lập hoá đơn.",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;
        BangKeRepository.Cancel(_maBangKe, "Hủy bảng kê");
        ControllerLog("HuyBangKe", "BangKe: " + _maBangKe, _header?.TrangThai, TT.DaHuy);
        LoadData();
    }

    private void ShowInfo(string message) =>
        MessageBox.Show(this, message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

    private static Dictionary<string, object?> ControllerValues(params (string Key, object? Value)[] values)
    {
        var result = new Dictionary<string, object?>();
        foreach (var (key, value) in values)
            result[key] = value;
        return result;
    }

    private static void ControllerLog(string action, string target, object? before, object? after) =>
        AuditRepository.Write(Session.UserId, action, target, before?.ToString(), after?.ToString());
}
