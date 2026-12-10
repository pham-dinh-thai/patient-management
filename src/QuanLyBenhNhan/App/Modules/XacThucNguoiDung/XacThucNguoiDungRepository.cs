using Microsoft.Data.SqlClient;
using QuanLyBenhNhan.App.Database;
using QuanLyBenhNhan.App.Modules.NguoiDung;

namespace QuanLyBenhNhan.App.Modules.XacThucNguoiDung;

public class XacThucNguoiDungRepository
{
    readonly DatabaseConnection _databaseConnection; 

    public XacThucNguoiDungRepository(DatabaseConnection databaseConnection)
    {
        _databaseConnection = databaseConnection;
    }

    public NguoiDungModel? FindByTenDangNhap(string tenDangNhap)
    {
        using var conn = _databaseConnection.GetConnection();

        conn.Open();

        var query = new SqlCommand("SELECT * FROM NguoiDung WHERE TenDangNhap = @tenDangNhap", conn);

        query.Parameters.Add("@TenDangNhap", System.Data.SqlDbType.NVarChar).Value = tenDangNhap;

        using var reader = query.ExecuteReader();

        if (!reader.Read())
        {
            return null;
        }

        NguoiDungModel nguoiDung = Map(reader);

        return nguoiDung;
    }

    private NguoiDungModel Map(SqlDataReader reader)
    {
        var maVaiTroOrdinal = reader.GetOrdinal("MaVaiTro");

        NguoiDungModel nguoiDung = NguoiDungModel.Create(
            new CreateNguoiDungFields(
                reader.GetInt32(reader.GetOrdinal("MaNguoiDung")), 
                reader.GetString(reader.GetOrdinal("TenDangNhap")), 
                reader.GetString(reader.GetOrdinal("MatKhau")), 
                reader.GetString(reader.GetOrdinal("HoTen")), 
                reader.IsDBNull(maVaiTroOrdinal)
                    ? null
                    : reader.GetInt32(maVaiTroOrdinal).ToString(), 
                reader.GetBoolean(reader.GetOrdinal("TrangThai")) ? "1" : "0",
                reader.GetDateTime(reader.GetOrdinal("NgayTao"))
            )
        );

        return nguoiDung;
    }
}