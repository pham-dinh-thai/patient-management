using QuanLyBenhNhan.App.Database;
using QuanLyBenhNhan.App.Modules.NguoiDung.Dtos;

namespace QuanLyBenhNhan.App.Modules.NguoiDung.Views;

public class NguoiDungCreateView : Form
{
    private readonly TextBox _txtTenDangNhap = new();
    private readonly TextBox _txtMatKhau = new();
    private readonly TextBox _txtHoTen = new();
    private readonly TextBox _txtVaiTro = new();

    private readonly Button _btnSave = new();
    private readonly Button _btnCancel = new();

    public NguoiDungCreateView()
    {
        InitForm();
    }

    private void InitForm()
    {
        Text = "Thêm người dùng mới";
        Size = new Size(400, 350);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(15),
            ColumnCount = 2,
            RowCount = 15
        };

        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        AddField(layout, "Tên đăng nhập:", _txtTenDangNhap, 0);
        AddField(layout, "Mật khẩu:", _txtMatKhau, 1);
        AddField(layout, "Họ tên:", _txtHoTen, 2);
        AddField(layout, "Vai trò:", _txtVaiTro, 3);

        _btnSave.Text = "Lưu";
        _btnCancel.Text = "Huỷ";

        _btnSave.Click += (_, _) => Save();
        _btnCancel.Click += (_, _) => Close();

        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft
        };

        buttons.Controls.Add(_btnCancel);
        buttons.Controls.Add(_btnSave);

        layout.Controls.Add(buttons, 0, 4);
        layout.SetColumnSpan(buttons, 2);

        Controls.Add(layout);
    }

    private void AddField(
        TableLayoutPanel layout,
        string label,
        TextBox textBox,
        int row)
    {
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 45));

        layout.Controls.Add(new Label
        {
            Text = label,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft
        }, 0, row);

        textBox.Dock = DockStyle.Fill;

        if (label == "Mật khẩu:")
            textBox.UseSystemPasswordChar = true;

        layout.Controls.Add(textBox, 1, row);
    }

    private void Save()
    {
        if (string.IsNullOrWhiteSpace(_txtTenDangNhap.Text) ||
            string.IsNullOrWhiteSpace(_txtMatKhau.Text) ||
            string.IsNullOrWhiteSpace(_txtHoTen.Text) ||
            string.IsNullOrWhiteSpace(_txtVaiTro.Text))
        {
            MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
            return;
        }

        var db = new DatabaseConnection();

        NguoiDungController nguoiDungController = new NguoiDungController(
            new NguoiDungService(
                new NguoiDungRepository(db)
            )
        );

        nguoiDungController.Create(new CreateNguoiDungDto(
            _txtTenDangNhap.Text.Trim(), 
            _txtMatKhau.Text, 
            _txtHoTen.Text.Trim(),
            _txtVaiTro.Text.Trim()
        ));

        DialogResult = DialogResult.OK;
        Close();
    }
}