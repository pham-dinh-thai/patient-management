namespace QuanLyBenhNhan.App.Modules.XacThucNguoiDung;

public class DangNhapView : Form
{
    private readonly TextBox _txtTenDangNhap = new();
    private readonly TextBox _txtMatKhau = new();

    private readonly Button _btnDangNhap = new();

    public DangNhapView()
    {
        InitForm();
    }

    public void InitForm()
    {
        Text = "Đăng nhập";
        Size = new Size(400, 350);
        StartPosition = FormStartPosition.CenterScreen;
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
}