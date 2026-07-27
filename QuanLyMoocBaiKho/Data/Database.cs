using Microsoft.Data.SqlClient; // Thư viện dùng để kết nối SQL Server

namespace QuanLyMoocBaiKho.Data;

// Lớp dùng chung để tạo kết nối tới database
public static class Database
{
    /*
     * Server: tên SQL Server của bạn
     * Database: tên database quản lý moóc
     * User Id: tài khoản đăng nhập SQL Server
     * Password: mật khẩu mới của tài khoản sa
     * TrustServerCertificate: cho phép chứng chỉ SQL Server cục bộ
     */
    private const string ConnectionString =
        @"Server=DESKTOP-9J3V0KD;
          Database=QuanLyMoocBaiKho;
          User Id=sa;
          Password=123456;
          TrustServerCertificate=True;";

    // Tạo một kết nối mới tới SQL Server
    public static SqlConnection GetConnection()
    {
        return new SqlConnection(ConnectionString);
    }

    // Kiểm tra phần mềm có kết nối được SQL Server hay không
    public static bool TestConnection(out string message)
    {
        try
        {
            // using giúp tự động đóng kết nối sau khi sử dụng
            using SqlConnection connection = GetConnection();

            // Mở kết nối tới SQL Server
            connection.Open();

            // Gán thông báo thành công
            message = "Kết nối SQL Server thành công.";

            // Trả về true nghĩa là kết nối thành công
            return true;
        }
        catch (Exception ex)
        {
            // Hiển thị nguyên nhân lỗi thực tế
            message =
                $"Không thể kết nối SQL Server.\n\n{ex.Message}";

            // Trả về false nghĩa là kết nối thất bại
            return false;
        }
    }


}