using System;
using System.Collections.Generic;
using System.Text;

using Microsoft.Data.SqlClient;
using QuanLyMoocBaiKho.Data;
using QuanLyMoocBaiKho.Models;

namespace QuanLyMoocBaiKho.Repositories;

/// <summary>
/// Thực hiện các thao tác liên quan đến bảng dbo.LoaiMooc.
/// </summary>
public class LoaiMoocRepository
{
    /// <summary>
    /// Lấy toàn bộ danh sách loại moóc.
    /// </summary>
    public List<LoaiMooc> GetAll()
    {
        // Danh sách dùng để lưu kết quả lấy từ database
        List<LoaiMooc> danhSach = new();

        // Câu lệnh SQL lấy toàn bộ loại moóc
        string sql = @"
            SELECT
                LoaiMoocId,
                MaLoai,
                TenLoai,
                MoTa,
                TrangThai,
                NgayTao
            FROM dbo.LoaiMooc
            ORDER BY LoaiMoocId DESC;";

        // Tạo kết nối đến SQL Server
        using SqlConnection connection = Database.GetConnection();

        // Tạo câu lệnh SQL
        using SqlCommand command = new(sql, connection);

        // Mở kết nối
        connection.Open();

        // Thực thi câu lệnh và lấy dữ liệu
        using SqlDataReader reader = command.ExecuteReader();

        // Đọc từng dòng dữ liệu
        while (reader.Read())
        {
            danhSach.Add(new LoaiMooc
            {
                LoaiMoocId = reader.GetInt32(
                    reader.GetOrdinal("LoaiMoocId")),

                MaLoai = reader.GetString(
                    reader.GetOrdinal("MaLoai")),

                TenLoai = reader.GetString(
                    reader.GetOrdinal("TenLoai")),

                // MoTa có thể null nên cần kiểm tra DBNull
                MoTa = reader.IsDBNull(
                    reader.GetOrdinal("MoTa"))
                    ? null
                    : reader.GetString(
                        reader.GetOrdinal("MoTa")),

                TrangThai = reader.GetBoolean(
                    reader.GetOrdinal("TrangThai")),

                NgayTao = reader.GetDateTime(
                    reader.GetOrdinal("NgayTao"))
            });
        }

        return danhSach;
    }

    /// <summary>
    /// Lấy một loại moóc theo ID.
    /// </summary>
    public LoaiMooc? GetById(int loaiMoocId)
    {
        string sql = @"
            SELECT
                LoaiMoocId,
                MaLoai,
                TenLoai,
                MoTa,
                TrangThai,
                NgayTao
            FROM dbo.LoaiMooc
            WHERE LoaiMoocId = @LoaiMoocId;";

        using SqlConnection connection = Database.GetConnection();

        using SqlCommand command = new(sql, connection);

        // Truyền ID vào tham số SQL
        command.Parameters.AddWithValue(
            "@LoaiMoocId",
            loaiMoocId);

        connection.Open();

        using SqlDataReader reader = command.ExecuteReader();

        // Không tìm thấy dữ liệu
        if (!reader.Read())
        {
            return null;
        }

        return new LoaiMooc
        {
            LoaiMoocId = reader.GetInt32(
                reader.GetOrdinal("LoaiMoocId")),

            MaLoai = reader.GetString(
                reader.GetOrdinal("MaLoai")),

            TenLoai = reader.GetString(
                reader.GetOrdinal("TenLoai")),

            MoTa = reader.IsDBNull(
                reader.GetOrdinal("MoTa"))
                ? null
                : reader.GetString(
                    reader.GetOrdinal("MoTa")),

            TrangThai = reader.GetBoolean(
                reader.GetOrdinal("TrangThai")),

            NgayTao = reader.GetDateTime(
                reader.GetOrdinal("NgayTao"))
        };
    }

    /// <summary>
    /// Kiểm tra mã loại moóc có bị trùng hay không.
    /// </summary>
    public bool MaLoaiDaTonTai(
        string maLoai,
        int loaiMoocIdBoQua = 0)
    {
        string sql = @"
            SELECT COUNT(1)
            FROM dbo.LoaiMooc
            WHERE MaLoai = @MaLoai
              AND LoaiMoocId <> @LoaiMoocIdBoQua;";

        using SqlConnection connection = Database.GetConnection();

        using SqlCommand command = new(sql, connection);

        command.Parameters.AddWithValue(
            "@MaLoai",
            maLoai.Trim());

        command.Parameters.AddWithValue(
            "@LoaiMoocIdBoQua",
            loaiMoocIdBoQua);

        connection.Open();

        int soLuong = Convert.ToInt32(
            command.ExecuteScalar());

        return soLuong > 0;
    }

    /// <summary>
    /// Thêm một loại moóc mới.
    /// </summary>
    public int Add(LoaiMoocInput input)
    {
        string sql = @"
            INSERT INTO dbo.LoaiMooc
            (
                MaLoai,
                TenLoai,
                MoTa,
                TrangThai,
                NgayTao
            )
            VALUES
            (
                @MaLoai,
                @TenLoai,
                @MoTa,
                1,
                SYSDATETIME()
            );

            SELECT CAST(SCOPE_IDENTITY() AS INT);";

        using SqlConnection connection = Database.GetConnection();

        using SqlCommand command = new(sql, connection);

        command.Parameters.AddWithValue(
            "@MaLoai",
            input.MaLoai.Trim());

        command.Parameters.AddWithValue(
            "@TenLoai",
            input.TenLoai.Trim());

        // Nếu mô tả trống thì lưu NULL
        command.Parameters.AddWithValue(
            "@MoTa",
            string.IsNullOrWhiteSpace(input.MoTa)
                ? DBNull.Value
                : input.MoTa.Trim());

        connection.Open();

        // Trả về ID vừa được tạo
        return Convert.ToInt32(
            command.ExecuteScalar());
    }

    /// <summary>
    /// Cập nhật loại moóc.
    /// </summary>
    public void Update(
        int loaiMoocId,
        LoaiMoocInput input)
    {
        string sql = @"
            UPDATE dbo.LoaiMooc
            SET
                MaLoai = @MaLoai,
                TenLoai = @TenLoai,
                MoTa = @MoTa
            WHERE LoaiMoocId = @LoaiMoocId;";

        using SqlConnection connection = Database.GetConnection();

        using SqlCommand command = new(sql, connection);

        command.Parameters.AddWithValue(
            "@LoaiMoocId",
            loaiMoocId);

        command.Parameters.AddWithValue(
            "@MaLoai",
            input.MaLoai.Trim());

        command.Parameters.AddWithValue(
            "@TenLoai",
            input.TenLoai.Trim());

        command.Parameters.AddWithValue(
            "@MoTa",
            string.IsNullOrWhiteSpace(input.MoTa)
                ? DBNull.Value
                : input.MoTa.Trim());

        connection.Open();

        int soDongAnhHuong =
            command.ExecuteNonQuery();

        if (soDongAnhHuong == 0)
        {
            throw new InvalidOperationException(
                "Không tìm thấy loại moóc cần cập nhật.");
        }
    }

    /// <summary>
    /// Ngừng sử dụng loại moóc.
    /// Không xóa dữ liệu khỏi database.
    /// </summary>
    public void NgungSuDung(int loaiMoocId)
    {
        string sql = @"
            UPDATE dbo.LoaiMooc
            SET TrangThai = 0
            WHERE LoaiMoocId = @LoaiMoocId;";

        using SqlConnection connection = Database.GetConnection();

        using SqlCommand command = new(sql, connection);

        command.Parameters.AddWithValue(
            "@LoaiMoocId",
            loaiMoocId);

        connection.Open();

        int soDongAnhHuong =
            command.ExecuteNonQuery();

        if (soDongAnhHuong == 0)
        {
            throw new InvalidOperationException(
                "Không tìm thấy loại moóc cần ngừng sử dụng.");
        }
    }

    /// <summary>
    /// Cho phép sử dụng lại một loại moóc.
    /// </summary>
    public void KichHoatLai(int loaiMoocId)
    {
        string sql = @"
            UPDATE dbo.LoaiMooc
            SET TrangThai = 1
            WHERE LoaiMoocId = @LoaiMoocId;";

        using SqlConnection connection = Database.GetConnection();

        using SqlCommand command = new(sql, connection);

        command.Parameters.AddWithValue(
            "@LoaiMoocId",
            loaiMoocId);

        connection.Open();

        int soDongAnhHuong =
            command.ExecuteNonQuery();

        if (soDongAnhHuong == 0)
        {
            throw new InvalidOperationException(
                "Không tìm thấy loại moóc cần kích hoạt.");
        }
    }
    public List<LoaiMooc> Search(string? tuKhoa)
    {
        List<LoaiMooc> danhSach = new();

        string sql = @"
        SELECT
            LoaiMoocId,
            MaLoai,
            TenLoai,
            MoTa,
            TrangThai,
            NgayTao
        FROM dbo.LoaiMooc
        WHERE
            @TuKhoa = ''
            OR MaLoai LIKE '%' + @TuKhoa + '%'
            OR TenLoai LIKE N'%' + @TuKhoa + N'%'
        ORDER BY LoaiMoocId DESC;";

        using SqlConnection connection = Database.GetConnection();
        using SqlCommand command = new(sql, connection);

        command.Parameters.AddWithValue(
            "@TuKhoa",
            tuKhoa?.Trim() ?? string.Empty);

        connection.Open();

        using SqlDataReader reader = command.ExecuteReader();

        while (reader.Read())
        {
            danhSach.Add(new LoaiMooc
            {
                LoaiMoocId = reader.GetInt32(reader.GetOrdinal("LoaiMoocId")),
                MaLoai = reader.GetString(reader.GetOrdinal("MaLoai")),
                TenLoai = reader.GetString(reader.GetOrdinal("TenLoai")),
                MoTa = reader.IsDBNull(reader.GetOrdinal("MoTa"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("MoTa")),
                TrangThai = reader.GetBoolean(reader.GetOrdinal("TrangThai")),
                NgayTao = reader.GetDateTime(reader.GetOrdinal("NgayTao"))
            });
        }

        return danhSach;
    }
}
