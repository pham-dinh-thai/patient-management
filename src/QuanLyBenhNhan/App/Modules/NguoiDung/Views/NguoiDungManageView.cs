using QuanLyBenhNhan.App.Database;

namespace QuanLyBenhNhan.App.Modules.NguoiDung.Views;

public class NguoiDungManageView : Form
{
    readonly DataGridView _grid = new(); 

    public void InitForm()
    {
        Text = "Danh Sách Người Dùng";
        Size = new Size(800, 500);
        StartPosition = FormStartPosition.CenterScreen;

        _grid.Dock = DockStyle.Fill;
        _grid.ReadOnly = true;
        _grid.AllowUserToAddRows = false;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2
        };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var toolbar = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill, 
            Padding = new Padding(8)
        };

        var addButton = new Button
        {
            Text = "Thêm người dùng",
            AutoSize = true
        };
        
        addButton.Click += (_, _) => ShowCreateForm();

        toolbar.Controls.Add(addButton);
        layout.Controls.Add(toolbar, 0, 0);
        layout.Controls.Add(_grid, 0, 1);
        Controls.Add(layout);


        LoadUsers();
        ShowDialog();
    }

    public void ShowCreateForm()
    {
        using var form = new NguoiDungCreateView();

        if (form.ShowDialog(this) == DialogResult.OK)
        {
            MessageBox.Show($"Đã tạo người dùng");
            LoadUsers();
        }
    }

    private void LoadUsers()
    {
        var db = new DatabaseConnection();

        var controller = new NguoiDungController(
            new NguoiDungService(
                new NguoiDungRepository(db)
            )
        );

        var users = controller.GetAll();

        _grid.DataSource = null;
        _grid.DataSource = users;
    }
}