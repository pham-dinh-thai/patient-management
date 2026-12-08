using QuanLyBenhNhan.Common;

namespace QuanLyBenhNhan.Views.Base;

/// <summary>Hộp thoại nhập liệu dùng chung cho các nghiệp vụ (thêm/sửa chứng từ).</summary>
public sealed class EntryForm : Form
{
    private readonly List<FieldSpec> _fields;
    private readonly Dictionary<string, Control> _controls = new();
    private readonly Func<IReadOnlyDictionary<string, object?>, string?>? _validate;
    private readonly Label _errorLabel;
    private readonly TableLayoutPanel _table;

    public EntryForm(string title, IEnumerable<FieldSpec> fields,
        Func<IReadOnlyDictionary<string, object?>, string?>? validate = null,
        string? subtitle = null)
    {
        _fields = fields.ToList();
        _validate = validate;
        Text = title;
        Width = 860;
        Height = Math.Clamp(220 + _fields.Count * 34, 360, 760);
        MinimumSize = new Size(720, 320);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.Sizable;
        MaximizeBox = false;
        MinimizeBox = false;
        AppTheme.Apply(this);
        Icon = SystemIcons.Application;

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            Padding = new Padding(14),
            BackColor = AppTheme.Background
        };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, string.IsNullOrWhiteSpace(subtitle) ? 42 : 64));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
        Controls.Add(root);

        var header = new Panel { Dock = DockStyle.Fill, BackColor = AppTheme.Background };
        var heading = AppTheme.TitleLabel(title);
        heading.Location = new Point(0, 2);
        header.Controls.Add(heading);
        if (!string.IsNullOrWhiteSpace(subtitle))
        {
            header.Controls.Add(new Label
            {
                Text = subtitle,
                AutoSize = true,
                ForeColor = AppTheme.MutedText,
                Font = AppTheme.FontRegular,
                Location = new Point(4, 34)
            });
        }
        root.Controls.Add(header, 0, 0);

        var body = new Panel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            BackColor = Color.White,
            Padding = new Padding(8)
        };
        root.Controls.Add(body, 0, 1);

        _table = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            ColumnCount = 4,
            Padding = new Padding(4, 6, 4, 6)
        };
        _table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 132));
        _table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));
        _table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 132));
        _table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58));
        body.Controls.Add(_table);
        BuildFields();

        var bottom = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1
        };
        bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 280));
        root.Controls.Add(bottom, 0, 2);

        _errorLabel = new Label
        {
            Text = "",
            ForeColor = AppTheme.Danger,
            AutoSize = false,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft
        };
        bottom.Controls.Add(_errorLabel, 0, 0);

        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false
        };
        var cancel = AppTheme.MakeButton("Hủy", null, null, 110);
        cancel.Height = 34;
        cancel.Margin = new Padding(6, 0, 0, 0);
        cancel.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
        var ok = AppTheme.PrimaryButton("Đồng ý", 120);
        ok.Height = 34;
        ok.Margin = new Padding(6, 0, 0, 0);
        ok.Click += (_, _) => Submit();
        buttons.Controls.Add(cancel);
        buttons.Controls.Add(ok);
        bottom.Controls.Add(buttons, 1, 0);

        AcceptButton = ok;
        CancelButton = cancel;
    }

    public IReadOnlyDictionary<string, object?> Values
    {
        get
        {
            var values = new Dictionary<string, object?>();
            foreach (var field in _fields)
            {
                if (_controls.TryGetValue(field.Key, out var control))
                    values[field.Key] = ReadControl(control, field.Kind);
            }
            return values;
        }
    }

    public void SetValues(IReadOnlyDictionary<string, object?> values)
    {
        foreach (var field in _fields)
        {
            if (!_controls.TryGetValue(field.Key, out var control))
                continue;
            values.TryGetValue(field.Key, out var value);
            WriteControl(control, field.Kind, value);
        }
    }

    public void SetValue(string key, object? value) =>
        SetValues(new Dictionary<string, object?> { [key] = value });

    private void Submit()
    {
        _errorLabel.Text = "";
        var values = Values;
        var error = _validate?.Invoke(values);
        if (!string.IsNullOrWhiteSpace(error))
        {
            _errorLabel.Text = error;
            return;
        }
        DialogResult = DialogResult.OK;
        Close();
    }

    private void BuildFields()
    {
        var row = 0;
        var col = 0;
        foreach (var field in _fields)
        {
            if (field.FullRow && col != 0)
            {
                row++;
                col = 0;
            }

            _table.Controls.Add(new Label
            {
                Text = field.Label + ":",
                AutoSize = true,
                ForeColor = AppTheme.MutedText,
                Margin = new Padding(2, 9, 6, 4)
            }, col, row);

            var control = CreateControl(field);
            _controls[field.Key] = control;
            _table.Controls.Add(control, col + 1, row);

            if (field.FullRow)
            {
                _table.SetColumnSpan(control, 3);
                row++;
                col = 0;
            }
            else if (col == 0)
            {
                col = 2;
            }
            else
            {
                col = 0;
                row++;
            }
        }
    }

    private static Control CreateControl(FieldSpec field) => field.Kind switch
    {
        FieldKind.Combo => CreateCombo(field),
        FieldKind.Date => new DateTimePicker
        {
            Width = field.Width,
            Font = AppTheme.FontRegular,
            Format = DateTimePickerFormat.Custom,
            CustomFormat = "dd/MM/yyyy",
            Margin = new Padding(0, 3, 10, 3),
            Value = DateTime.Now
        },
        FieldKind.Check => new CheckBox
        {
            AutoSize = true,
            Text = field.DefaultText ?? "Có",
            Margin = new Padding(0, 9, 10, 3)
        },
        FieldKind.Multiline => new TextBox
        {
            Width = field.Width,
            Font = AppTheme.FontRegular,
            BorderStyle = BorderStyle.FixedSingle,
            Multiline = true,
            Height = 58,
            ScrollBars = ScrollBars.Vertical,
            Margin = new Padding(0, 3, 10, 3)
        },
        FieldKind.Password => new TextBox
        {
            Width = field.Width,
            Font = AppTheme.FontRegular,
            BorderStyle = BorderStyle.FixedSingle,
            UseSystemPasswordChar = true,
            Margin = new Padding(0, 3, 10, 3)
        },
        FieldKind.ReadOnly => new TextBox
        {
            Width = field.Width,
            Font = AppTheme.FontRegular,
            BorderStyle = BorderStyle.FixedSingle,
            ReadOnly = true,
            BackColor = Color.FromArgb(245, 246, 247),
            Margin = new Padding(0, 3, 10, 3)
        },
        _ => new TextBox
        {
            Width = field.Width,
            Font = AppTheme.FontRegular,
            BorderStyle = BorderStyle.FixedSingle,
            Text = field.DefaultText ?? "",
            Margin = new Padding(0, 3, 10, 3)
        }
    };

    private static ComboBox CreateCombo(FieldSpec field)
    {
        var combo = new ComboBox
        {
            Width = field.Width,
            Font = AppTheme.FontRegular,
            DropDownStyle = ComboBoxStyle.DropDownList,
            Margin = new Padding(0, 3, 10, 3)
        };
        var items = field.Items?.Invoke().ToList() ?? new List<Models.LookupItem>();
        if (items.Count > 0)
        {
            combo.DataSource = items;
            combo.DisplayMember = nameof(Models.LookupItem.Name);
            combo.ValueMember = nameof(Models.LookupItem.Id);
            combo.SelectedIndex = -1;
        }
        return combo;
    }

    private static object? ReadControl(Control control, FieldKind kind) => kind switch
    {
        FieldKind.Combo => (control as ComboBox)?.SelectedItem is Models.LookupItem item
            ? (string.IsNullOrEmpty(item.Id) ? null : item.Id)
            : null,
        FieldKind.Date => control is DateTimePicker { Checked: true } picker ? picker.Value : null,
        FieldKind.Check => control is CheckBox check ? check.Checked : null,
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
                    combo.SelectedIndex = -1;
                    if (string.IsNullOrEmpty(id))
                        break;
                    foreach (var item in combo.Items)
                    {
                        if (item is Models.LookupItem lookup && lookup.Id == id)
                        {
                            combo.SelectedItem = item;
                            break;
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
