using System.ComponentModel;
using QuanLyBenhNhan.Common;
using QuanLyBenhNhan.Models;

namespace QuanLyBenhNhan.Views.Base;

/// <summary>Form CRUD dùng chung: tìm kiếm, danh sách, nút thao tác và vùng chi tiết.</summary>
public class GridEditorForm : Form
{
    private readonly GridEditorModel _model;
    private readonly DataGridView _grid;
    private readonly FlowLayoutPanel _searchPanel;
    private readonly FlowLayoutPanel _actionPanel;
    private readonly TableLayoutPanel _detailTable;
    private readonly Dictionary<string, Control> _searchControls = new();
    private readonly Dictionary<string, Control> _detailControls = new();
    private readonly Label _countLabel;
    private bool _loading;
    private bool _isNew;
    private bool _startingNew;
    private int _detailRow;
    private int _detailCol;

    public GridEditorForm(GridEditorModel model)
    {
        _model = model;
        Text = model.Title;
        Width = model.FormWidth;
        Height = model.FormHeight;
        MinimumSize = new Size(980, 640);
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
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 72));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, model.HideDetail ? 24 : model.DetailHeight));
        Controls.Add(root);

        // Header
        var header = new Panel { Dock = DockStyle.Fill, BackColor = AppTheme.Background };
        var title = AppTheme.TitleLabel(model.Title);
        title.Location = new Point(0, 2);
        header.Controls.Add(title);
        if (!string.IsNullOrWhiteSpace(model.Subtitle))
        {
            var sub = new Label
            {
                Text = model.Subtitle,
                AutoSize = true,
                ForeColor = AppTheme.MutedText,
                Font = AppTheme.FontRegular,
                Location = new Point(4, 28)
            };
            header.Controls.Add(sub);
        }
        root.Controls.Add(header, 0, 0);

        // Search
        var searchGroup = AppTheme.Group(model.SearchTitle);
        searchGroup.Dock = DockStyle.Fill;
        _searchPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            WrapContents = true,
            Padding = new Padding(2, 2, 2, 2)
        };
        searchGroup.Controls.Add(_searchPanel);
        BuildSearch();
        root.Controls.Add(searchGroup, 0, 1);

        // Content
        var content = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Margin = new Padding(0, 4, 0, 4)
        };
        content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        content.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 158));
        root.Controls.Add(content, 0, 2);

        var listGroup = AppTheme.Group(model.ListTitle);
        listGroup.Dock = DockStyle.Fill;
        listGroup.Margin = new Padding(0, 0, 8, 0);
        _grid = AppTheme.NewGrid();
        _grid.SelectionChanged += (_, _) => { if (!_loading) LoadSelectedDetail(); };
        _grid.CellDoubleClick += (_, e) =>
        {
            if (e.RowIndex >= 0 && _model.DetailFields.Count > 0)
                LoadSelectedDetail();
        };
        BuildColumns();
        listGroup.Controls.Add(_grid);
        _countLabel = new Label
        {
            Text = "0 bản ghi",
            Dock = DockStyle.Bottom,
            Height = 22,
            TextAlign = ContentAlignment.MiddleRight,
            ForeColor = AppTheme.MutedText,
            Font = AppTheme.FontSmall
        };
        listGroup.Controls.Add(_countLabel);
        content.Controls.Add(listGroup, 0, 0);

        _actionPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true,
            Padding = new Padding(2, 0, 0, 0)
        };
        BuildActions();
        content.Controls.Add(_actionPanel, 1, 0);

        // Detail
        var detailGroup = AppTheme.Group(model.DetailTitle);
        detailGroup.Dock = DockStyle.Fill;
        detailGroup.Visible = !model.HideDetail;
        _detailTable = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 4,
            AutoScroll = true,
            Padding = new Padding(4)
        };
        _detailTable.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 118));
        _detailTable.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 250));
        _detailTable.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 118));
        _detailTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        detailGroup.Controls.Add(_detailTable);
        BuildDetail();
        root.Controls.Add(detailGroup, 0, 3);

        Load += (_, _) => LoadData();
    }

    public object? SelectedRow => _grid.CurrentRow?.DataBoundItem;

    public object? CurrentEntity => _isNew ? null : SelectedRow;

    public void StartNew()
    {
        _startingNew = true;
        try
        {
            _grid.ClearSelection();
            _isNew = true;
            ClearDetail();
            if (_model.NewDetail is not null)
                SetDetailValues(_model.NewDetail());
        }
        finally
        {
            _startingNew = false;
        }
        foreach (Control control in _detailTable.Controls)
        {
            if (control is TextBox { ReadOnly: false } box)
            {
                box.Focus();
                break;
            }
        }
    }

    public IReadOnlyDictionary<string, object?> GetDetailValues()
    {
        var values = new Dictionary<string, object?>();
        foreach (var field in _model.DetailFields)
        {
            if (_detailControls.TryGetValue(field.Key, out var control))
                values[field.Key] = ReadControl(control, field.Kind);
        }
        return values;
    }

    public void SetDetailValues(IReadOnlyDictionary<string, object?> values)
    {
        foreach (var field in _model.DetailFields)
        {
            if (!_detailControls.TryGetValue(field.Key, out var control))
                continue;
            values.TryGetValue(field.Key, out var value);
            WriteControl(control, field.Kind, value);
        }
    }

    public void ClearDetail() =>
        SetDetailValues(_model.DetailFields.ToDictionary(f => f.Key, _ => (object?)null));

    public IReadOnlyDictionary<string, object?> GetSearchValues()
    {
        var values = new Dictionary<string, object?>();
        foreach (var field in _model.SearchFields)
        {
            if (_searchControls.TryGetValue(field.Key, out var control))
                values[field.Key] = ReadControl(control, field.Kind);
        }
        return values;
    }

    public void LoadData()
    {
        try
        {
            _loading = true;
            var rows = _model.LoadRows(GetSearchValues()).ToList();
            _grid.DataSource = null;
            _grid.DataSource = rows;
            _countLabel.Text = $"{rows.Count} bản ghi";
            _isNew = false;
            if (rows.Count > 0)
            {
                _grid.Rows[0].Selected = true;
                _grid.CurrentCell = _grid.Rows[0].Cells[0];
                LoadSelectedDetail();
            }
            else
            {
                ClearDetail();
            }
        }
        catch (BusinessException ex)
        {
            ShowError(ex.Message);
        }
        catch (Exception ex)
        {
            ShowError("Không tải được dữ liệu.\n" + ex.Message);
        }
        finally
        {
            _loading = false;
        }
    }

    public void ShowError(string message) =>
        MessageBox.Show(this, message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);

    public void ShowInfo(string message) =>
        MessageBox.Show(this, message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

    public bool Confirm(string message) =>
        MessageBox.Show(this, message, "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

    public void SelectFirstRow()
    {
        if (_grid.Rows.Count > 0)
        {
            _grid.Rows[0].Selected = true;
            _grid.CurrentCell = _grid.Rows[0].Cells[0];
        }
    }

    private void BuildSearch()
    {
        foreach (var field in _model.SearchFields)
        {
            _searchPanel.Controls.Add(new Label
            {
                Text = field.Label + ":",
                AutoSize = true,
                Margin = new Padding(4, 9, 2, 0),
                ForeColor = AppTheme.MutedText
            });

            Control control;
            switch (field.Kind)
            {
                case FieldKind.Combo:
                {
                    var combo = AppTheme.Combo(field.Width);
                    var items = new List<LookupItem> { new() { Id = "", Name = "(Tất cả)" } };
                    if (field.Items is not null)
                        items.AddRange(field.Items());
                    combo.DataSource = items;
                    combo.DisplayMember = nameof(LookupItem.Name);
                    combo.ValueMember = nameof(LookupItem.Id);
                    control = combo;
                    break;
                }
                case FieldKind.Date:
                {
                    var picker = AppTheme.DatePicker(field.Width);
                    picker.ShowCheckBox = true;
                    picker.Checked = false;
                    control = picker;
                    break;
                }
                case FieldKind.Check:
                {
                    var check = new CheckBox
                    {
                        ThreeState = true,
                        CheckState = CheckState.Indeterminate,
                        AutoSize = true,
                        Margin = new Padding(0, 8, 10, 0),
                        Text = "Tất cả"
                    };
                    check.CheckStateChanged += (_, _) =>
                        check.Text = check.CheckState switch
                        {
                            CheckState.Checked => "Có",
                            CheckState.Unchecked => "Không",
                            _ => "Tất cả"
                        };
                    control = check;
                    break;
                }
                case FieldKind.Number:
                {
                    control = AppTheme.TextBox(field.Width);
                    break;
                }
                default:
                {
                    control = AppTheme.TextBox(field.Width);
                    if (field.DefaultText is not null)
                        control.Text = field.DefaultText;
                    break;
                }
            }

            control.Margin = new Padding(0, 4, 12, 0);
            _searchControls[field.Key] = control;
            _searchPanel.Controls.Add(control);
        }

        var searchButton = AppTheme.PrimaryButton("Tìm kiếm", 110);
        searchButton.Height = 30;
        searchButton.Margin = new Padding(4, 4, 8, 0);
        searchButton.Click += (_, _) => LoadData();
        _searchPanel.Controls.Add(searchButton);

        var resetButton = AppTheme.MakeButton("Làm mới", null, null, 100, 30);
        resetButton.Margin = new Padding(0, 4, 0, 0);
        resetButton.Click += (_, _) =>
        {
            foreach (var field in _model.SearchFields)
            {
                if (!_searchControls.TryGetValue(field.Key, out var control))
                    continue;
                switch (field.Kind)
                {
                    case FieldKind.Combo:
                        if (control is ComboBox combo)
                            combo.SelectedIndex = 0;
                        break;
                    case FieldKind.Date:
                        if (control is DateTimePicker picker)
                            picker.Checked = false;
                        break;
                    case FieldKind.Check:
                        if (control is CheckBox check)
                            check.CheckState = CheckState.Indeterminate;
                        break;
                    default:
                        control.Text = field.DefaultText ?? "";
                        break;
                }
            }
            LoadData();
        };
        _searchPanel.Controls.Add(resetButton);
    }

    private void BuildColumns()
    {
        foreach (var column in _model.Columns)
        {
            var gridColumn = new DataGridViewTextBoxColumn
            {
                HeaderText = column.Header,
                DataPropertyName = column.Property,
                Width = column.Width,
                Visible = !column.Hidden
            };
            if (!string.IsNullOrWhiteSpace(column.Format))
                gridColumn.DefaultCellStyle.Format = column.Format;
            if (column.RightAlign)
                gridColumn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            if (column.Fill)
                gridColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            _grid.Columns.Add(gridColumn);
        }
    }

    private void BuildActions()
    {
        foreach (var action in _model.Actions)
        {
            if (!string.IsNullOrWhiteSpace(action.Module)
                && !string.IsNullOrWhiteSpace(action.PermissionAction)
                && !Session.Has(action.Module, action.PermissionAction))
                continue;

            var button = action.Style switch
            {
                ActionStyle.Primary => AppTheme.PrimaryButton(action.Text, 142),
                ActionStyle.Danger => AppTheme.DangerButton(action.Text, 142),
                ActionStyle.Success => AppTheme.SuccessButton(action.Text, 142),
                _ => AppTheme.MakeButton(action.Text, null, null, 142)
            };
            button.Height = 34;
            button.Margin = new Padding(0, 0, 0, 8);
            button.Click += (_, _) =>
            {
                try
                {
                    var entity = CurrentEntity;
                    if (action.RequiresSelection && entity is null)
                    {
                        ShowError("Vui lòng chọn một bản ghi.");
                        return;
                    }
                    action.Handler(this, entity);
                }
                catch (BusinessException ex)
                {
                    ShowError(ex.Message);
                }
                catch (Exception ex)
                {
                    ShowError(ex.Message);
                }
            };
            _actionPanel.Controls.Add(button);
        }

        var close = AppTheme.MakeButton("Thoát", null, null, 142);
        close.Height = 34;
        close.Margin = new Padding(0, 16, 0, 0);
        close.Click += (_, _) => Close();
        _actionPanel.Controls.Add(close);
    }

    private void BuildDetail()
    {
        if (_model.DetailFields.Count == 0)
            return;

        foreach (var field in _model.DetailFields)
        {
            if (field.FullRow && _detailCol != 0)
            {
                _detailCol = 0;
                _detailRow++;
            }
            AddDetailLabel(field.Label);
            var control = CreateDetailControl(field);
            _detailControls[field.Key] = control;
            _detailTable.Controls.Add(control, _detailCol, _detailRow);
            if (field.FullRow)
            {
                if (_detailCol == 0)
                    _detailTable.SetColumnSpan(control, 4);
                else
                    _detailTable.SetColumnSpan(control, 3);
                _detailRow++;
                _detailCol = 0;
            }
            else
            {
                _detailCol += 2;
                if (_detailCol >= 4)
                {
                    _detailCol = 0;
                    _detailRow++;
                }
            }
        }
    }

    private void AddDetailLabel(string text)
    {
        if (_detailCol == 0)
        {
            _detailTable.RowCount = _detailRow + 1;
            _detailTable.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        }
        _detailTable.Controls.Add(new Label
        {
            Text = text + ":",
            AutoSize = true,
            ForeColor = AppTheme.MutedText,
            Margin = new Padding(2, 8, 6, 4)
        }, _detailCol, _detailRow);
    }

    private Control CreateDetailControl(FieldSpec field)
    {
        switch (field.Kind)
        {
            case FieldKind.Combo:
            {
                var combo = AppTheme.Combo(field.Width);
                var items = field.Items?.Invoke().ToList() ?? new List<LookupItem>();
                combo.DataSource = items;
                combo.DisplayMember = nameof(LookupItem.Name);
                combo.ValueMember = nameof(LookupItem.Id);
                return combo;
            }
            case FieldKind.Date:
            {
                var picker = AppTheme.DatePicker(field.Width);
                picker.ShowCheckBox = true;
                return picker;
            }
            case FieldKind.Check:
                return new CheckBox { AutoSize = true, Margin = new Padding(0, 9, 0, 0) };
            case FieldKind.Multiline:
            {
                var box = AppTheme.TextBox(field.Width);
                box.Multiline = true;
                box.Height = 54;
                box.ScrollBars = ScrollBars.Vertical;
                return box;
            }
            case FieldKind.Password:
            {
                var box = AppTheme.TextBox(field.Width);
                box.UseSystemPasswordChar = true;
                return box;
            }
            case FieldKind.ReadOnly:
            {
                var box = AppTheme.TextBox(field.Width);
                box.ReadOnly = true;
                box.BackColor = Color.FromArgb(245, 246, 247);
                return box;
            }
            default:
                return AppTheme.TextBox(field.Width);
        }
    }

    private void LoadSelectedDetail()
    {
        if (_startingNew)
            return;
        var entity = SelectedRow;
        if (entity is null)
        {
            ClearDetail();
            return;
        }
        _isNew = false;
        var values = _model.LoadDetail(entity);
        if (values is null)
            ClearDetail();
        else
            SetDetailValues(values);
    }

    private static object? ReadControl(Control control, FieldKind kind) => kind switch
    {
        FieldKind.Combo => (control as ComboBox)?.SelectedItem is LookupItem item
            ? (string.IsNullOrEmpty(item.Id) ? null : item.Id)
            : null,
        FieldKind.Date => control is DateTimePicker { Checked: true } picker ? picker.Value : null,
        FieldKind.Check => control is CheckBox { CheckState: not CheckState.Indeterminate } check
            ? check.Checked
            : null,
        FieldKind.Number => Ui.ParseDecimal(control.Text),
        FieldKind.Password => string.IsNullOrWhiteSpace(control.Text) ? null : control.Text,
        _ => string.IsNullOrWhiteSpace(control.Text) ? null : control.Text.Trim()
    };

    private static void WriteControl(Control control, FieldKind kind, object? value)
    {
        switch (kind)
        {
            case FieldKind.Combo:
                if (control is ComboBox combo)
                {
                    var id = value?.ToString();
                    if (string.IsNullOrEmpty(id))
                    {
                        combo.SelectedIndex = combo.Items.Count > 0 ? 0 : -1;
                    }
                    else
                    {
                        combo.SelectedValue = id;
                        if (combo.SelectedIndex < 0)
                        {
                            foreach (var item in combo.Items)
                            {
                                if (item is LookupItem lookup && lookup.Id == id)
                                {
                                    combo.SelectedItem = item;
                                    break;
                                }
                            }
                        }
                    }
                }
                break;
            case FieldKind.Date:
                if (control is DateTimePicker picker)
                {
                    if (value is DateTime date)
                    {
                        picker.Value = date;
                        picker.Checked = true;
                    }
                    else
                    {
                        picker.Checked = false;
                    }
                }
                break;
            case FieldKind.Check:
                if (control is CheckBox check)
                    check.Checked = value is bool b && b;
                break;
            case FieldKind.Number:
                control.Text = value is null ? "" : Convert.ToDecimal(value).ToString("0.##");
                break;
            default:
                control.Text = value?.ToString() ?? "";
                break;
        }
    }
}
