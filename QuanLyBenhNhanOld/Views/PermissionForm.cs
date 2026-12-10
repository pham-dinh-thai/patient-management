using QuanLyBenhNhan.Common;
using QuanLyBenhNhan.Data;
using QuanLyBenhNhan.Models;

namespace QuanLyBenhNhan.Views;

/// <summary>Ma trận phân quyền theo vai trò: chức năng × hành động.</summary>
public sealed class PermissionForm : Form
{
    private static readonly string[] Actions =
    {
        nameof(HanhDongQuyen.Xem), nameof(HanhDongQuyen.Them), nameof(HanhDongQuyen.Sua),
        nameof(HanhDongQuyen.Xoa), nameof(HanhDongQuyen.Duyet), nameof(HanhDongQuyen.In)
    };

    private readonly ComboBox _roleCombo;
    private readonly Label _roleInfo;
    private readonly DataGridView _grid;
    private readonly Button _saveButton;
    private readonly Button _allButton;
    private readonly Button _noneButton;
    private List<Quyen> _permissions = new();
    private Dictionary<string, string> _permissionIds = new(StringComparer.OrdinalIgnoreCase);
    private bool _loading;

    public PermissionForm()
    {
        Text = "Phân quyền người dùng";
        Width = 1000;
        Height = 700;
        MinimumSize = new Size(860, 560);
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
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 74));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        Controls.Add(root);

        var header = new Panel { Dock = DockStyle.Fill, BackColor = AppTheme.Background };
        var title = AppTheme.TitleLabel("Phân quyền người dùng");
        title.Location = new Point(0, 2);
        header.Controls.Add(title);
        root.Controls.Add(header, 0, 0);

        var roleGroup = AppTheme.Group("Vai trò");
        roleGroup.Dock = DockStyle.Fill;
        root.Controls.Add(roleGroup, 0, 1);

        var rolePanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            Padding = new Padding(2, 4, 2, 2)
        };
        roleGroup.Controls.Add(rolePanel);

        rolePanel.Controls.Add(new Label
        {
            Text = "Chọn vai trò:",
            AutoSize = true,
            ForeColor = AppTheme.MutedText,
            Margin = new Padding(4, 8, 4, 0)
        });
        _roleCombo = AppTheme.Combo(280);
        _roleCombo.DataSource = UserRepository.Roles();
        _roleCombo.DisplayMember = nameof(LookupItem.Name);
        _roleCombo.ValueMember = nameof(LookupItem.Id);
        _roleCombo.SelectedIndexChanged += (_, _) =>
        {
            if (!_loading)
                LoadMatrix();
        };
        rolePanel.Controls.Add(_roleCombo);

        _roleInfo = new Label
        {
            AutoSize = true,
            ForeColor = AppTheme.PrimaryDark,
            Font = AppTheme.FontRegular,
            Margin = new Padding(16, 8, 0, 0)
        };
        rolePanel.Controls.Add(_roleInfo);

        var gridGroup = AppTheme.Group("Ma trận quyền (tích chọn hành động được phép)");
        gridGroup.Dock = DockStyle.Fill;
        root.Controls.Add(gridGroup, 0, 2);

        _grid = AppTheme.NewGrid();
        _grid.ReadOnly = false;
        _grid.CurrentCellDirtyStateChanged += (_, _) =>
        {
            if (_grid.IsCurrentCellDirty)
                _grid.CommitEdit(DataGridViewDataErrorContexts.Commit);
        };
        _grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "Chức năng", DataPropertyName = nameof(PermissionMatrixRow.TenChucNang),
            Width = 360, ReadOnly = true, AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        });
        _grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "Mã chức năng", DataPropertyName = nameof(PermissionMatrixRow.MaChucNang),
            Width = 160, ReadOnly = true, Visible = false
        });
        foreach (var action in Actions)
        {
            _grid.Columns.Add(new DataGridViewCheckBoxColumn
            {
                HeaderText = ActionText.Text(action),
                DataPropertyName = action,
                Width = 90,
                ReadOnly = false
            });
        }
        gridGroup.Controls.Add(_grid);

        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false
        };
        root.Controls.Add(buttons, 0, 3);

        _saveButton = AppTheme.PrimaryButton("Lưu phân quyền", 140);
        _saveButton.Height = 34;
        _saveButton.Click += (_, _) => SaveMatrix();
        buttons.Controls.Add(_saveButton);

        _allButton = AppTheme.MakeButton("Chọn tất cả", null, null, 120);
        _allButton.Height = 34;
        _allButton.Click += (_, _) => SetAll(true);
        buttons.Controls.Add(_allButton);

        _noneButton = AppTheme.MakeButton("Bỏ chọn tất cả", null, null, 120);
        _noneButton.Height = 34;
        _noneButton.Click += (_, _) => SetAll(false);
        buttons.Controls.Add(_noneButton);

        var close = AppTheme.MakeButton("Đóng", null, null, 100);
        close.Height = 34;
        close.Margin = new Padding(20, 0, 0, 0);
        close.Click += (_, _) => Close();
        buttons.Controls.Add(close);

        if (!Session.Has(Modules.PhanQuyen, nameof(HanhDongQuyen.Sua)))
        {
            _saveButton.Enabled = false;
            _allButton.Enabled = false;
            _noneButton.Enabled = false;
        }

        Load += (_, _) => LoadPermissions();
    }

    private void LoadPermissions()
    {
        try
        {
            _loading = true;
            _permissions = PermissionRepository.AllPermissions();
            _permissionIds = _permissions
                .GroupBy(q => q.MaChucNang + "|" + q.HanhDong, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => g.First().MaQuyen, StringComparer.OrdinalIgnoreCase);
            _loading = false;
            LoadMatrix();
        }
        catch (Exception ex)
        {
            _loading = false;
            MessageBox.Show(this, "Không tải được danh sách quyền.\n" + ex.Message, "Lỗi",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void LoadMatrix()
    {
        if (_roleCombo.SelectedItem is not LookupItem role)
            return;
        try
        {
            _loading = true;
            var granted = PermissionRepository.GetRolePermissionIds(role.Id);
            var rows = new List<PermissionMatrixRow>();
            foreach (var (code, name) in Modules.All)
            {
                var row = new PermissionMatrixRow { MaChucNang = code, TenChucNang = name };
                foreach (var action in Actions)
                {
                    if (_permissionIds.TryGetValue(code + "|" + action, out var maQuyen))
                    {
                        row.Set(action, granted.Contains(maQuyen));
                    }
                }
                rows.Add(row);
            }
            _grid.DataSource = null;
            _grid.DataSource = rows;
            _roleInfo.Text = $"Vai trò {role.Id}: {role.Name}";
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, "Không tải được phân quyền của vai trò.\n" + ex.Message, "Lỗi",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            _loading = false;
        }
    }

    private void SetAll(bool value)
    {
        if (_grid.DataSource is not List<PermissionMatrixRow> rows)
            return;
        foreach (var row in rows)
        {
            foreach (var action in Actions)
                row.Set(action, value);
        }
        _grid.DataSource = null;
        _grid.DataSource = rows;
    }

    private void SaveMatrix()
    {
        if (_roleCombo.SelectedItem is not LookupItem role)
            return;
        if (_grid.DataSource is not List<PermissionMatrixRow> rows)
            return;
        if (MessageBox.Show(this, $"Lưu phân quyền cho vai trò {role.Name}?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        try
        {
            var ids = new List<string>();
            foreach (var row in rows)
            {
                foreach (var action in Actions)
                {
                    if (!row.Get(action))
                        continue;
                    if (_permissionIds.TryGetValue(row.MaChucNang + "|" + action, out var maQuyen))
                        ids.Add(maQuyen);
                }
            }
            PermissionRepository.SaveRolePermissions(role.Id, ids);
            AuditRepository.Write(Session.UserId, "SuaPhanQuyen", "VaiTro: " + role.Id,
                null, ids.Count + " quyền");
            MessageBox.Show(this, $"Đã lưu {ids.Count} quyền cho vai trò {role.Name}.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, "Không lưu được phân quyền.\n" + ex.Message, "Lỗi",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}

public sealed class PermissionMatrixRow
{
    public string MaChucNang { get; set; } = "";
    public string TenChucNang { get; set; } = "";
    public bool Xem { get; set; }
    public bool Them { get; set; }
    public bool Sua { get; set; }
    public bool Xoa { get; set; }
    public bool Duyet { get; set; }
    public bool In { get; set; }

    public void Set(string action, bool value)
    {
        switch (action)
        {
            case nameof(HanhDongQuyen.Xem): Xem = value; break;
            case nameof(HanhDongQuyen.Them): Them = value; break;
            case nameof(HanhDongQuyen.Sua): Sua = value; break;
            case nameof(HanhDongQuyen.Xoa): Xoa = value; break;
            case nameof(HanhDongQuyen.Duyet): Duyet = value; break;
            case nameof(HanhDongQuyen.In): In = value; break;
        }
    }

    public bool Get(string action) => action switch
    {
        nameof(HanhDongQuyen.Xem) => Xem,
        nameof(HanhDongQuyen.Them) => Them,
        nameof(HanhDongQuyen.Sua) => Sua,
        nameof(HanhDongQuyen.Xoa) => Xoa,
        nameof(HanhDongQuyen.Duyet) => Duyet,
        nameof(HanhDongQuyen.In) => In,
        _ => false
    };
}
