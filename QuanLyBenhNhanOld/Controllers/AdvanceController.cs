using QuanLyBenhNhan.Common;
using QuanLyBenhNhan.Data;
using QuanLyBenhNhan.Models;
using QuanLyBenhNhan.Views.Base;

namespace QuanLyBenhNhan.Controllers;

public static class AdvanceController
{
    public static void Open(IWin32Window owner)
    {
        var model = new GridEditorModel
        {
            Title = "Quản lý phiếu thu tạm ứng",
            Subtitle = "Thu tiền tạm ứng của bệnh nhân trong quá trình điều trị",
            DetailTitle = "Thông tin phiếu thu",
            FormWidth = 1200,
            FormHeight = 760,
            DetailHeight = 240,
            SearchFields =
            {
                new FieldSpec { Key = "kw", Label = "Từ khóa (mã phiếu, bệnh nhân, đợt điều trị)", Width = 300 },
                new FieldSpec { Key = "from", Label = "Từ ngày", Kind = FieldKind.Date, Width = 150 },
                new FieldSpec { Key = "to", Label = "Đến ngày", Kind = FieldKind.Date, Width = 150 },
                new FieldSpec
                {
                    Key = "trangThai", Label = "Trạng thái", Kind = FieldKind.Combo, Width = 160,
                    Items = () => Lookups.AdvanceStatus()
                }
            },
            Columns =
            {
                new ColumnSpec { Header = "Mã phiếu thu", Property = nameof(PhieuThuRow.MaPhieuThu), Width = 140 },
                new ColumnSpec { Header = "Bệnh nhân", Property = nameof(PhieuThuRow.HoTenBenhNhan), Width = 200, Fill = true },
                new ColumnSpec { Header = "Đợt điều trị", Property = nameof(PhieuThuRow.MaDotDieuTri), Width = 140 },
                new ColumnSpec { Header = "Ngày thu", Property = nameof(PhieuThuRow.NgayThu), Width = 105, Format = "dd/MM/yyyy" },
                new ColumnSpec { Header = "Số tiền", Property = nameof(PhieuThuRow.SoTien), Width = 130, Format = "N0", RightAlign = true },
                new ColumnSpec { Header = "Hình thức", Property = nameof(PhieuThuRow.HinhThucThanhToan), Width = 130 },
                new ColumnSpec { Header = "Người thu", Property = nameof(PhieuThuRow.TenNguoiThu), Width = 170 },
                new ColumnSpec { Header = "Trạng thái", Property = nameof(PhieuThuRow.TrangThaiText), Width = 100 }
            },
            DetailFields =
            {
                new FieldSpec { Key = "ma", Label = "Mã phiếu", Kind = FieldKind.ReadOnly, Width = 200 },
                new FieldSpec { Key = "benhNhan", Label = "Bệnh nhân", Kind = FieldKind.ReadOnly, Width = 260 },
                new FieldSpec { Key = "dot", Label = "Đợt điều trị", Kind = FieldKind.ReadOnly, Width = 200 },
                new FieldSpec { Key = "ngay", Label = "Ngày thu", Kind = FieldKind.ReadOnly, Width = 160 },
                new FieldSpec { Key = "tien", Label = "Số tiền", Kind = FieldKind.ReadOnly, Width = 200 },
                new FieldSpec { Key = "hinhThuc", Label = "Hình thức", Kind = FieldKind.ReadOnly, Width = 200 },
                new FieldSpec { Key = "nguoiThu", Label = "Người thu", Kind = FieldKind.ReadOnly, Width = 220 },
                new FieldSpec { Key = "trangThai", Label = "Trạng thái", Kind = FieldKind.ReadOnly, Width = 160 }
            },
            Actions =
            {
                new ActionSpec
                {
                    Text = "Thu tạm ứng", Style = ActionStyle.Primary, RequiresSelection = false,
                    Module = Modules.TamUng, PermissionAction = nameof(HanhDongQuyen.Them),
                    Handler = Create
                },
                new ActionSpec
                {
                    Text = "Sửa phiếu", Module = Modules.TamUng,
                    PermissionAction = nameof(HanhDongQuyen.Sua), Handler = Edit
                },
                new ActionSpec
                {
                    Text = "Hủy phiếu thu", Style = ActionStyle.Danger,
                    Module = Modules.TamUng, PermissionAction = nameof(HanhDongQuyen.Xoa),
                    Handler = Cancel
                }
            },
            LoadRows = values => AdvanceRepository.Search(
                Vals.Str(values, "kw"), Vals.Date(values, "from"), Vals.Date(values, "to"),
                Vals.Str(values, "trangThai")),
            LoadDetail = entity =>
            {
                var pt = (PhieuThuRow)entity;
                return ControllerHelpers.Values(
                    ("ma", pt.MaPhieuThu), ("benhNhan", pt.HoTenBenhNhan + " (" + pt.MaBenhNhan + ")"),
                    ("dot", pt.MaDotDieuTri), ("ngay", pt.NgayThu), ("tien", Ui.Money(pt.SoTien)),
                    ("hinhThuc", pt.HinhThucThanhToan), ("nguoiThu", pt.TenNguoiThu),
                    ("trangThai", pt.TrangThaiText));
            }
        };

        ControllerHelpers.Open(owner, model);
    }

    private static void Create(GridEditorForm form, object? entity)
    {
        var dots = AdvanceRepository.ActiveDots();
        if (dots.Count == 0)
            throw new BusinessException("Không có đợt điều trị nào đang mở để thu tạm ứng.");

        var fields = new List<FieldSpec>
        {
            new() { Key = "dot", Label = "Đợt điều trị", Kind = FieldKind.Combo, Width = 420, Items = () => ControllerHelpers.DotItems(dots) },
            new() { Key = "ngay", Label = "Ngày thu", Kind = FieldKind.Date, Width = 180 },
            new() { Key = "tien", Label = "Số tiền", Kind = FieldKind.Number, Width = 180 },
            new() { Key = "hinhThuc", Label = "Hình thức", Kind = FieldKind.Combo, Width = 200, Items = Lookups.PaymentMethod },
            new() { Key = "nguoiThu", Label = "Người thu", Kind = FieldKind.ReadOnly, Width = 220 }
        };

        using var dialog = new EntryForm("Lập phiếu thu tạm ứng", fields, ValidateAmount,
            "Số tiền tạm ứng phải lớn hơn 0 và được cộng vào tổng tạm ứng của đợt điều trị.");
        dialog.SetValues(ControllerHelpers.Values(
            ("ngay", DateTime.Now), ("hinhThuc", "Tiền mặt"), ("nguoiThu", Session.UserName)));
        if (dialog.ShowDialog(form) != DialogResult.OK)
            return;

        var values = dialog.Values;
        var pt = new PhieuThuTamUng
        {
            MaDotDieuTri = Vals.Str(values, "dot")!,
            NgayThu = Vals.DateOrNow(values, "ngay"),
            SoTien = Vals.Dec(values, "tien"),
            HinhThucThanhToan = Vals.Str(values, "hinhThuc")
        };
        var maPhieu = AdvanceRepository.Create(pt);
        ControllerHelpers.Log("ThemTamUng", "PhieuThu: " + maPhieu, null, Ui.Money(pt.SoTien));
        form.LoadData();
        form.ShowInfo("Đã lập phiếu thu tạm ứng " + maPhieu + " với số tiền " + Ui.Money(pt.SoTien) + ".");
    }

    private static void Edit(GridEditorForm form, object? entity)
    {
        if (entity is not PhieuThuRow row)
            return;
        if (row.TrangThai != "HieuLuc")
            throw new BusinessException("Phiếu thu đã hủy, không thể sửa.");

        var fields = new List<FieldSpec>
        {
            new() { Key = "ma", Label = "Mã phiếu", Kind = FieldKind.ReadOnly, Width = 220 },
            new() { Key = "benhNhan", Label = "Bệnh nhân", Kind = FieldKind.ReadOnly, Width = 260 },
            new() { Key = "ngay", Label = "Ngày thu", Kind = FieldKind.Date, Width = 180 },
            new() { Key = "tien", Label = "Số tiền", Kind = FieldKind.Number, Width = 180 },
            new() { Key = "hinhThuc", Label = "Hình thức", Kind = FieldKind.Combo, Width = 200, Items = Lookups.PaymentMethod }
        };
        using var dialog = new EntryForm("Sửa phiếu thu tạm ứng", fields, ValidateAmount);
        dialog.SetValues(ControllerHelpers.Values(
            ("ma", row.MaPhieuThu), ("benhNhan", row.HoTenBenhNhan + " (" + row.MaBenhNhan + ")"),
            ("ngay", row.NgayThu), ("tien", row.SoTien), ("hinhThuc", row.HinhThucThanhToan)));
        if (dialog.ShowDialog(form) != DialogResult.OK)
            return;

        var values = dialog.Values;
        var pt = new PhieuThuTamUng
        {
            MaPhieuThu = row.MaPhieuThu,
            NgayThu = Vals.DateOrNow(values, "ngay"),
            SoTien = Vals.Dec(values, "tien"),
            HinhThucThanhToan = Vals.Str(values, "hinhThuc")
        };
        AdvanceRepository.Update(pt);
        ControllerHelpers.Log("SuaTamUng", "PhieuThu: " + row.MaPhieuThu, Ui.Money(row.SoTien), Ui.Money(pt.SoTien));
        form.LoadData();
        form.ShowInfo("Đã cập nhật phiếu thu " + row.MaPhieuThu + ".");
    }

    private static void Cancel(GridEditorForm form, object? entity)
    {
        if (entity is not PhieuThuRow row)
            return;
        if (!form.Confirm($"Hủy phiếu thu tạm ứng {row.MaPhieuThu} ({Ui.Money(row.SoTien)})?"))
            return;
        AdvanceRepository.Cancel(row.MaPhieuThu, "Hủy phiếu thu tạm ứng");
        ControllerHelpers.Log("HuyTamUng", "PhieuThu: " + row.MaPhieuThu, "HieuLuc", "DaHuy");
        form.LoadData();
    }

    private static string? ValidateAmount(IReadOnlyDictionary<string, object?> values)
    {
        var error = ControllerHelpers.Require(values, "dot", "đợt điều trị");
        if (error is not null && values.ContainsKey("dot"))
            return error;
        var tien = Vals.Dec(values, "tien");
        if (tien <= 0)
            return "Số tiền tạm ứng phải lớn hơn 0.";
        if (Vals.Date(values, "ngay") is null)
            return "Vui lòng chọn ngày thu.";
        return null;
    }
}
