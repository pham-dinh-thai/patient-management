using QuanLyBenhNhan.Common;
using QuanLyBenhNhan.Data;
using QuanLyBenhNhan.Models;
using QuanLyBenhNhan.Views.Base;

namespace QuanLyBenhNhan.Controllers;

public static class PatientController
{
    public static void Open(IWin32Window owner)
    {
        var model = new GridEditorModel
        {
            Title = "Quản lý bệnh nhân",
            Subtitle = "Tiếp nhận, cập nhật hồ sơ hành chính của bệnh nhân",
            DetailTitle = "Thông tin bệnh nhân",
            FormWidth = 1260,
            FormHeight = 820,
            DetailHeight = 320,
            SearchFields =
            {
                new FieldSpec { Key = "kw", Label = "Từ khóa (mã, họ tên, CCCD, BHYT, SĐT)", Width = 360 }
            },
            Columns =
            {
                new ColumnSpec { Header = "Mã BN", Property = nameof(BenhNhan.MaBenhNhan), Width = 90 },
                new ColumnSpec { Header = "Họ tên", Property = nameof(BenhNhan.HoTen), Width = 210, Fill = true },
                new ColumnSpec { Header = "Ngày sinh", Property = nameof(BenhNhan.NgaySinh), Width = 110, Format = "dd/MM/yyyy" },
                new ColumnSpec { Header = "Giới tính", Property = nameof(BenhNhan.GioiTinh), Width = 80 },
                new ColumnSpec { Header = "CCCD", Property = nameof(BenhNhan.SoCCCD), Width = 130 },
                new ColumnSpec { Header = "BHYT", Property = nameof(BenhNhan.SoBHYT), Width = 140 },
                new ColumnSpec { Header = "Điện thoại", Property = nameof(BenhNhan.SoDienThoai), Width = 120 },
                new ColumnSpec { Header = "Địa chỉ", Property = nameof(BenhNhan.DiaChi), Width = 240 }
            },
            DetailFields =
            {
                new FieldSpec { Key = "ten", Label = "Họ và tên", Width = 260 },
                new FieldSpec { Key = "ngaySinh", Label = "Ngày sinh", Kind = FieldKind.Date, Width = 160 },
                new FieldSpec
                {
                    Key = "gioiTinh", Label = "Giới tính", Kind = FieldKind.Combo, Width = 140,
                    Items = () => Lookups.Gender()
                },
                new FieldSpec { Key = "cccd", Label = "Số CCCD", Width = 200 },
                new FieldSpec { Key = "bhyt", Label = "Số BHYT", Width = 220 },
                new FieldSpec { Key = "sdt", Label = "Điện thoại", Width = 180 },
                new FieldSpec { Key = "ngheNghiep", Label = "Nghề nghiệp", Width = 200 },
                new FieldSpec { Key = "danToc", Label = "Dân tộc", Width = 150 },
                new FieldSpec { Key = "nguoiThan", Label = "Người thân", Width = 220 },
                new FieldSpec { Key = "diaChi", Label = "Địa chỉ", Width = 240 }
            },
            Actions =
            {
                new ActionSpec
                {
                    Text = "Thêm bệnh nhân", Style = ActionStyle.Primary, RequiresSelection = false,
                    Module = Modules.BenhNhan, PermissionAction = nameof(HanhDongQuyen.Them),
                    Handler = (form, _) => form.StartNew()
                },
                new ActionSpec
                {
                    Text = "Lưu thông tin", Style = ActionStyle.Success, RequiresSelection = false,
                    Module = Modules.BenhNhan, PermissionAction = nameof(HanhDongQuyen.Sua),
                    Handler = (form, entity) => Save(form, entity, form.GetDetailValues())
                },
                new ActionSpec
                {
                    Text = "Xóa bệnh nhân", Style = ActionStyle.Danger,
                    Module = Modules.BenhNhan, PermissionAction = nameof(HanhDongQuyen.Xoa),
                    Handler = Delete
                }
            },
            LoadRows = values => BenhNhanRepository.Search(Vals.Str(values, "kw")),
            LoadDetail = entity =>
            {
                var bn = (BenhNhan)entity;
                return ControllerHelpers.Values(
                    ("ten", bn.HoTen), ("ngaySinh", bn.NgaySinh), ("gioiTinh", bn.GioiTinh),
                    ("cccd", bn.SoCCCD), ("bhyt", bn.SoBHYT), ("sdt", bn.SoDienThoai),
                    ("ngheNghiep", bn.NgheNghiep), ("danToc", bn.DanToc),
                    ("nguoiThan", bn.NguoiThanLienHe), ("diaChi", bn.DiaChi));
            },
            NewDetail = () => ControllerHelpers.Values(("gioiTinh", "Nam")),
            Save = Save
        };

        ControllerHelpers.Open(owner, model);
    }

    private static void Save(GridEditorForm form, object? entity, IReadOnlyDictionary<string, object?> values)
    {
        var ten = Vals.Str(values, "ten");
        if (string.IsNullOrWhiteSpace(ten))
            throw new BusinessException("Họ tên bệnh nhân không được để trống.");

        var cccd = Vals.Str(values, "cccd");
        var existing = entity as BenhNhan;
        if (BenhNhanRepository.CccdExists(cccd, existing?.MaBenhNhan))
            throw new BusinessException("Số CCCD đã tồn tại ở bệnh nhân khác.");

        var bn = new BenhNhan
        {
            HoTen = ten,
            NgaySinh = Vals.Date(values, "ngaySinh"),
            GioiTinh = Vals.Str(values, "gioiTinh"),
            SoCCCD = cccd,
            SoBHYT = Vals.Str(values, "bhyt"),
            SoDienThoai = Vals.Str(values, "sdt"),
            NgheNghiep = Vals.Str(values, "ngheNghiep"),
            DanToc = Vals.Str(values, "danToc"),
            NguoiThanLienHe = Vals.Str(values, "nguoiThan"),
            DiaChi = Vals.Str(values, "diaChi")
        };

        if (existing is not null)
        {
            bn.MaBenhNhan = existing.MaBenhNhan;
            BenhNhanRepository.Update(bn);
            ControllerHelpers.Log("SuaBenhNhan", "BenhNhan: " + bn.MaBenhNhan, existing.HoTen, bn.HoTen);
        }
        else
        {
            BenhNhanRepository.Insert(bn);
            ControllerHelpers.Log("ThemBenhNhan", "BenhNhan: " + bn.MaBenhNhan, null, bn.HoTen);
        }

        form.LoadData();
        form.ShowInfo("Đã lưu bệnh nhân " + bn.MaBenhNhan + " - " + bn.HoTen + ".");
    }

    private static void Delete(GridEditorForm form, object? entity)
    {
        if (entity is not BenhNhan bn)
            return;
        if (!form.Confirm($"Xóa bệnh nhân {bn.HoTen} ({bn.MaBenhNhan})?"))
            return;
        BenhNhanRepository.Delete(bn.MaBenhNhan);
        ControllerHelpers.Log("XoaBenhNhan", "BenhNhan: " + bn.MaBenhNhan, bn.HoTen, null);
        form.LoadData();
    }
}
