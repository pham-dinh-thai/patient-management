using Microsoft.Data.SqlClient;

namespace QuanLyBenhNhan.Data;

/// <summary>Lớp truy cập ADO.NET dùng chung (Microsoft.Data.SqlClient).</summary>
public static class Db
{
    public static string ConnectionString { get; set; } = ConnectionSettings.DefaultConnection;

    public static SqlConnection Open()
    {
        var conn = new SqlConnection(ConnectionString);
        conn.Open();
        return conn;
    }

    public static SqlParameter P(string name, object? value) =>
        new(name.StartsWith('@') ? name : "@" + name, value ?? DBNull.Value);

    public static int Execute(string sql, params SqlParameter[] parameters)
    {
        using var conn = Open();
        using var cmd = new SqlCommand(sql, conn);
        if (parameters.Length > 0) cmd.Parameters.AddRange(parameters);
        return cmd.ExecuteNonQuery();
    }

    public static object? ExecuteScalar(string sql, params SqlParameter[] parameters)
    {
        using var conn = Open();
        using var cmd = new SqlCommand(sql, conn);
        if (parameters.Length > 0) cmd.Parameters.AddRange(parameters);
        var value = cmd.ExecuteScalar();
        return value == DBNull.Value ? null : value;
    }

    public static T? Scalar<T>(string sql, params SqlParameter[] parameters)
    {
        var value = ExecuteScalar(sql, parameters);
        if (value is null)
            return default;
        if (value is T typed)
            return typed;
        return (T)Convert.ChangeType(value, Nullable.GetUnderlyingType(typeof(T)) ?? typeof(T));
    }

    public static List<T> Query<T>(string sql, Func<SqlDataReader, T> map, params SqlParameter[] parameters)
    {
        using var conn = Open();
        using var cmd = new SqlCommand(sql, conn);
        if (parameters.Length > 0) cmd.Parameters.AddRange(parameters);
        using var reader = cmd.ExecuteReader();
        var list = new List<T>();
        while (reader.Read())
            list.Add(map(reader));
        return list;
    }

    public static string? GetString(this SqlDataReader r, string name)
    {
        var i = r.GetOrdinal(name);
        return r.IsDBNull(i) ? null : r.GetString(i);
    }

    public static int GetInt(this SqlDataReader r, string name) => r.GetInt32(r.GetOrdinal(name));

    public static long GetLong(this SqlDataReader r, string name) => r.GetInt64(r.GetOrdinal(name));

    public static decimal GetDecimal(this SqlDataReader r, string name) => r.GetDecimal(r.GetOrdinal(name));

    public static bool GetBool(this SqlDataReader r, string name) => r.GetBoolean(r.GetOrdinal(name));

    public static DateTime GetDate(this SqlDataReader r, string name) => r.GetDateTime(r.GetOrdinal(name));

    public static DateTime? GetNullableDate(this SqlDataReader r, string name)
    {
        var i = r.GetOrdinal(name);
        return r.IsDBNull(i) ? null : r.GetDateTime(i);
    }

    public static int? GetNullableInt(this SqlDataReader r, string name)
    {
        var i = r.GetOrdinal(name);
        return r.IsDBNull(i) ? null : r.GetInt32(i);
    }

    public static decimal? GetNullableDecimal(this SqlDataReader r, string name)
    {
        var i = r.GetOrdinal(name);
        return r.IsDBNull(i) ? null : r.GetDecimal(i);
    }

    public static bool? GetNullableBool(this SqlDataReader r, string name)
    {
        var i = r.GetOrdinal(name);
        return r.IsDBNull(i) ? null : r.GetBoolean(i);
    }
}
