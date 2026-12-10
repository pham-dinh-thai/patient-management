namespace QuanLyBenhNhan.App.Common;

public class BaseView : Form
{
    protected void AddField(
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

        layout.Controls.Add(textBox, 1, row);
    }
}