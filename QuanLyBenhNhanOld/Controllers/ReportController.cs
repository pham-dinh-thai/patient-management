using QuanLyBenhNhan.Common;
using QuanLyBenhNhan.Models;
using QuanLyBenhNhan.Views;

namespace QuanLyBenhNhan.Controllers;

public static class ReportController
{
    public static void Open(IWin32Window owner)
    {
        if (!Session.Has(Modules.BaoCao, nameof(HanhDongQuyen.Xem)))
            throw new BusinessException("Bạn không có quyền lập báo cáo thống kê.");
        using var form = new ReportForm();
        form.ShowDialog(owner);
    }
}
