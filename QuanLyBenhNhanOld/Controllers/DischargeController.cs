using QuanLyBenhNhan.Common;
using QuanLyBenhNhan.Data;
using QuanLyBenhNhan.Models;
using QuanLyBenhNhan.Views;
using QuanLyBenhNhan.Views.Base;

namespace QuanLyBenhNhan.Controllers;

public static class DischargeController
{
    public static void Open(IWin32Window owner)
    {
        var model = new GridEditorModel
        {
            Title = "Quản lý phiếu xuất viện",
            Subtitle = "Kết thúc đợt điều trị, ghi nhận tình trạng ra viện và trả giường",
            DetailTitle = "Thông tin phiếu xuất viện",
            FormWidth = 1320,
            FormHeight = 800,
            DetailHeight = 300,
            SearchFields =
            {
                new FieldSpec { Key = "kw", Label = "Từ khóa (mã phiếu, bệnh nhân)", Width = 300 },
                new FieldSpec { Key = "from", Label = "Từ ngày", Kind = FieldKind.Date, Width = 150 },
                new FieldSpec { Key = "to", Label = "Đến ngày", Kind = FieldKind.Date, Width = 150 },
                new FieldSpec { Key = "daBiXoa", Label = "Đã hủy", Kind = FieldKind.Check }
            },
            Columns =
            {
                new ColumnSpec { Header = "Mã phiếu", Property = nameof(PhieuXuatRow.MaPhieuXuat), Width = 130 },
                new ColumnSpec { Header = "Bệnh nhân", Property = nameof(PhieuXuatRow.HoTenBenhNhan), Width = 190, Fill = true },
                new ColumnSpec { Header = "Ngày xuất", Property = nameof(PhieuXuatRow.NgayXuat), Width = 105, Format = "dd/MM/yyyy" },
                new ColumnSpec { Header = "Khoa", Property = nameof(PhieuXuatRow.TenKhoa), Width = 170 },
                new ColumnSpec { Header = "Phòng", Property = nameof(PhieuXuatRow.TenPhong), Width = 95 },
                new ColumnSpec { Header = "Giường", Property = nameof(PhieuXuatRow.TenGiuong), Width = 90 },
                new ColumnSpec { Header = "Hình thức", Property = nameof(PhieuXuatRow.HinhThucText), Width = 110 },
                new ColumnSpec { Header = "Bác sĩ", Property = nameof(PhieuXuatRow.TenBacSi), Width = 160 },
                new ColumnSpec { Header = "Đợt điều trị", Property = nameof(PhieuXuatRow.TrangThaiDotText), Width = 120 },
                new ColumnSpec { Header = "Đã hủy", Property = nameof(PhieuXuatRow.DaBiXoaText), Width = 80 }
            },
            DetailFields =
            {
                new FieldSpec { Key = "ma", Label = "Mã phiếu", Kind = FieldKind.ReadOnly, Width = 200 },
                new FieldSpec { Key = "benhNhan", Label = "Bệnh nhân", Kind = FieldKind.ReadOnly, Width = 260 },
                new FieldSpec { Key = "ngayXuat", Label = "Ngày xuất", Kind = FieldKind.ReadOnly, Width = 160 },
                new FieldSpec { Key = "hinhThuc", Label = "Hình thức", Kind = FieldKind.ReadOnly, Width = 160 },
                new FieldSpec { Key = "chanDoan", Label = "Chẩn đoán ra viện", Kind = FieldKind.ReadOnly, Width = 460, FullRow = true },
                new FieldSpec { Key = "tinhTrang", Label = "Tình trạng ra viện", Kind = FieldKind.ReadOnly, Width = 340 },
                new FieldSpec { Key = "bacSi", Label = "Bác sĩ quyết định", Kind = FieldKind.ReadOnly, Width = 220 },
                new FieldSpec { Key = "ghiChu", Label = "Ghi chú", Kind = FieldKind.ReadOnly, Width = 300 },
                new FieldSpec { Key = "giuong", Label = "Khoa/phòng/giường", Kind = FieldKind.ReadOnly, Width = 300 }
            },
            Actions =
            {
                new ActionSpec
                {
                    Text = "Lập phiếu xuất", Style = ActionStyle.Primary, RequiresSelection = false,
                    Module = Modules.PhieuXuat, PermissionAction = nameof(HanhDongQuyen.Them),
                    Handler = Create
                },
                new ActionSpec
                {
                    Text = "Sửa phiếu", Module = Modules.PhieuXuat,
                    PermissionAction = nameof(HanhDongQuyen.Sua), Handler = Edit
                },
                new ActionSpec
                {
                    Text = "Mở bảng kê", Module = Modules.BangKe,
                    PermissionAction = nameof(HanhDongQuyen.Xem), Handler = OpenBangKe
                },
                new ActionSpec
                {
                    Text = "Hủy phiếu xuất", Style = ActionStyle.Danger,
                    Module = Modules.PhieuXuat, PermissionAction = nameof(HanhDongQuyen.Xoa),
                    Handler = Cancel
                }
            },
            LoadRows = values => DischargeRepository.Search(
                Vals.Str(values, "kw"), Vals.Date(values, "from"), Vals.Date(values, "to"),
                values.TryGetValue("daBiXoa", out var dx) && dx is bool b ? b : null),
            LoadDetail = entity =>
            {
                var px = (PhieuXuatRow)entity;
                return ControllerHelpers.Values(
                    ("ma", px.MaPhieuXuat), ("benhNhan", px.HoTenBenhNhan + " (" + px.MaBenhNhan + ")"),
                    ("ngayXuat", px.NgayXuat), ("hinhThuc", px.HinhThucText),
                    ("chanDoan", px.ChanDoanRaVien), ("tinhTrang", px.TinhTrangRa),
                    ("bacSi", px.TenBacSi), ("ghiChu", px.GhiChu),
                    ("giuong", Join(px.TenKhoa, px.TenPhong, px.TenGiuong)));
            }
        };

        ControllerHelpers.Open(owner, model);
    }

    private static void Create(GridEditorForm form, object? entity)
    {
        var dots = DischargeRepository.ActiveDots();
        if (dots.Count == 0)
            throw new BusinessException("Không có đợt điều trị nào đang mở để lập phiếu xuất viện.");

        var fields = new List<FieldSpec>
        {
            new() { Key = "dot", Label = "Đợt điều trị", Kind = FieldKind.Combo, Width = 420, Items = () => ControllerHelpers.DotItems(dots) },
            new() { Key = "ngayXuat", Label = "Ngày xuất viện", Kind = FieldKind.Date, Width = 180 },
            new() { Key = "chanDoan", Label = "Chẩn đoán ra viện", Width = 380 },
            new() { Key = "tinhTrang", Label = "Tình trạng ra viện", Width = 380 },
            new() { Key = "hinhThuc", Label = "Hình thức ra viện", Kind = FieldKind.Combo, Width = 180, Items = Lookups.DischargeType },
            new() { Key = "bacSi", Label = "Bác sĩ quyết định", Kind = FieldKind.Combo, Width = 240, Items = DischargeRepository.BacSiLookup },
            new() { Key = "ghiChu", Label = "Ghi chú", Width = 380 },
            new() { Key = "closeBed", Label = "Đóng giường", Kind = FieldKind.Check, DefaultText = "Trả giường khi xuất viện" }
        };

        using var dialog = new EntryForm("Lập phiếu xuất viện", fields, ValidateCreate,
            "Chọn đợt điều trị cần kết thúc. Hệ thống sẽ cập nhật đợt điều trị và trả giường.");
        dialog.SetValues(ControllerHelpers.Values(
            ("ngayXuat", DateTime.Now), ("hinhThuc", nameof(HinhThucRaVien.RaVien)),
            ("bacSi", Session.UserId), ("closeBed", true)));
        if (dialog.ShowDialog(form) != DialogResult.OK)
            return;

        var values = dialog.Values;
        var px = new PhieuXuatVien
        {
            NgayXuat = Vals.DateOrNow(values, "ngayXuat"),
            ChanDoanRaVien = Vals.Str(values, "chanDoan"),
            TinhTrangRa = Vals.Str(values, "tinhTrang"),
            HinhThucRaVien = Vals.Str(values, "hinhThuc") ?? nameof(HinhThucRaVien.RaVien),
            GhiChu = Vals.Str(values, "ghiChu"),
            MaBacSiQuyetDinh = Vals.Str(values, "bacSi")
        };
        var maPhieu = DischargeRepository.Create(Vals.Str(values, "dot")!, px, Vals.Bool(values, "closeBed"));
        ControllerHelpers.Log("ThemPhieuXuat", "PhieuXuat: " + maPhieu, null, px.HinhThucRaVien);
        form.LoadData();
        form.ShowInfo("Đã lập phiếu xuất viện " + maPhieu + ".");
    }

    private static void Edit(GridEditorForm form, object? entity)
    {
        if (entity is not PhieuXuatRow row)
            return;
        var fields = new List<FieldSpec>
        {
            new() { Key = "ma", Label = "Mã phiếu", Kind = FieldKind.ReadOnly, Width = 220 },
            new() { Key = "benhNhan", Label = "Bệnh nhân", Kind = FieldKind.ReadOnly, Width = 260 },
            new() { Key = "ngayXuat", Label = "Ngày xuất viện", Kind = FieldKind.Date, Width = 180 },
            new() { Key = "chanDoan", Label = "Chẩn đoán ra viện", Width = 380 },
            new() { Key = "tinhTrang", Label = "Tình trạng ra viện", Width = 380 },
            new() { Key = "hinhThuc", Label = "Hình thức ra viện", Kind = FieldKind.Combo, Width = 180, Items = Lookups.DischargeType },
            new() { Key = "bacSi", Label = "Bác sĩ quyết định", Kind = FieldKind.Combo, Width = 240, Items = DischargeRepository.BacSiLookup },
            new() { Key = "ghiChu", Label = "Ghi chú", Width = 380 }
        };
        using var dialog = new EntryForm("Sửa phiếu xuất viện", fields, ValidateEdit);
        dialog.SetValues(ControllerHelpers.Values(
            ("ma", row.MaPhieuXuat), ("benhNhan", row.HoTenBenhNhan + " (" + row.MaBenhNhan + ")"),
            ("ngayXuat", row.NgayXuat), ("chanDoan", row.ChanDoanRaVien),
            ("tinhTrang", row.TinhTrangRa), ("hinhThuc", row.HinhThucRaVien),
            ("bacSi", row.MaBacSiQuyetDinh), ("ghiChu", row.GhiChu)));
        if (dialog.ShowDialog(form) != DialogResult.OK)
            return;

        var values = dialog.Values;
        var px = new PhieuXuatVien
        {
            NgayXuat = Vals.DateOrNow(values, "ngayXuat"),
            ChanDoanRaVien = Vals.Str(values, "chanDoan"),
            TinhTrangRa = Vals.Str(values, "tinhTrang"),
            HinhThucRaVien = Vals.Str(values, "hinhThuc") ?? nameof(HinhThucRaVien.RaVien),
            GhiChu = Vals.Str(values, "ghiChu"),
            MaBacSiQuyetDinh = Vals.Str(values, "bacSi")
        };
        DischargeRepository.Update(row.MaPhieuXuat, px);
        ControllerHelpers.Log("SuaPhieuXuat", "PhieuXuat: " + row.MaPhieuXuat, row.HinhThucRaVien, px.HinhThucRaVien);
        form.LoadData();
        form.ShowInfo("Đã cập nhật phiếu xuất viện " + row.MaPhieuXuat + ".");
    }

    private static void OpenBangKe(GridEditorForm form, object? entity)
    {
        if (entity is not PhieuXuatRow row)
            return;
        var bangKe = BangKeRepository.GetByDot(row.MaDotDieuTri);
        if (bangKe is null)
            throw new BusinessException("Đợt điều trị chưa có bảng kê chi phí.");
        using var detail = new BangKeDetailForm(bangKe.MaBangKe);
        detail.ShowDialog(form);
        form.LoadData();
    }

    private static void Cancel(GridEditorForm form, object? entity)
    {
        if (entity is not PhieuXuatRow row)
            return;
        if (!form.Confirm($"Hủy phiếu xuất viện {row.MaPhieuXuat} của {row.HoTenBenhNhan}?\n" +
                           "Đợt điều trị sẽ trở lại trạng thái đang điều trị."))
            return;
        DischargeRepository.Cancel(row.MaPhieuXuat);
        ControllerHelpers.Log("HuyPhieuXuat", "PhieuXuat: " + row.MaPhieuXuat, row.TrangThaiDot, TT.DangDieuTri);
        form.LoadData();
    }

    private static string? ValidateCreate(IReadOnlyDictionary<string, object?> values)
    {
        var error = ControllerHelpers.Require(values, "dot", "đợt điều trị")
                    ?? ControllerHelpers.Require(values, "hinhThuc", "hình thức ra viện");
        if (error is not null)
            return error;
        var ngay = Vals.Date(values, "ngayXuat");
        if (ngay is null)
            return "Vui lòng chọn ngày xuất viện.";
        if (ngay > DateTime.Now.AddMinutes(5))
            return "Ngày xuất viện không được lớn hơn thời điểm hiện tại.";
        return null;
    }

    private static string? ValidateEdit(IReadOnlyDictionary<string, object?> values) =>
        Vals.Date(values, "ngayXuat") is null ? "Vui lòng chọn ngày xuất viện." : null;

    private static string Join(params string?[] parts) =>
        string.Join(" - ", parts.Where(p => !string.IsNullOrWhiteSpace(p)));
}
