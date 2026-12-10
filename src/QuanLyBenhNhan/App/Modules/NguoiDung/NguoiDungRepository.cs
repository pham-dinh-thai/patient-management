using Microsoft.Data.SqlClient;
using QuanLyBenhNhan.App.Database;
using QuanLyBenhNhan.App.Modules.NguoiDung.Dtos;

namespace QuanLyBenhNhan.App.Modules.NguoiDung;

public class NguoiDungRepository
{
    readonly DatabaseConnection _databaseConnection; 

    public NguoiDungRepository(DatabaseConnection databaseConnection)
    {
        _databaseConnection = databaseConnection;
    }

    public List<NguoiDungModel> GetAll()
    {
        using var conn = _databaseConnection.GetConnection();

        conn.Open();

        using var query = new SqlCommand("SELECT * FROM NguoiDung", conn);

        using var reader = query.ExecuteReader();

        List<NguoiDungModel> list = new List<NguoiDungModel>();

        while (reader.Read())
        {
            list.Add(Map(reader));
        }

        return list;
    }

    public void Create(CreateNguoiDungDto dto)
    {
        using var conn = _databaseConnection.GetConnection();

        conn.Open();

        using var query = new SqlCommand(
            """
            INSERT INTO NguoiDung (TenDangNhap, MatKhau, HoTen, MaVaiTro, TrangThai)
            VALUES (@TenDangNhap, @MatKhau, @HoTen, @MaVaiTro, 1)
            """,
            conn
        );

        query.Parameters.Add("@TenDangNhap", System.Data.SqlDbType.NVarChar).Value = dto.TenDangNhap;
        query.Parameters.Add("@MatKhau", System.Data.SqlDbType.NVarChar).Value = dto.MatKhau;
        query.Parameters.Add("@HoTen", System.Data.SqlDbType.NVarChar).Value = dto.HoTen;
        query.Parameters.Add("@MaVaiTro", System.Data.SqlDbType.Int).Value = int.TryParse(dto.MaVaiTro, out var id) ? id : 0;

        query.ExecuteNonQuery();
    }

    public NguoiDungModel? getNguoiDung(int maNguoiDung)
    {
        using var conn = _databaseConnection.GetConnection();

        conn.Open();

        using var query = new SqlCommand(
            """
            SELECT MaNguoiDung, TenDangNhap, MatKhau, HoTen, MaVaiTro, TrangThai, NgayTao
            FROM NguoiDung
            WHERE MaNguoiDung = @maNguoiDung
            """,
            conn
        );


        query.Parameters.Add("@maNguoiDung", System.Data.SqlDbType.Int).Value = maNguoiDung;

        using var reader = query.ExecuteReader();

        if (!reader.Read())
        {
            return null;
        }

        NguoiDungModel nguoiDung = Map(reader);

        return nguoiDung;
    }

    public NguoiDungModel? GetByTenDangNhap(string tenDangNhap)
    {
        using var conn = _databaseConnection.GetConnection();
        conn.Open();

        using var query = new SqlCommand(
            """
            SELECT MaNguoiDung, TenDangNhap, MatKhau, HoTen, MaVaiTro, TrangThai, NgayTao
            FROM NguoiDung
            WHERE TenDangNhap = @TenDangNhap
            """,
            conn
        );

        query.Parameters.Add("@TenDangNhap", System.Data.SqlDbType.NVarChar).Value = tenDangNhap;

        using var reader = query.ExecuteReader();
        if (!reader.Read())
        {
            return null;
        }

        return Map(reader);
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