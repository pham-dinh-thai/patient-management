using QuanLyBenhNhan.Common;
using QuanLyBenhNhan.Data;
using QuanLyBenhNhan.Models;
using QuanLyBenhNhan.Views.Base;

namespace QuanLyBenhNhan.Controllers;

public static class KhoaController
{
    public static void Open(IWin32Window owner)
    {
        var model = new GridEditorModel
        {
            Title = "Quản lý khoa",
            Subtitle = "Danh mục khoa/khối điều trị trong bệnh viện",
            DetailTitle = "Thông tin khoa",
            FormWidth = 1080,
            FormHeight = 720,
            SearchFields =
            {
                new FieldSpec { Key = "kw", Label = "Từ khóa", Width = 280 },
                new FieldSpec
                {
                    Key = "tt", Label = "Trạng thái", Kind = FieldKind.Combo, Width = 180,
                    Items = () => Lookups.ActiveStatus()
                }
            },
            Columns =
            {
                new ColumnSpec { Header = "Mã khoa", Property = nameof(Khoa.MaKhoa), Width = 100 },
                new ColumnSpec { Header = "Tên khoa", Property = nameof(Khoa.TenKhoa), Width = 230, Fill = true },
                new ColumnSpec { Header = "Trưởng khoa", Property = nameof(Khoa.TruongKhoa), Width = 100 },
                new ColumnSpec { Header = "Điện thoại", Property = nameof(Khoa.SoDienThoai), Width = 130 },
                new ColumnSpec { Header = "Mô tả", Property = nameof(Khoa.MoTa), Width = 260 },
                new ColumnSpec { Header = "Trạng thái", Property = nameof(Khoa.TrangThaiText), Width = 120 }
            },
            DetailFields =
            {
                new FieldSpec { Key = "ten", Label = "Tên khoa", Width = 260 },
                new FieldSpec
                {
                    Key = "truongKhoa", Label = "Trưởng khoa", Kind = FieldKind.Combo, Width = 220,
                    Items = () => UserRepository.Lookup()
                },
                new FieldSpec { Key = "sdt", Label = "Điện thoại", Width = 200 },
                new FieldSpec
                {
                    Key = "trangThai", Label = "Trạng thái", Kind = FieldKind.Combo, Width = 180,
                    Items = () => Lookups.ActiveStatus()
                },
                new FieldSpec { Key = "moTa", Label = "Mô tả", Width = 600, FullRow = true }
            },
            Actions =
            {
                new ActionSpec
                {
                    Text = "Thêm khoa", Style = ActionStyle.Primary, RequiresSelection = false,
                    Module = Modules.Khoa, PermissionAction = nameof(HanhDongQuyen.Them),
                    Handler = (form, _) => form.StartNew()
                },
                new ActionSpec
                {
                    Text = "Lưu", Style = ActionStyle.Success, RequiresSelection = false,
                    Module = Modules.Khoa, PermissionAction = nameof(HanhDongQuyen.Sua),
                    Handler = (form, entity) => Save(form, entity, form.GetDetailValues())
                },
                new ActionSpec
                {
                    Text = "Xóa", Style = ActionStyle.Danger,
                    Module = Modules.Khoa, PermissionAction = nameof(HanhDongQuyen.Xoa),
                    Handler = Delete
                }
            },
            LoadRows = values => KhoaRepository.Search(Vals.Str(values, "kw"), Vals.Str(values, "tt")),
            LoadDetail = entity =>
            {
                var k = (Khoa)entity;
                return ControllerHelpers.Values(
                    ("ten", k.TenKhoa), ("truongKhoa", k.TruongKhoa), ("sdt", k.SoDienThoai),
                    ("trangThai", k.TrangThai), ("moTa", k.MoTa));
            },
            NewDetail = () => ControllerHelpers.Values(("trangThai", TT.HoatDong)),
            Save = Save
        };

        ControllerHelpers.Open(owner, model);
    }

    private static void Save(GridEditorForm form, object? entity, IReadOnlyDictionary<string, object?> values)
    {
        var ten = Vals.Str(values, "ten");
        if (string.IsNullOrWhiteSpace(ten))
            throw new BusinessException("Tên khoa không được để trống.");
        if (Vals.Str(values, "trangThai") is null)
            throw new BusinessException("Vui lòng chọn trạng thái khoa.");

        var khoa = new Khoa
        {
            TenKhoa = ten,
            TruongKhoa = Vals.Str(values, "truongKhoa"),
            SoDienThoai = Vals.Str(values, "sdt"),
            MoTa = Vals.Str(values, "moTa"),
            TrangThai = Vals.Str(values, "trangThai")!
        };
        if (entity is Khoa cu)
        {
            khoa.MaKhoa = cu.MaKhoa;
            KhoaRepository.Update(khoa);
            ControllerHelpers.Log("SuaKhoa", "Khoa: " + khoa.MaKhoa, cu.TenKhoa, khoa.TenKhoa);
        }
        else
        {
            KhoaRepository.Insert(khoa);
            ControllerHelpers.Log("ThemKhoa", "Khoa: " + khoa.MaKhoa, null, khoa.TenKhoa);
        }
        form.LoadData();
        form.ShowInfo("Đã lưu khoa " + khoa.MaKhoa + ".");
    }

    private static void Delete(GridEditorForm form, object? entity)
    {
        if (entity is not Khoa khoa)
            return;
        if (!form.Confirm($"Xóa khoa {khoa.TenKhoa}?"))
            return;
        KhoaRepository.Delete(khoa.MaKhoa);
        ControllerHelpers.Log("XoaKhoa", "Khoa: " + khoa.MaKhoa, khoa.TenKhoa, null);
        form.LoadData();
    }
}

public static class PhongController
{
    public static void Open(IWin32Window owner)
    {
        var model = new GridEditorModel
        {
            Title = "Quản lý phòng",
            Subtitle = "Danh mục phòng bệnh thuộc các khoa",
            DetailTitle = "Thông tin phòng",
            FormWidth = 1120,
            FormHeight = 720,
            SearchFields =
            {
                new FieldSpec { Key = "kw", Label = "Từ khóa", Width = 240 },
                new FieldSpec
                {
                    Key = "khoa", Label = "Khoa", Kind = FieldKind.Combo, Width = 220,
                    Items = () => KhoaRepository.Lookup()
                },
                new FieldSpec
                {
                    Key = "tt", Label = "Trạng thái", Kind = FieldKind.Combo, Width = 170,
                    Items = () => Lookups.ActiveStatus()
                }
            },
            Columns =
            {
                new ColumnSpec { Header = "Mã phòng", Property = nameof(PhongRow.MaPhong), Width = 100 },
                new ColumnSpec { Header = "Tên phòng", Property = nameof(PhongRow.TenPhong), Width = 200, Fill = true },
                new ColumnSpec { Header = "Khoa", Property = nameof(PhongRow.TenKhoa), Width = 220 },
                new ColumnSpec { Header = "Loại phòng", Property = nameof(PhongRow.LoaiPhongText), Width = 130 },
                new ColumnSpec { Header = "Số giường", Property = nameof(PhongRow.SoGiuong), Width = 90, RightAlign = true },
                new ColumnSpec { Header = "Trạng thái", Property = nameof(PhongRow.TrangThaiText), Width = 120 }
            },
            DetailFields =
            {
                new FieldSpec
                {
                    Key = "khoa", Label = "Khoa", Kind = FieldKind.Combo, Width = 240,
                    Items = () => KhoaRepository.Lookup()
                },
                new FieldSpec { Key = "ten", Label = "Tên phòng", Width = 220 },
                new FieldSpec
                {
                    Key = "loai", Label = "Loại phòng", Kind = FieldKind.Combo, Width = 180,
                    Items = () => Lookups.RoomType()
                },
                new FieldSpec { Key = "soGiuong", Label = "Số giường", Kind = FieldKind.Number, Width = 120 },
                new FieldSpec
                {
                    Key = "trangThai", Label = "Trạng thái", Kind = FieldKind.Combo, Width = 180,
                    Items = () => Lookups.ActiveStatus()
                }
            },
            Actions =
            {
                new ActionSpec
                {
                    Text = "Thêm phòng", Style = ActionStyle.Primary, RequiresSelection = false,
                    Module = Modules.Phong, PermissionAction = nameof(HanhDongQuyen.Them),
                    Handler = (form, _) => form.StartNew()
                },
                new ActionSpec
                {
                    Text = "Lưu", Style = ActionStyle.Success, RequiresSelection = false,
                    Module = Modules.Phong, PermissionAction = nameof(HanhDongQuyen.Sua),
                    Handler = (form, entity) => Save(form, entity, form.GetDetailValues())
                },
                new ActionSpec
                {
                    Text = "Xóa", Style = ActionStyle.Danger,
                    Module = Modules.Phong, PermissionAction = nameof(HanhDongQuyen.Xoa),
                    Handler = Delete
                }
            },
            LoadRows = values => PhongRepository.Search(Vals.Str(values, "kw"), Vals.Str(values, "khoa"), Vals.Str(values, "tt")),
            LoadDetail = entity =>
            {
                var p = (PhongRow)entity;
                return ControllerHelpers.Values(
                    ("khoa", p.MaKhoa), ("ten", p.TenPhong), ("loai", p.LoaiPhong),
                    ("soGiuong", p.SoGiuong), ("trangThai", p.TrangThai));
            },
            NewDetail = () => ControllerHelpers.Values(("loai", nameof(LoaiPhong.Thuong)), ("trangThai", TT.HoatDong)),
            Save = Save
        };

        ControllerHelpers.Open(owner, model);
    }

    private static void Save(GridEditorForm form, object? entity, IReadOnlyDictionary<string, object?> values)
    {
        var khoa = Vals.Str(values, "khoa");
        var ten = Vals.Str(values, "ten");
        if (khoa is null)
            throw new BusinessException("Vui lòng chọn khoa.");
        if (string.IsNullOrWhiteSpace(ten))
            throw new BusinessException("Tên phòng không được để trống.");
        var soGiuong = Vals.Int(values, "soGiuong");
        if (soGiuong < 0)
            throw new BusinessException("Số giường không hợp lệ.");

        var phong = new Phong
        {
            MaKhoa = khoa,
            TenPhong = ten,
            LoaiPhong = Vals.Str(values, "loai") ?? nameof(LoaiPhong.Thuong),
            SoGiuong = soGiuong,
            TrangThai = Vals.Str(values, "trangThai") ?? TT.HoatDong
        };
        if (entity is PhongRow cu)
        {
            phong.MaPhong = cu.MaPhong;
            PhongRepository.Update(phong);
            ControllerHelpers.Log("SuaPhong", "Phong: " + phong.MaPhong, cu.TenPhong, phong.TenPhong);
        }
        else
        {
            PhongRepository.Insert(phong);
            ControllerHelpers.Log("ThemPhong", "Phong: " + phong.MaPhong, null, phong.TenPhong);
        }
        form.LoadData();
        form.ShowInfo("Đã lưu phòng " + phong.MaPhong + ".");
    }

    private static void Delete(GridEditorForm form, object? entity)
    {
        if (entity is not PhongRow phong)
            return;
        if (!form.Confirm($"Xóa phòng {phong.TenPhong}?"))
            return;
        PhongRepository.Delete(phong.MaPhong);
        ControllerHelpers.Log("XoaPhong", "Phong: " + phong.MaPhong, phong.TenPhong, null);
        form.LoadData();
    }
}

public static class GiuongController
{
    public static void Open(IWin32Window owner)
    {
        var model = new GridEditorModel
        {
            Title = "Quản lý giường",
            Subtitle = "Danh mục giường bệnh và tình trạng sử dụng",
            DetailTitle = "Thông tin giường",
            FormWidth = 1180,
            FormHeight = 740,
            SearchFields =
            {
                new FieldSpec { Key = "kw", Label = "Từ khóa", Width = 220 },
                new FieldSpec
                {
                    Key = "phong", Label = "Phòng", Kind = FieldKind.Combo, Width = 220,
                    Items = () => PhongRepository.Lookup()
                },
                new FieldSpec { Key = "conTrong", Label = "Còn trống", Kind = FieldKind.Check }
            },
            Columns =
            {
                new ColumnSpec { Header = "Mã giường", Property = nameof(GiuongRow.MaGiuong), Width = 100 },
                new ColumnSpec { Header = "Giường", Property = nameof(GiuongRow.TenGiuong), Width = 130 },
                new ColumnSpec { Header = "Phòng", Property = nameof(GiuongRow.TenPhong), Width = 140 },
                new ColumnSpec { Header = "Khoa", Property = nameof(GiuongRow.TenKhoa), Width = 200, Fill = true },
                new ColumnSpec { Header = "Loại", Property = nameof(GiuongRow.LoaiGiuong), Width = 100 },
                new ColumnSpec { Header = "Giá/ngày", Property = nameof(GiuongRow.GiaGiuong), Width = 120, Format = "N0", RightAlign = true },
                new ColumnSpec { Header = "Trạng thái", Property = nameof(GiuongRow.TrangThaiText), Width = 120 },
                new ColumnSpec { Header = "Bệnh nhân", Property = nameof(GiuongRow.HoTenBenhNhan), Width = 170 }
            },
            DetailFields =
            {
                new FieldSpec
                {
                    Key = "phong", Label = "Phòng", Kind = FieldKind.Combo, Width = 230,
                    Items = () => PhongRepository.Lookup()
                },
                new FieldSpec { Key = "ten", Label = "Tên giường", Width = 160 },
                new FieldSpec
                {
                    Key = "loai", Label = "Loại giường", Kind = FieldKind.Combo, Width = 180,
                    Items = () => Lookups.BedType()
                },
                new FieldSpec { Key = "gia", Label = "Giá/ngày", Kind = FieldKind.Number, Width = 160 },
                new FieldSpec
                {
                    Key = "trangThai", Label = "Trạng thái", Kind = FieldKind.Combo, Width = 180,
                    Items = () => Lookups.BedStatus()
                }
            },
            Actions =
            {
                new ActionSpec
                {
                    Text = "Thêm giường", Style = ActionStyle.Primary, RequiresSelection = false,
                    Module = Modules.Giuong, PermissionAction = nameof(HanhDongQuyen.Them),
                    Handler = (form, _) => form.StartNew()
                },
                new ActionSpec
                {
                    Text = "Lưu", Style = ActionStyle.Success, RequiresSelection = false,
                    Module = Modules.Giuong, PermissionAction = nameof(HanhDongQuyen.Sua),
                    Handler = (form, entity) => Save(form, entity, form.GetDetailValues())
                },
                new ActionSpec
                {
                    Text = "Xóa", Style = ActionStyle.Danger,
                    Module = Modules.Giuong, PermissionAction = nameof(HanhDongQuyen.Xoa),
                    Handler = Delete
                }
            },
            LoadRows = values => GiuongRepository.Search(Vals.Str(values, "kw"), Vals.Str(values, "phong"),
                values.TryGetValue("conTrong", out var ct) && ct is bool b ? b : null),
            LoadDetail = entity =>
            {
                var g = (GiuongRow)entity;
                return ControllerHelpers.Values(
                    ("phong", g.MaPhong), ("ten", g.TenGiuong), ("loai", g.LoaiGiuong),
                    ("gia", g.GiaGiuong), ("trangThai", g.TrangThai));
            },
            NewDetail = () => ControllerHelpers.Values(("loai", "Thường"), ("trangThai", TT.Trong)),
            Save = Save
        };

        ControllerHelpers.Open(owner, model);
    }

    private static void Save(GridEditorForm form, object? entity, IReadOnlyDictionary<string, object?> values)
    {
        var phong = Vals.Str(values, "phong");
        var ten = Vals.Str(values, "ten");
        if (phong is null)
            throw new BusinessException("Vui lòng chọn phòng.");
        if (string.IsNullOrWhiteSpace(ten))
            throw new BusinessException("Tên giường không được để trống.");
        var gia = Vals.Dec(values, "gia");
        if (gia < 0)
            throw new BusinessException("Giá giường không hợp lệ.");

        var giuong = new Giuong
        {
            MaPhong = phong,
            TenGiuong = ten,
            LoaiGiuong = Vals.Str(values, "loai"),
            GiaGiuong = gia,
            TrangThai = Vals.Str(values, "trangThai") ?? TT.Trong
        };
        if (entity is GiuongRow cu)
        {
            giuong.MaGiuong = cu.MaGiuong;
            GiuongRepository.Update(giuong);
            ControllerHelpers.Log("SuaGiuong", "Giuong: " + giuong.MaGiuong, cu.TrangThai, giuong.TrangThai);
        }
        else
        {
            GiuongRepository.Insert(giuong);
            ControllerHelpers.Log("ThemGiuong", "Giuong: " + giuong.MaGiuong, null, giuong.TenGiuong);
        }
        form.LoadData();
        form.ShowInfo("Đã lưu giường " + giuong.MaGiuong + ".");
    }

    private static void Delete(GridEditorForm form, object? entity)
    {
        if (entity is not GiuongRow giuong)
            return;
        if (!form.Confirm($"Xóa giường {giuong.TenGiuong} - {giuong.TenPhong}?"))
            return;
        GiuongRepository.Delete(giuong.MaGiuong);
        ControllerHelpers.Log("XoaGiuong", "Giuong: " + giuong.MaGiuong, giuong.TenGiuong, null);
        form.LoadData();
    }
}

public static class DichVuController
{
    public static void Open(IWin32Window owner)
    {
        var model = new GridEditorModel
        {
            Title = "Quản lý dịch vụ",
            Subtitle = "Danh mục dịch vụ, đơn giá và phạm vi thanh toán BHYT",
            DetailTitle = "Thông tin dịch vụ",
            FormWidth = 1180,
            FormHeight = 740,
            SearchFields =
            {
                new FieldSpec { Key = "kw", Label = "Từ khóa", Width = 280 },
                new FieldSpec { Key = "daXoa", Label = "Đã xóa", Kind = FieldKind.Check }
            },
            Columns =
            {
                new ColumnSpec { Header = "Mã DV", Property = nameof(DichVu.MaDichVu), Width = 90 },
                new ColumnSpec { Header = "Tên dịch vụ", Property = nameof(DichVu.TenDichVu), Width = 260, Fill = true },
                new ColumnSpec { Header = "Nhóm", Property = nameof(DichVu.NhomDichVu), Width = 150 },
                new ColumnSpec { Header = "Đơn vị", Property = nameof(DichVu.DonViTinh), Width = 80 },
                new ColumnSpec { Header = "Đơn giá", Property = nameof(DichVu.DonGia), Width = 120, Format = "N0", RightAlign = true },
                new ColumnSpec { Header = "BHYT", Property = nameof(DichVu.BHYTText), Width = 70 },
                new ColumnSpec { Header = "Tình trạng", Property = nameof(DichVu.DaXoaText), Width = 100 }
            },
            DetailFields =
            {
                new FieldSpec { Key = "ten", Label = "Tên dịch vụ", Width = 320 },
                new FieldSpec { Key = "nhom", Label = "Nhóm dịch vụ", Width = 200 },
                new FieldSpec { Key = "dvt", Label = "Đơn vị tính", Width = 140 },
                new FieldSpec { Key = "gia", Label = "Đơn giá", Kind = FieldKind.Number, Width = 160 },
                new FieldSpec { Key = "bhyt", Label = "Trong phạm vi BHYT", Kind = FieldKind.Check },
                new FieldSpec { Key = "daXoa", Label = "Đã xóa", Kind = FieldKind.ReadOnly, Width = 100 }
            },
            Actions =
            {
                new ActionSpec
                {
                    Text = "Thêm dịch vụ", Style = ActionStyle.Primary, RequiresSelection = false,
                    Module = Modules.DichVu, PermissionAction = nameof(HanhDongQuyen.Them),
                    Handler = (form, _) => form.StartNew()
                },
                new ActionSpec
                {
                    Text = "Lưu", Style = ActionStyle.Success, RequiresSelection = false,
                    Module = Modules.DichVu, PermissionAction = nameof(HanhDongQuyen.Sua),
                    Handler = (form, entity) => Save(form, entity, form.GetDetailValues())
                },
                new ActionSpec
                {
                    Text = "Ngừng sử dụng", Style = ActionStyle.Danger,
                    Module = Modules.DichVu, PermissionAction = nameof(HanhDongQuyen.Xoa),
                    Handler = (form, entity) =>
                    {
                        if (entity is not DichVu dv) return;
                        if (!form.Confirm($"Ngừng sử dụng dịch vụ {dv.TenDichVu}?")) return;
                        DichVuRepository.SoftDelete(dv.MaDichVu);
                        ControllerHelpers.Log("XoaDichVu", "DichVu: " + dv.MaDichVu, dv.TenDichVu, "DaXoa");
                        form.LoadData();
                    }
                },
                new ActionSpec
                {
                    Text = "Khôi phục", RequiresSelection = true,
                    Module = Modules.DichVu, PermissionAction = nameof(HanhDongQuyen.Sua),
                    Handler = (form, entity) =>
                    {
                        if (entity is not DichVu dv) return;
                        DichVuRepository.Restore(dv.MaDichVu);
                        ControllerHelpers.Log("KhoiPhucDichVu", "DichVu: " + dv.MaDichVu, "DaXoa", dv.TenDichVu);
                        form.LoadData();
                    }
                }
            },
            LoadRows = values => DichVuRepository.Search(Vals.Str(values, "kw"),
                values.TryGetValue("daXoa", out var dx) && dx is bool b ? b : null),
            LoadDetail = entity =>
            {
                var dv = (DichVu)entity;
                return ControllerHelpers.Values(
                    ("ten", dv.TenDichVu), ("nhom", dv.NhomDichVu), ("dvt", dv.DonViTinh),
                    ("gia", dv.DonGia), ("bhyt", dv.TrongPhamViBHYT), ("daXoa", dv.DaXoaText));
            },
            NewDetail = () => ControllerHelpers.Values(("bhyt", true)),
            Save = Save
        };

        ControllerHelpers.Open(owner, model);
    }

    private static void Save(GridEditorForm form, object? entity, IReadOnlyDictionary<string, object?> values)
    {
        var ten = Vals.Str(values, "ten");
        if (string.IsNullOrWhiteSpace(ten))
            throw new BusinessException("Tên dịch vụ không được để trống.");
        var gia = Vals.Dec(values, "gia");
        if (gia < 0)
            throw new BusinessException("Đơn giá không hợp lệ.");

        var dv = new DichVu
        {
            TenDichVu = ten,
            NhomDichVu = Vals.Str(values, "nhom"),
            DonViTinh = Vals.Str(values, "dvt"),
            DonGia = gia,
            TrongPhamViBHYT = Vals.Bool(values, "bhyt")
        };
        if (entity is DichVu cu)
        {
            dv.MaDichVu = cu.MaDichVu;
            DichVuRepository.Update(dv);
            ControllerHelpers.Log("SuaDichVu", "DichVu: " + dv.MaDichVu, cu.TenDichVu, dv.TenDichVu);
        }
        else
        {
            DichVuRepository.Insert(dv);
            ControllerHelpers.Log("ThemDichVu", "DichVu: " + dv.MaDichVu, null, dv.TenDichVu);
        }
        form.LoadData();
        form.ShowInfo("Đã lưu dịch vụ " + dv.MaDichVu + ".");
    }
}

public static class PayerTypeController
{
    public static void Open(IWin32Window owner)
    {
        var model = new GridEditorModel
        {
            Title = "Quản lý loại đối tượng thanh toán",
            Subtitle = "Tỷ lệ hưởng BHYT áp dụng khi tính hoá đơn viện phí",
            DetailTitle = "Thông tin loại đối tượng",
            FormWidth = 1060,
            FormHeight = 700,
            SearchFields =
            {
                new FieldSpec { Key = "kw", Label = "Từ khóa", Width = 280 },
                new FieldSpec { Key = "bhyt", Label = "Là BHYT", Kind = FieldKind.Check }
            },
            Columns =
            {
                new ColumnSpec { Header = "Mã loại", Property = nameof(LoaiDoiTuongThanhToan.MaLoai), Width = 100 },
                new ColumnSpec { Header = "Tên loại", Property = nameof(LoaiDoiTuongThanhToan.TenLoai), Width = 260, Fill = true },
                new ColumnSpec { Header = "Tỷ lệ hưởng", Property = nameof(LoaiDoiTuongThanhToan.TyLePercent), Width = 140 },
                new ColumnSpec { Header = "BHYT", Property = nameof(LoaiDoiTuongThanhToan.BHYTText), Width = 80 },
                new ColumnSpec { Header = "Mô tả", Property = nameof(LoaiDoiTuongThanhToan.MoTa), Width = 320 }
            },
            DetailFields =
            {
                new FieldSpec { Key = "ten", Label = "Tên loại", Width = 320 },
                new FieldSpec { Key = "tyle", Label = "Tỷ lệ hưởng (0..1)", Kind = FieldKind.Number, Width = 160 },
                new FieldSpec { Key = "bhyt", Label = "Là BHYT", Kind = FieldKind.Check },
                new FieldSpec { Key = "moTa", Label = "Mô tả", Width = 500, FullRow = true }
            },
            Actions =
            {
                new ActionSpec
                {
                    Text = "Thêm loại", Style = ActionStyle.Primary, RequiresSelection = false,
                    Module = Modules.LoaiDoiTuong, PermissionAction = nameof(HanhDongQuyen.Them),
                    Handler = (form, _) => form.StartNew()
                },
                new ActionSpec
                {
                    Text = "Lưu", Style = ActionStyle.Success, RequiresSelection = false,
                    Module = Modules.LoaiDoiTuong, PermissionAction = nameof(HanhDongQuyen.Sua),
                    Handler = (form, entity) => Save(form, entity, form.GetDetailValues())
                },
                new ActionSpec
                {
                    Text = "Xóa", Style = ActionStyle.Danger,
                    Module = Modules.LoaiDoiTuong, PermissionAction = nameof(HanhDongQuyen.Xoa),
                    Handler = Delete
                }
            },
            LoadRows = values => LoaiDoiTuongRepository.Search(Vals.Str(values, "kw"),
                values.TryGetValue("bhyt", out var b) && b is bool bb ? bb : null),
            LoadDetail = entity =>
            {
                var l = (LoaiDoiTuongThanhToan)entity;
                return ControllerHelpers.Values(
                    ("ten", l.TenLoai), ("tyle", l.TyLeHuong), ("bhyt", l.LaBHYT), ("moTa", l.MoTa));
            },
            NewDetail = () => ControllerHelpers.Values(("tyle", 1m), ("bhyt", true)),
            Save = Save
        };

        ControllerHelpers.Open(owner, model);
    }

    private static void Save(GridEditorForm form, object? entity, IReadOnlyDictionary<string, object?> values)
    {
        var ten = Vals.Str(values, "ten");
        if (string.IsNullOrWhiteSpace(ten))
            throw new BusinessException("Tên loại đối tượng không được để trống.");
        var tyLe = Vals.Dec(values, "tyle");
        if (tyLe < 0 || tyLe > 1)
            throw new BusinessException("Tỷ lệ hưởng phải nằm trong khoảng 0..1.");
        var laBhyt = Vals.Bool(values, "bhyt");
        if (!laBhyt && tyLe != 0)
            throw new BusinessException("Đối tượng không phải BHYT phải có tỷ lệ hưởng bằng 0.");

        var loai = new LoaiDoiTuongThanhToan
        {
            TenLoai = ten,
            TyLeHuong = tyLe,
            LaBHYT = laBhyt,
            MoTa = Vals.Str(values, "moTa")
        };
        if (entity is LoaiDoiTuongThanhToan cu)
        {
            loai.MaLoai = cu.MaLoai;
            LoaiDoiTuongRepository.Update(loai);
            ControllerHelpers.Log("SuaLoaiDoiTuong", "LoaiDoiTuong: " + loai.MaLoai, cu.TenLoai, loai.TenLoai);
        }
        else
        {
            LoaiDoiTuongRepository.Insert(loai);
            ControllerHelpers.Log("ThemLoaiDoiTuong", "LoaiDoiTuong: " + loai.MaLoai, null, loai.TenLoai);
        }
        form.LoadData();
        form.ShowInfo("Đã lưu loại đối tượng " + loai.MaLoai + ".");
    }

    private static void Delete(GridEditorForm form, object? entity)
    {
        if (entity is not LoaiDoiTuongThanhToan loai)
            return;
        if (!form.Confirm($"Xóa loại đối tượng {loai.TenLoai}?"))
            return;
        LoaiDoiTuongRepository.Delete(loai.MaLoai);
        ControllerHelpers.Log("XoaLoaiDoiTuong", "LoaiDoiTuong: " + loai.MaLoai, loai.TenLoai, null);
        form.LoadData();
    }
}
