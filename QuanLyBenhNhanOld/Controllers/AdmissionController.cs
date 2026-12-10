using QuanLyBenhNhan.Common;
using QuanLyBenhNhan.Data;
using QuanLyBenhNhan.Models;
using QuanLyBenhNhan.Views;
using QuanLyBenhNhan.Views.Base;

namespace QuanLyBenhNhan.Controllers;

public static class AdmissionController
{
    public static void Open(IWin32Window owner)
    {
        var model = new GridEditorModel
        {
            Title = "Quản lý phiếu nhập viện",
            Subtitle = "Tiếp nhận bệnh nhân vào điều trị nội trú, phân giường và theo dõi đợt điều trị",
            DetailTitle = "Thông tin phiếu nhập viện",
            FormWidth = 1320,
            FormHeight = 800,
            DetailHeight = 300,
            SearchFields =
            {
                new FieldSpec { Key = "kw", Label = "Từ khóa (mã phiếu, bệnh nhân, số BA)", Width = 300 },
                new FieldSpec { Key = "from", Label = "Từ ngày", Kind = FieldKind.Date, Width = 150 },
                new FieldSpec { Key = "to", Label = "Đến ngày", Kind = FieldKind.Date, Width = 150 },
                new FieldSpec { Key = "daBiXoa", Label = "Đã hủy", Kind = FieldKind.Check }
            },
            Columns =
            {
                new ColumnSpec { Header = "Mã phiếu", Property = nameof(PhieuNhapRow.MaPhieuNhap), Width = 130 },
                new ColumnSpec { Header = "Bệnh nhân", Property = nameof(PhieuNhapRow.HoTenBenhNhan), Width = 190, Fill = true },
                new ColumnSpec { Header = "Ngày nhập", Property = nameof(PhieuNhapRow.NgayNhap), Width = 105, Format = "dd/MM/yyyy" },
                new ColumnSpec { Header = "Đối tượng", Property = nameof(PhieuNhapRow.TenLoai), Width = 160 },
                new ColumnSpec { Header = "Khoa", Property = nameof(PhieuNhapRow.TenKhoa), Width = 180 },
                new ColumnSpec { Header = "Phòng", Property = nameof(PhieuNhapRow.TenPhong), Width = 100 },
                new ColumnSpec { Header = "Giường", Property = nameof(PhieuNhapRow.TenGiuong), Width = 90 },
                new ColumnSpec { Header = "Trạng thái", Property = nameof(PhieuNhapRow.TrangThaiText), Width = 120 },
                new ColumnSpec { Header = "Đã hủy", Property = nameof(PhieuNhapRow.DaBiXoaText), Width = 80 }
            },
            DetailFields =
            {
                new FieldSpec { Key = "ma", Label = "Mã phiếu", Kind = FieldKind.ReadOnly, Width = 200 },
                new FieldSpec { Key = "benhNhan", Label = "Bệnh nhân", Kind = FieldKind.ReadOnly, Width = 260 },
                new FieldSpec { Key = "doiTuong", Label = "Đối tượng", Kind = FieldKind.ReadOnly, Width = 220 },
                new FieldSpec
                {
                    Key = "giuong", Label = "Giường hiện tại", Kind = FieldKind.ReadOnly, Width = 240
                },
                new FieldSpec { Key = "ngayNhap", Label = "Ngày nhập", Kind = FieldKind.ReadOnly, Width = 160 },
                new FieldSpec { Key = "soBenhAn", Label = "Số bệnh án", Kind = FieldKind.ReadOnly, Width = 160 },
                new FieldSpec { Key = "lyDo", Label = "Lý do vào viện", Kind = FieldKind.ReadOnly, Width = 460, FullRow = true },
                new FieldSpec { Key = "chanDoan", Label = "Chẩn đoán sơ bộ", Kind = FieldKind.ReadOnly, Width = 300 },
                new FieldSpec { Key = "tinhTrang", Label = "Tình trạng lúc vào", Kind = FieldKind.ReadOnly, Width = 300 },
                new FieldSpec { Key = "nguoiLap", Label = "Người lập", Kind = FieldKind.ReadOnly, Width = 200 },
                new FieldSpec { Key = "dot", Label = "Đợt điều trị", Kind = FieldKind.ReadOnly, Width = 200 }
            },
            Actions =
            {
                new ActionSpec
                {
                    Text = "Lập phiếu nhập", Style = ActionStyle.Primary, RequiresSelection = false,
                    Module = Modules.PhieuNhap, PermissionAction = nameof(HanhDongQuyen.Them),
                    Handler = Create
                },
                new ActionSpec
                {
                    Text = "Sửa phiếu", Module = Modules.PhieuNhap,
                    PermissionAction = nameof(HanhDongQuyen.Sua), Handler = Edit
                },
                new ActionSpec
                {
                    Text = "Mở bảng kê", Module = Modules.BangKe,
                    PermissionAction = nameof(HanhDongQuyen.Xem), Handler = OpenBangKe
                },
                new ActionSpec
                {
                    Text = "Hủy phiếu nhập", Style = ActionStyle.Danger,
                    Module = Modules.PhieuNhap, PermissionAction = nameof(HanhDongQuyen.Xoa),
                    Handler = Cancel
                }
            },
            LoadRows = values => AdmissionRepository.Search(
                Vals.Str(values, "kw"), Vals.Date(values, "from"), Vals.Date(values, "to"),
                values.TryGetValue("daBiXoa", out var dx) && dx is bool b ? b : null),
            LoadDetail = entity =>
            {
                var pn = (PhieuNhapRow)entity;
                return ControllerHelpers.Values(
                    ("ma", pn.MaPhieuNhap), ("benhNhan", pn.HoTenBenhNhan + " (" + pn.MaBenhNhan + ")"),
                    ("doiTuong", pn.TenLoai), ("giuong", Join(pn.TenKhoa, pn.TenPhong, pn.TenGiuong)),
                    ("ngayNhap", pn.NgayNhap), ("soBenhAn", pn.SoBenhAn), ("lyDo", pn.LyDoVaoVien),
                    ("chanDoan", pn.ChanDoanSoBo), ("tinhTrang", pn.TinhTrangLucVao),
                    ("nguoiLap", pn.TenNguoiLap), ("dot", pn.MaDotDieuTri));
            }
        };

        ControllerHelpers.Open(owner, model);
    }

    private static void Create(GridEditorForm form, object? entity)
    {
        var fields = new List<FieldSpec>
        {
            new() { Key = "benhNhan", Label = "Bệnh nhân", Kind = FieldKind.Combo, Width = 340, Items = BenhNhanRepository.Lookup },
            new() { Key = "doiTuong", Label = "Đối tượng thanh toán", Kind = FieldKind.Combo, Width = 300, Items = LoaiDoiTuongRepository.Lookup },
            new() { Key = "giuong", Label = "Giường trống", Kind = FieldKind.Combo, Width = 420, Items = () => BedItems() },
            new() { Key = "ngayNhap", Label = "Ngày nhập viện", Kind = FieldKind.Date, Width = 180 },
            new() { Key = "soBenhAn", Label = "Số bệnh án", Width = 180 },
            new() { Key = "lyDo", Label = "Lý do vào viện", Width = 360 },
            new() { Key = "chanDoan", Label = "Chẩn đoán sơ bộ", Width = 360 },
            new() { Key = "tinhTrang", Label = "Tình trạng lúc vào", Width = 360 },
            new() { Key = "nguoiLap", Label = "Người lập phiếu", Kind = FieldKind.ReadOnly, Width = 220 }
        };

        using var dialog = new EntryForm("Lập phiếu nhập viện", fields, ValidateCreate,
            "Chọn bệnh nhân, đối tượng thanh toán và giường còn trống. Mã phiếu do hệ thống tự sinh.");
        dialog.SetValues(ControllerHelpers.Values(("nguoiLap", Session.UserName), ("ngayNhap", DateTime.Now)));
        if (dialog.ShowDialog(form) != DialogResult.OK)
            return;

        var values = dialog.Values;
        var pn = new PhieuNhapVien
        {
            MaBenhNhan = Vals.Str(values, "benhNhan")!,
            MaDoiTuongThanhToan = Vals.Str(values, "doiTuong")!,
            NgayNhap = Vals.DateOrNow(values, "ngayNhap"),
            LyDoVaoVien = Vals.Str(values, "lyDo"),
            ChanDoanSoBo = Vals.Str(values, "chanDoan"),
            TinhTrangLucVao = Vals.Str(values, "tinhTrang"),
            SoBenhAn = Vals.Str(values, "soBenhAn")
        };

        var maPhieu = AdmissionRepository.Create(pn, Vals.Str(values, "giuong")!);
        ControllerHelpers.Log("ThemPhieuNhap", "PhieuNhap: " + maPhieu, null, pn.MaBenhNhan);
        form.LoadData();
        form.ShowInfo("Đã lập phiếu nhập viện " + maPhieu + ".\nĐợt điều trị đã được tạo và giường đã được phân.");
    }

    private static void Edit(GridEditorForm form, object? entity)
    {
        if (entity is not PhieuNhapRow row)
            return;

        var fields = new List<FieldSpec>
        {
            new() { Key = "ma", Label = "Mã phiếu", Kind = FieldKind.ReadOnly, Width = 220 },
            new() { Key = "benhNhan", Label = "Bệnh nhân", Kind = FieldKind.Combo, Width = 340, Items = BenhNhanRepository.Lookup },
            new() { Key = "doiTuong", Label = "Đối tượng thanh toán", Kind = FieldKind.Combo, Width = 320, Items = LoaiDoiTuongRepository.Lookup },
            new() { Key = "giuong", Label = "Giường", Kind = FieldKind.Combo, Width = 420, Items = () => BedItems(row.MaGiuong) },
            new() { Key = "ngayNhap", Label = "Ngày nhập viện", Kind = FieldKind.Date, Width = 180 },
            new() { Key = "soBenhAn", Label = "Số bệnh án", Width = 180 },
            new() { Key = "lyDo", Label = "Lý do vào viện", Width = 360 },
            new() { Key = "chanDoan", Label = "Chẩn đoán sơ bộ", Width = 360 },
            new() { Key = "tinhTrang", Label = "Tình trạng lúc vào", Width = 360 }
        };

        using var dialog = new EntryForm("Sửa phiếu nhập viện", fields, ValidateEdit,
            "Không thể đổi bệnh nhân của phiếu đã lập. Có thể đổi đối tượng thanh toán hoặc chuyển giường.");
        dialog.SetValues(ControllerHelpers.Values(
            ("ma", row.MaPhieuNhap), ("benhNhan", row.MaBenhNhan), ("doiTuong", row.MaDoiTuongThanhToan),
            ("giuong", string.IsNullOrWhiteSpace(row.MaGiuong) ? null : row.MaGiuong),
            ("ngayNhap", row.NgayNhap), ("soBenhAn", row.SoBenhAn), ("lyDo", row.LyDoVaoVien),
            ("chanDoan", row.ChanDoanSoBo), ("tinhTrang", row.TinhTrangLucVao)));
        if (dialog.ShowDialog(form) != DialogResult.OK)
            return;

        var values = dialog.Values;
        var pn = new PhieuNhapVien
        {
            MaPhieuNhap = row.MaPhieuNhap,
            MaBenhNhan = Vals.Str(values, "benhNhan")!,
            MaDoiTuongThanhToan = Vals.Str(values, "doiTuong")!,
            NgayNhap = Vals.DateOrNow(values, "ngayNhap"),
            LyDoVaoVien = Vals.Str(values, "lyDo"),
            ChanDoanSoBo = Vals.Str(values, "chanDoan"),
            TinhTrangLucVao = Vals.Str(values, "tinhTrang"),
            SoBenhAn = Vals.Str(values, "soBenhAn")
        };
        AdmissionRepository.Update(pn, Vals.Str(values, "giuong"));
        ControllerHelpers.Log("SuaPhieuNhap", "PhieuNhap: " + row.MaPhieuNhap, row.MaDoiTuongThanhToan,
            pn.MaDoiTuongThanhToan);
        form.LoadData();
        form.ShowInfo("Đã cập nhật phiếu nhập viện " + row.MaPhieuNhap + ".");
    }

    private static void OpenBangKe(GridEditorForm form, object? entity)
    {
        if (entity is not PhieuNhapRow row)
            return;
        if (string.IsNullOrWhiteSpace(row.MaDotDieuTri))
            throw new BusinessException("Phiếu nhập viện chưa có đợt điều trị.");
        if (string.IsNullOrWhiteSpace(row.MaBangKe))
            throw new BusinessException("Đợt điều trị chưa có bảng kê. Hãy lập bảng kê tại màn hình Quản lý bảng kê chi phí.");
        using var detail = new BangKeDetailForm(row.MaBangKe);
        detail.ShowDialog(form);
        form.LoadData();
    }

    private static void Cancel(GridEditorForm form, object? entity)
    {
        if (entity is not PhieuNhapRow row)
            return;
        if (!form.Confirm($"Hủy phiếu nhập viện {row.MaPhieuNhap} của {row.HoTenBenhNhan}?\n" +
                           "Đợt điều trị sẽ bị đóng và giường được trả lại."))
            return;
        AdmissionRepository.Cancel(row.MaPhieuNhap, "Hủy phiếu nhập viện");
        ControllerHelpers.Log("HuyPhieuNhap", "PhieuNhap: " + row.MaPhieuNhap, row.TrangThai, TT.DaHuy);
        form.LoadData();
    }

    private static string? ValidateCreate(IReadOnlyDictionary<string, object?> values)
    {
        var error = ControllerHelpers.Require(values, "benhNhan", "bệnh nhân")
                    ?? ControllerHelpers.Require(values, "doiTuong", "đối tượng thanh toán")
                    ?? ControllerHelpers.Require(values, "giuong", "giường trống");
        if (error is not null)
            return error;
        var ngay = Vals.Date(values, "ngayNhap");
        if (ngay is null)
            return "Vui lòng chọn ngày nhập viện.";
        if (ngay > DateTime.Now.AddMinutes(5))
            return "Ngày nhập viện không được lớn hơn thời điểm hiện tại.";
        return null;
    }

    private static string? ValidateEdit(IReadOnlyDictionary<string, object?> values) =>
        ControllerHelpers.Require(values, "benhNhan", "bệnh nhân")
        ?? ControllerHelpers.Require(values, "doiTuong", "đối tượng thanh toán");

    private static List<LookupItem> BedItems(string? includeBed = null)
    {
        var beds = GiuongRepository.Available();
        if (!string.IsNullOrWhiteSpace(includeBed) && beds.All(b => b.MaGiuong != includeBed))
        {
            var current = GiuongRepository.GetRow(includeBed);
            if (current is not null)
                beds.Insert(0, current);
        }
        return beds.Select(b => new LookupItem
        {
            Id = b.MaGiuong,
            Name = $"{b.TenKhoa} - {b.TenPhong} - {b.TenGiuong} ({Ui.Money(b.GiaGiuong)}/ngày)",
            Tag = b
        }).ToList();
    }

    private static string Join(params string?[] parts) =>
        string.Join(" - ", parts.Where(p => !string.IsNullOrWhiteSpace(p)));
}
