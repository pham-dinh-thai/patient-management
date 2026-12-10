using System.Globalization;

namespace QuanLyBenhNhan.Common;

public static class Ui
{
    public static string Money(decimal value) => value.ToString("N0", CultureInfo.GetCultureInfo("vi-VN")) + " đ";

    public static string Number(decimal value) => value.ToString("N0", CultureInfo.GetCultureInfo("vi-VN"));

    public static string Date(DateTime? value) => value?.ToString("dd/MM/yyyy") ?? "";

    public static string DateTimeText(DateTime? value) => value?.ToString("dd/MM/yyyy HH:mm") ?? "";

    public static decimal? ParseDecimal(string? text)
    {
        if (string.IsNullOrWhiteSpace(text)) return null;
        text = text.Trim();
        if (decimal.TryParse(text, NumberStyles.Number, CultureInfo.GetCultureInfo("vi-VN"), out var vi))
            return vi;
        if (decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out var inv))
            return inv;
        return null;
    }

    public static int? ParseInt(string? text)
    {
        var d = ParseDecimal(text);
        return d is null ? null : (int)d.Value;
    }

    public static string NewLine(params string?[] parts) =>
        string.Join(Environment.NewLine, parts.Where(p => !string.IsNullOrWhiteSpace(p)));
}
