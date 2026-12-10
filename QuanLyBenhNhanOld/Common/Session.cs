using QuanLyBenhNhan.Models;

namespace QuanLyBenhNhan.Common;

/// <summary>Phiên đăng nhập hiện tại: người dùng, vai trò và tập quyền.</summary>
public static class Session
{
    public static NguoiDung? User { get; set; }
    public static TaiKhoan? Account { get; set; }
    public static List<string> RoleNames { get; } = new();
    public static HashSet<string> Permissions { get; } = new(StringComparer.OrdinalIgnoreCase);

    public static string UserId => User?.MaNguoiDung ?? "";
    public static string UserName => User?.HoTen ?? "";
    public static string RoleText => string.Join(", ", RoleNames);

    public static bool Has(string module, string action) =>
        Permissions.Contains(module + "|" + action);

    public static bool HasAny(string module) =>
        Permissions.Any(p => p.StartsWith(module + "|", StringComparison.OrdinalIgnoreCase));

    public static void Clear()
    {
        User = null;
        Account = null;
        RoleNames.Clear();
        Permissions.Clear();
    }
}
