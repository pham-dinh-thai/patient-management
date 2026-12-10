using QuanLyBenhNhan.Common;
using QuanLyBenhNhan.Data;
using QuanLyBenhNhan.Models;
using QuanLyBenhNhan.Views.Base;

namespace QuanLyBenhNhan.Controllers;

public static class InvoiceController
{
    public static void Open(IWin32Window owner)
    {
        var model = new GridEditorModel
        {
            Title = "Quản lý hoá đơn viện phí",
            Subtitle = "Lập hoá đơn từ bảng kê đã chốt, thu tiền và theo dõi công nợ",
            DetailTitle = "Thông tin hoá đơn",
            FormWidth = 1320,
            FormHeight = 800,
            DetailHeight = 260,
            SearchFields =
            {
                new FieldSpec { Key = "kw", Label = "Từ khóa (mã hoá đơn, bệnh nhân, đợt điều trị)", Width = 320 },
                new FieldSpec { Key = "from", Label = "Từ ngày", Kind = FieldKind.Date, Width = 150 },
                new FieldSpec { Key = "to", Label = "Đến ngày", Kind = FieldKind.Date, Width = 150 },
                new FieldSpec
                {
                    Key = "trangThai", Label = "Trạng thái", Kind = FieldKind.Combo, Width = 170,
                    Items = Lookups.InvoiceStatus
                }
            },
            Columns =
            {
                new ColumnSpec { Header = "Mã hoá đơn", Property = nameof(HoaDonRow.MaHoaDon), Width = 125 },
                new ColumnSpec { Header = "Bệnh nhân", Property = nameof(HoaDonRow.HoTenBenhNhan), Width = 180, Fill = true },
                new ColumnSpec { Header = "Đợt điều trị", Property = nameof(HoaDonRow.MaDotDieuTri), Width = 130 },
                new ColumnSpec { Header = "Ngày lập", Property = nameof(HoaDonRow.NgayLap), Width = 105, Format = "dd/MM/yyyy" },
                new ColumnSpec { Header = "Tổng chi phí", Property = nameof(HoaDonRow.TongChiPhi), Width = 120, Format = "N0", RightAlign = true },
                new ColumnSpec { Header = "BHYT trả", Property = nameof(HoaDonRow.TienBHYTTra), Width = 110, Format = "N0", RightAlign = true },
                new ColumnSpec { Header = "Bệnh nhân trả", Property = nameof(HoaDonRow.TienBenhNhanTra), Width = 120, Format = "N0", RightAlign = true },
                new ColumnSpec { Header = "Tạm ứng", Property = nameof(HoaDonRow.TienTamUng), Width = 110, Format = "N0", RightAlign = true },
                new ColumnSpec { Header = "Còn lại", Property = nameof(HoaDonRow.TienConLai), Width = 110, Format = "N0", RightAlign = true },
                new ColumnSpec { Header = "Trạng thái", Property = nameof(HoaDonRow.TrangThaiText), Width = 120 },
                new ColumnSpec { Header = "Người lập", Property = nameof(HoaDonRow.TenNguoiLap), Width = 160 }
            },
            DetailFields =
            {
                new FieldSpec { Key = "ma", Label = "Mã hoá đơn", Kind = FieldKind.ReadOnly, Width = 180 },
                new FieldSpec { Key = "benhNhan", Label = "Bệnh nhân", Kind = FieldKind.ReadOnly, Width = 260 },
                new FieldSpec { Key = "dot", Label = "Đợt điều trị", Kind = FieldKind.ReadOnly, Width = 180 },
                new FieldSpec { Key = "ngay", Label = "Ngày lập", Kind = FieldKind.ReadOnly, Width = 150 },
                new FieldSpec { Key = "tong", Label = "Tổng chi phí", Kind = FieldKind.ReadOnly, Width = 170 },
                new FieldSpec { Key = "bhyt", Label = "BHYT trả", Kind = FieldKind.ReadOnly, Width = 170 },
                new FieldSpec { Key = "benhNhanTra", Label = "Bệnh nhân trả", Kind = FieldKind.ReadOnly, Width = 170 },
                new FieldSpec { Key = "tamUng", Label = "Tạm ứng", Kind = FieldKind.ReadOnly, Width = 170 },
                new FieldSpec { Key = "conLai", Label = "Còn lại", Kind = FieldKind.ReadOnly, Width = 170 },
                new FieldSpec { Key = "trangThai", Label = "Trạng thái", Kind = FieldKind.ReadOnly, Width = 150 },
                new FieldSpec { Key = "nguoiLap", Label = "Người lập", Kind = FieldKind.ReadOnly, Width = 200 }
            },
            Actions =
            {
                new ActionSpec
                {
                    Text = "Lập hoá đơn", Style = ActionStyle.Primary, RequiresSelection = false,
                    Module = Modules.HoaDon, PermissionAction = nameof(HanhDongQuyen.Them),
                    Handler = Create
                },
                new ActionSpec
                {
                    Text = "Xem trước hoá đơn", Module = Modules.HoaDon,
                    PermissionAction = nameof(HanhDongQuyen.Xem), Handler = PreviewSelected
                },
                new ActionSpec
                {
                    Text = "Thanh toán", Style = ActionStyle.Success,
                    Module = Modules.HoaDon, PermissionAction = nameof(HanhDongQuyen.Sua),
                    Handler = Pay
                },
                new ActionSpec
                {
                    Text = "Tính lại hoá đơn", Module = Modules.HoaDon,
                    PermissionAction = nameof(HanhDongQuyen.Sua), Handler = Recalculate
                },
                new ActionSpec
                {
                    Text = "Hủy hoá đơn", Style = ActionStyle.Danger,
                    Module = Modules.HoaDon, PermissionAction = nameof(HanhDongQuyen.Xoa),
                    Handler = Cancel
                }
            },
            LoadRows = values => InvoiceRepository.Search(
                Vals.Str(values, "kw"), Vals.Date(values, "from"), Vals.Date(values, "to"),
                Vals.Str(values, "trangThai")),
            LoadDetail = entity =>
            {
                var hd = (HoaDonRow)entity;
                return ControllerHelpers.Values(
                    ("ma", hd.MaHoaDon), ("benhNhan", hd.HoTenBenhNhan + " (" + hd.MaBenhNhan + ")"),
                    ("dot", hd.MaDotDieuTri), ("ngay", hd.NgayLap),
                    ("tong", Ui.Money(hd.TongChiPhi)), ("bhyt", Ui.Money(hd.TienBHYTTra)),
                    ("benhNhanTra", Ui.Money(hd.TienBenhNhanTra)), ("tamUng", Ui.Money(hd.TienTamUng)),
                    ("conLai", Ui.Money(hd.TienConLai)), ("trangThai", hd.TrangThaiText),
                    ("nguoiLap", hd.TenNguoiLap));
            }
        };

        ControllerHelpers.Open(owner, model);
    }

    private static void Create(GridEditorForm form, object? entity)
    {
        var dots = InvoiceRepository.EligibleDots();
        if (dots.Count == 0)
            throw new BusinessException(
                "Không có đợt điều trị nào đủ điều kiện lập hoá đơn.\n" +
                "Bảng kê chi phí phải được chốt và đợt điều trị chưa có hoá đơn hiệu lực.");

        var pick = new List<FieldSpec>
        {
            new()
            {
                Key = "dot", Label = "Đợt điều trị", Kind = FieldKind.Combo, Width = 440, FullRow = true,
                Items = () => ControllerHelpers.DotItems(dots)
            }
        };
        using var choose = new EntryForm("Lập hoá đơn viện phí", pick,
            values => ControllerHelpers.Require(values, "dot", "đợt điều trị"),
            "Chọn đợt điều trị có bảng kê chi phí đã chốt.");
        if (choose.ShowDialog(form) != DialogResult.OK)
            return;

        var maDot = Vals.Str(choose.Values, "dot")!;
        InvoicePreview preview;
        try
        {
            preview = InvoiceRepository.Preview(maDot);
        }
        catch (BusinessException ex)
        {
            throw new BusinessException(ex.Message);
        }

        using var confirm = new EntryForm("Xem trước hoá đơn viện phí", PreviewFields(), null,
            "Kiểm tra số tiền. Nhấn Đồng ý để tạo hoá đơn với trạng thái Chưa thanh toán.");
        confirm.SetValues(PreviewValues(preview));
        if (confirm.ShowDialog(form) != DialogResult.OK)
            return;

        var maHoaDon = InvoiceRepository.Create(maDot);
        ControllerHelpers.Log("ThemHoaDon", "HoaDon: " + maHoaDon, null,
            maDot + " / " + Ui.Money(preview.TienBenhNhanTra));
        form.LoadData();
        form.ShowInfo("Đã lập hoá đơn " + maHoaDon + ".\n" +
                      "Bệnh nhân trả: " + Ui.Money(preview.TienBenhNhanTra) +
                      ", còn lại: " + Ui.Money(preview.TienConLai) + ".");
    }

    private static void PreviewSelected(GridEditorForm form, object? entity)
    {
        if (entity is not HoaDonRow row)
            return;
        var preview = InvoiceRepository.Preview(row.MaDotDieuTri);
        using var dialog = new EntryForm("Xem trước hoá đơn viện phí", PreviewFields());
        dialog.SetValues(PreviewValues(preview));
        dialog.ShowDialog(form);
    }

    private static void Pay(GridEditorForm form, object? entity)
    {
        if (entity is not HoaDonRow row)
            return;
        if (row.TrangThai == TT.DaThanhToan)
            throw new BusinessException("Hoá đơn đã được thanh toán.");
        if (row.TrangThai == TT.DaHuy)
            throw new BusinessException("Hoá đơn đã bị hủy.");

        var fields = new List<FieldSpec>
        {
            new() { Key = "ma", Label = "Mã hoá đơn", Kind = FieldKind.ReadOnly, Width = 200 },
            new() { Key = "benhNhan", Label = "Bệnh nhân", Kind = FieldKind.ReadOnly, Width = 260 },
            new() { Key = "conLai", Label = "Số tiền cần thu", Kind = FieldKind.ReadOnly, Width = 220 },
            new()
            {
                Key = "hinhThuc", Label = "Hình thức thanh toán", Kind = FieldKind.Combo, Width = 220,
                Items = Lookups.PaymentMethod
            }
        };
        using var dialog = new EntryForm("Thanh toán hoá đơn viện phí", fields,
            values => ControllerHelpers.Require(values, "hinhThuc", "hình thức thanh toán"),
            "Hệ thống sẽ ghi nhận phiếu thu tạm ứng cho phần còn lại và đánh dấu hoá đơn đã thanh toán.");
        dialog.SetValues(ControllerHelpers.Values(
            ("ma", row.MaHoaDon), ("benhNhan", row.HoTenBenhNhan + " (" + row.MaBenhNhan + ")"),
            ("conLai", Ui.Money(row.TienConLai)), ("hinhThuc", "Tiền mặt")));
        if (dialog.ShowDialog(form) != DialogResult.OK)
            return;

        var hinhThuc = Vals.Str(dialog.Values, "hinhThuc") ?? "Tiền mặt";
        InvoiceRepository.Pay(row.MaHoaDon, hinhThuc);
        ControllerHelpers.Log("ThanhToanHoaDon", "HoaDon: " + row.MaHoaDon, TT.ChuaThanhToan, TT.DaThanhToan);
        form.LoadData();
        form.ShowInfo("Đã thanh toán hoá đơn " + row.MaHoaDon + " với số tiền " + Ui.Money(row.TienConLai) + ".");
    }

    private static void Recalculate(GridEditorForm form, object? entity)
    {
        if (entity is not HoaDonRow row)
            return;
        if (row.TrangThai != TT.ChuaThanhToan)
            throw new BusinessException("Chỉ tính lại được hoá đơn chưa thanh toán.");
        if (!form.Confirm($"Tính lại hoá đơn {row.MaHoaDon} theo bảng kê và tạm ứng hiện tại?"))
            return;
        InvoiceRepository.Recalculate(row.MaHoaDon);
        ControllerHelpers.Log("TinhLaiHoaDon", "HoaDon: " + row.MaHoaDon, Ui.Money(row.TienConLai), null);
        form.LoadData();
        form.ShowInfo("Đã tính lại hoá đơn " + row.MaHoaDon + ".");
    }

    private static void Cancel(GridEditorForm form, object? entity)
    {
        if (entity is not HoaDonRow row)
            return;
        if (!form.Confirm($"Hủy hoá đơn {row.MaHoaDon} của {row.HoTenBenhNhan}?"))
            return;
        InvoiceRepository.Cancel(row.MaHoaDon, "Hủy hoá đơn viện phí");
        ControllerHelpers.Log("HuyHoaDon", "HoaDon: " + row.MaHoaDon, row.TrangThai, TT.DaHuy);
        form.LoadData();
    }

    private static List<FieldSpec> PreviewFields() => new()
    {
        new() { Key = "benhNhan", Label = "Bệnh nhân", Kind = FieldKind.ReadOnly, Width = 280 },
        new() { Key = "dot", Label = "Đợt điều trị", Kind = FieldKind.ReadOnly, Width = 200 },
        new() { Key = "doiTuong", Label = "Đối tượng thanh toán", Kind = FieldKind.ReadOnly, Width = 240 },
        new() { Key = "tyLe", Label = "Tỷ lệ hưởng BHYT", Kind = FieldKind.ReadOnly, Width = 160 },
        new() { Key = "tong", Label = "Tổng chi phí", Kind = FieldKind.ReadOnly, Width = 200 },
        new() { Key = "chiPhiBhyt", Label = "Chi phí trong phạm vi BHYT", Kind = FieldKind.ReadOnly, Width = 200 },
        new() { Key = "bhytTra", Label = "BHYT trả", Kind = FieldKind.ReadOnly, Width = 200 },
        new() { Key = "benhNhanTra", Label = "Bệnh nhân trả", Kind = FieldKind.ReadOnly, Width = 200 },
        new() { Key = "tamUng", Label = "Đã tạm ứng", Kind = FieldKind.ReadOnly, Width = 200 },
        new() { Key = "conLai", Label = "Còn lại phải thu", Kind = FieldKind.ReadOnly, Width = 200 }
    };

    private static Dictionary<string, object?> PreviewValues(InvoicePreview p) =>
        ControllerHelpers.Values(
            ("benhNhan", p.HoTenBenhNhan + " (" + p.MaBenhNhan + ")"),
            ("dot", p.MaDotDieuTri), ("doiTuong", p.TenLoai),
            ("tyLe", (p.TyLeHuong * 100).ToString("0.##") + " %"),
            ("tong", Ui.Money(p.TongChiPhi)), ("chiPhiBhyt", Ui.Money(p.ChiPhiBHYT)),
            ("bhytTra", Ui.Money(p.TienBHYTTra)), ("benhNhanTra", Ui.Money(p.TienBenhNhanTra)),
            ("tamUng", Ui.Money(p.TienTamUng)), ("conLai", Ui.Money(p.TienConLai)));
}
