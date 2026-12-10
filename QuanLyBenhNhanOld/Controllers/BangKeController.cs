using QuanLyBenhNhan.Common;
using QuanLyBenhNhan.Data;
using QuanLyBenhNhan.Models;
using QuanLyBenhNhan.Views;
using QuanLyBenhNhan.Views.Base;

namespace QuanLyBenhNhan.Controllers;

public static class BangKeController
{
    public static void Open(IWin32Window owner)
    {
        var model = new GridEditorModel
        {
            Title = "Quản lý bảng kê chi phí",
            Subtitle = "Tổng hợp dịch vụ, tiền giường và chi phí BHYT của từng đợt điều trị",
            DetailTitle = "Thông tin bảng kê",
            FormWidth = 1240,
            FormHeight = 780,
            DetailHeight = 240,
            SearchFields =
            {
                new FieldSpec { Key = "kw", Label = "Từ khóa (mã bảng kê, bệnh nhân, đợt điều trị)", Width = 320 },
                new FieldSpec { Key = "from", Label = "Từ ngày", Kind = FieldKind.Date, Width = 150 },
                new FieldSpec { Key = "to", Label = "Đến ngày", Kind = FieldKind.Date, Width = 150 },
                new FieldSpec
                {
                    Key = "trangThai", Label = "Trạng thái", Kind = FieldKind.Combo, Width = 160,
                    Items = () => Lookups.BangKeStatus()
                }
            },
            Columns =
            {
                new ColumnSpec { Header = "Mã bảng kê", Property = nameof(BangKeRow.MaBangKe), Width = 140 },
                new ColumnSpec { Header = "Bệnh nhân", Property = nameof(BangKeRow.HoTenBenhNhan), Width = 190, Fill = true },
                new ColumnSpec { Header = "Đợt điều trị", Property = nameof(BangKeRow.MaDotDieuTri), Width = 140 },
                new ColumnSpec { Header = "Ngày lập", Property = nameof(BangKeRow.NgayLap), Width = 105, Format = "dd/MM/yyyy" },
                new ColumnSpec { Header = "Tổng chi phí", Property = nameof(BangKeRow.TongChiPhi), Width = 130, Format = "N0", RightAlign = true },
                new ColumnSpec { Header = "BHYT", Property = nameof(BangKeRow.ChiPhiBHYT), Width = 120, Format = "N0", RightAlign = true },
                new ColumnSpec { Header = "Bệnh nhân trả", Property = nameof(BangKeRow.ChiPhiBenhNhan), Width = 130, Format = "N0", RightAlign = true },
                new ColumnSpec { Header = "Trạng thái", Property = nameof(BangKeRow.TrangThaiText), Width = 110 }
            },
            DetailFields =
            {
                new FieldSpec { Key = "ma", Label = "Mã bảng kê", Kind = FieldKind.ReadOnly, Width = 200 },
                new FieldSpec { Key = "benhNhan", Label = "Bệnh nhân", Kind = FieldKind.ReadOnly, Width = 260 },
                new FieldSpec { Key = "dot", Label = "Đợt điều trị", Kind = FieldKind.ReadOnly, Width = 200 },
                new FieldSpec { Key = "ngay", Label = "Ngày lập", Kind = FieldKind.ReadOnly, Width = 160 },
                new FieldSpec { Key = "tong", Label = "Tổng chi phí", Kind = FieldKind.ReadOnly, Width = 180 },
                new FieldSpec { Key = "bhyt", Label = "Chi phí BHYT", Kind = FieldKind.ReadOnly, Width = 180 },
                new FieldSpec { Key = "benhNhanTra", Label = "Bệnh nhân trả", Kind = FieldKind.ReadOnly, Width = 180 },
                new FieldSpec { Key = "nguoiLap", Label = "Người lập", Kind = FieldKind.ReadOnly, Width = 220 },
                new FieldSpec { Key = "trangThai", Label = "Trạng thái", Kind = FieldKind.ReadOnly, Width = 160 }
            },
            Actions =
            {
                new ActionSpec
                {
                    Text = "Lập bảng kê", Style = ActionStyle.Primary, RequiresSelection = false,
                    Module = Modules.BangKe, PermissionAction = nameof(HanhDongQuyen.Them),
                    Handler = Create
                },
                new ActionSpec
                {
                    Text = "Xem chi tiết", Style = ActionStyle.Success,
                    Module = Modules.BangKe, PermissionAction = nameof(HanhDongQuyen.Xem),
                    Handler = OpenDetail
                },
                new ActionSpec
                {
                    Text = "Chốt bảng kê",
                    Module = Modules.BangKe, PermissionAction = nameof(HanhDongQuyen.Duyet),
                    Handler = CloseSheet
                },
                new ActionSpec
                {
                    Text = "Hủy bảng kê", Style = ActionStyle.Danger,
                    Module = Modules.BangKe, PermissionAction = nameof(HanhDongQuyen.Xoa),
                    Handler = Cancel
                }
            },
            LoadRows = values => BangKeRepository.Search(
                Vals.Str(values, "kw"), Vals.Date(values, "from"), Vals.Date(values, "to"),
                Vals.Str(values, "trangThai")),
            LoadDetail = entity =>
            {
                var bk = (BangKeRow)entity;
                return ControllerHelpers.Values(
                    ("ma", bk.MaBangKe), ("benhNhan", bk.HoTenBenhNhan + " (" + bk.MaBenhNhan + ")"),
                    ("dot", bk.MaDotDieuTri), ("ngay", bk.NgayLap), ("tong", Ui.Money(bk.TongChiPhi)),
                    ("bhyt", Ui.Money(bk.ChiPhiBHYT)), ("benhNhanTra", Ui.Money(bk.ChiPhiBenhNhan)),
                    ("nguoiLap", bk.TenNguoiLap), ("trangThai", bk.TrangThaiText));
            }
        };

        ControllerHelpers.Open(owner, model);
    }

    private static void Create(GridEditorForm form, object? entity)
    {
        var dots = BangKeRepository.DotsWithoutBangKe();
        if (dots.Count == 0)
            throw new BusinessException("Tất cả đợt điều trị đang mở đã có bảng kê chi phí.");

        var fields = new List<FieldSpec>
        {
            new()
            {
                Key = "dot", Label = "Đợt điều trị", Kind = FieldKind.Combo, Width = 420, FullRow = true,
                Items = () => ControllerHelpers.DotItems(dots)
            }
        };
        using var dialog = new EntryForm("Lập bảng kê chi phí", fields, values =>
            ControllerHelpers.Require(values, "dot", "đợt điều trị"),
            "Hệ thống tự động thêm tiền giường theo thời gian nằm viện. Sau đó bạn thêm các dịch vụ đã sử dụng.");
        if (dialog.ShowDialog(form) != DialogResult.OK)
            return;

        var maBangKe = BangKeRepository.CreateForDot(Vals.Str(dialog.Values, "dot")!);
        ControllerHelpers.Log("ThemBangKe", "BangKe: " + maBangKe, null, Vals.Str(dialog.Values, "dot"));
        form.LoadData();
        using var detail = new BangKeDetailForm(maBangKe);
        detail.ShowDialog(form);
        form.LoadData();
    }

    private static void OpenDetail(GridEditorForm form, object? entity)
    {
        if (entity is not BangKeRow row)
            return;
        using var detail = new BangKeDetailForm(row.MaBangKe);
        detail.ShowDialog(form);
        form.LoadData();
    }

    private static void CloseSheet(GridEditorForm form, object? entity)
    {
        if (entity is not BangKeRow row)
            return;
        if (row.TrangThai != TT.ChuaChot)
            throw new BusinessException("Bảng kê đã chốt hoặc đã hủy.");
        if (!form.Confirm($"Chốt bảng kê {row.MaBangKe} của {row.HoTenBenhNhan}?"))
            return;
        BangKeRepository.Close(row.MaBangKe);
        ControllerHelpers.Log("ChotBangKe", "BangKe: " + row.MaBangKe, TT.ChuaChot, TT.DaChot);
        form.LoadData();
    }

    private static void Cancel(GridEditorForm form, object? entity)
    {
        if (entity is not BangKeRow row)
            return;
        if (!form.Confirm($"Hủy bảng kê {row.MaBangKe} của {row.HoTenBenhNhan}?"))
            return;
        BangKeRepository.Cancel(row.MaBangKe, "Hủy bảng kê");
        ControllerHelpers.Log("HuyBangKe", "BangKe: " + row.MaBangKe, row.TrangThai, TT.DaHuy);
        form.LoadData();
    }
}
