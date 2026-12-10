using QuanLyBenhNhan.Common;
using QuanLyBenhNhan.Models;
using QuanLyBenhNhan.Views;

namespace QuanLyBenhNhan.Controllers;

public static class PermissionController
{
    public static void Open(IWin32Window owner)
    {
        if (!Session.Has(Modules.PhanQuyen, nameof(HanhDongQuyen.Xem)))
            throw new BusinessException("Bạn không có quyền xem phân quyền người dùng.");
        using var form = new PermissionForm();
        form.ShowDialog(owner);
    }
}
