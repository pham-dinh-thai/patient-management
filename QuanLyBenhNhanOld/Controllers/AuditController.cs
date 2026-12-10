using QuanLyBenhNhan.Common;
using QuanLyBenhNhan.Data;
using QuanLyBenhNhan.Models;
using QuanLyBenhNhan.Views.Base;

namespace QuanLyBenhNhan.Controllers;

public static class AuditController
{
    public static void Open(IWin32Window owner)
    {
        if (!Session.Has(Modules.NhatKy, nameof(HanhDongQuyen.Xem)))
            throw new BusinessException("Bạn không có quyền xem nhật ký hoạt động.");

        var model = new GridEditorModel
        {
            Title = "Theo dõi nhật ký hoạt động",
            Subtitle = "Nhật ký chỉ được ghi thêm, không cho phép sửa hoặc xóa",
            DetailTitle = "Chi tiết nhật ký",
            FormWidth = 1320,
            FormHeight = 760,
            DetailHeight = 220,
            SearchFields =
            {
                new FieldSpec { Key = "kw", Label = "Từ khóa (thao tác, đối tượng, người dùng)", Width = 340 },
                new FieldSpec
                {
                    Key = "action", Label = "Loại thao tác", Kind = FieldKind.Combo, Width = 200,
                    Items = () => AuditRepository.Actions()
                        .Select(a => new LookupItem { Id = a, Name = a }).ToList()
                },
                new FieldSpec { Key = "from", Label = "Từ ngày", Kind = FieldKind.Date, Width = 150 },
                new FieldSpec { Key = "to", Label = "Đến ngày", Kind = FieldKind.Date, Width = 150 }
            },
            Columns =
            {
                new ColumnSpec { Header = "Mã nhật ký", Property = nameof(NhatKyRow.MaNhatKy), Width = 90 },
                new ColumnSpec { Header = "Thời điểm", Property = nameof(NhatKyRow.ThoiDiem), Width = 145, Format = "dd/MM/yyyy HH:mm:ss" },
                new ColumnSpec { Header = "Người dùng", Property = nameof(NhatKyRow.TenNguoiDung), Width = 180 },
                new ColumnSpec { Header = "Tên đăng nhập", Property = nameof(NhatKyRow.TenDangNhap), Width = 130 },
                new ColumnSpec { Header = "Thao tác", Property = nameof(NhatKyRow.LoaiThaoTac), Width = 170 },
                new ColumnSpec { Header = "Đối tượng", Property = nameof(NhatKyRow.DoiTuongTacDong), Width = 220, Fill = true },
                new ColumnSpec { Header = "Giá trị trước", Property = nameof(NhatKyRow.GiaTriTruoc), Width = 180 },
                new ColumnSpec { Header = "Giá trị sau", Property = nameof(NhatKyRow.GiaTriSau), Width = 180 },
                new ColumnSpec { Header = "Địa chỉ IP", Property = nameof(NhatKyRow.DiaChiIP), Width = 120 }
            },
            DetailFields =
            {
                new FieldSpec { Key = "ma", Label = "Mã nhật ký", Kind = FieldKind.ReadOnly, Width = 160 },
                new FieldSpec { Key = "thoiDiem", Label = "Thời điểm", Kind = FieldKind.ReadOnly, Width = 200 },
                new FieldSpec { Key = "nguoiDung", Label = "Người dùng", Kind = FieldKind.ReadOnly, Width = 220 },
                new FieldSpec { Key = "dangNhap", Label = "Tên đăng nhập", Kind = FieldKind.ReadOnly, Width = 180 },
                new FieldSpec { Key = "thaoTac", Label = "Thao tác", Kind = FieldKind.ReadOnly, Width = 220 },
                new FieldSpec { Key = "doiTuong", Label = "Đối tượng", Kind = FieldKind.ReadOnly, Width = 300 },
                new FieldSpec { Key = "ip", Label = "Địa chỉ IP", Kind = FieldKind.ReadOnly, Width = 150 },
                new FieldSpec { Key = "truoc", Label = "Giá trị trước", Kind = FieldKind.ReadOnly, Width = 420, FullRow = true },
                new FieldSpec { Key = "sau", Label = "Giá trị sau", Kind = FieldKind.ReadOnly, Width = 420, FullRow = true }
            },
            LoadRows = values => AuditRepository.Search(
                Vals.Str(values, "kw"), Vals.Str(values, "action"),
                Vals.Date(values, "from"), Vals.Date(values, "to")),
            LoadDetail = entity =>
            {
                var nk = (NhatKyRow)entity;
                return ControllerHelpers.Values(
                    ("ma", nk.MaNhatKy), ("thoiDiem", Ui.DateTimeText(nk.ThoiDiem)),
                    ("nguoiDung", nk.TenNguoiDung), ("dangNhap", nk.TenDangNhap),
                    ("thaoTac", nk.LoaiThaoTac), ("doiTuong", nk.DoiTuongTacDong),
                    ("ip", nk.DiaChiIP), ("truoc", nk.GiaTriTruoc), ("sau", nk.GiaTriSau));
            }
        };

        ControllerHelpers.Open(owner, model);
    }
}
