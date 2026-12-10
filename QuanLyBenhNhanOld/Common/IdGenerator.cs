using System.Text.RegularExpressions;
using QuanLyBenhNhan.Data;

namespace QuanLyBenhNhan.Common;

/// <summary>Sinh mã nghiệp vụ dạng TIỀN TỐ + số thứ tự (có thể kèm ngày).</summary>
public static class IdGenerator
{
    private static readonly Regex Identifier = new("^[A-Za-z0-9_]+$", RegexOptions.Compiled);

    /// <summary>Mã chứng từ: TIỀN TỐ + yyMMdd + 4 số (ví dụ PN2512080001).</summary>
    public static string NextTransaction(string prefix, string table, string column, int width = 4)
        => NextCore(prefix + DateTime.Now.ToString("yyMMdd"), table, column, width);

    /// <summary>Mã danh mục: TIỀN TỐ + số thứ tự (ví dụ K06).</summary>
    public static string NextSimple(string prefix, string table, string column, int width = 2)
        => NextCore(prefix, table, column, width);

    private static string NextCore(string prefix, string table, string column, int width)
    {
        if (!Identifier.IsMatch(table) || !Identifier.IsMatch(column))
            throw new ArgumentException("Tên bảng/cột không hợp lệ.");

        var sql = $"SELECT MAX(TRY_CAST(SUBSTRING([{column}], LEN(@p) + 1, 20) AS INT)) " +
                  $"FROM [{table}] WHERE [{column}] LIKE @p + '%'";
        var max = Db.Scalar<int?>(sql, Db.P("p", prefix)) ?? 0;
        return prefix + (max + 1).ToString("D" + width);
    }
}
