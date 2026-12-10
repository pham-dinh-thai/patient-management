using QuanLyBenhNhan.Common;
using QuanLyBenhNhan.Data;
using QuanLyBenhNhan.Models;
using QuanLyBenhNhan.Views.Base;

namespace QuanLyBenhNhan.Controllers;

internal static class ControllerHelpers
{
    public static void Log(string action, string target, string? before = null, string? after = null) =>
        AuditRepository.Write(Session.UserId, action, target, before, after);

    public static Dictionary<string, object?> Values(params (string Key, object? Value)[] pairs)
    {
        var values = new Dictionary<string, object?>();
        foreach (var (key, value) in pairs)
            values[key] = value;
        return values;
    }

    public static List<LookupItem> DotItems(IEnumerable<DotLookup> dots) =>
        dots.Select(d => new LookupItem { Id = d.MaDotDieuTri, Name = d.Display, Tag = d }).ToList();

    public static void Open(IWin32Window owner, GridEditorModel model)
    {
        using var form = new GridEditorForm(model);
        form.ShowDialog(owner);
    }

    public static string? Require(IReadOnlyDictionary<string, object?> values, string key, string label) =>
        string.IsNullOrWhiteSpace(Vals.Str(values, key)) ? $"Vui lòng nhập/chọn {label}." : null;
}
