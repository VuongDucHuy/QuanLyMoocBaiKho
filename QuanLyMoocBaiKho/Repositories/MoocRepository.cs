using Microsoft.Data.SqlClient;              // Thư viện kết nối SQL Server
using QuanLyMoocBaiKho.Data;                 // Lớp Database
using QuanLyMoocBaiKho.Models;               // Model Mooc
using System.Data; // Chứa SqlDbType
namespace QuanLyMoocBaiKho.Repositories;

// Repository chuyên làm việc với bảng Mooc
public class MoocRepository
{
    // ============================================
    // Lấy toàn bộ danh sách moóc
    // ============================================
    public List<Mooc> GetAll()
    {
        const string sql = """
            SELECT
                m.MoocId,
                m.MaMooc,
                m.SoKhung,
                m.BienSo,
                lm.TenLoai,
                m.NhanHieu,
                m.Model,
                m.NamSanXuat,
                m.TaiTrong,
                vt.MaViTri,
                vt.TenViTri,
                vt.KhuVuc,
                m.GiaNhap,
                m.GiaBanDuKien,
                m.TrangThai,
                m.NgayNhapBai
            FROM Mooc AS m

            INNER JOIN LoaiMooc AS lm
                ON m.LoaiMoocId = lm.LoaiMoocId

            LEFT JOIN ViTriBai AS vt
                ON m.ViTriId = vt.ViTriId

            ORDER BY m.MoocId DESC;
            """;

        List<Mooc> danhSach = [];

        using SqlConnection connection = Database.GetConnection();

        using SqlCommand command = new(sql, connection);

        connection.Open();

        using SqlDataReader reader = command.ExecuteReader();

        while (reader.Read())
        {
            danhSach.Add(DocMoocTuReader(reader));
        }

        return danhSach;
    }

    // Lấy danh sách loại moóc đang hoạt động
    public List<DanhMucItem> GetLoaiMooc()
    {
        // Câu SQL lấy ID và tên loại moóc
        const string sql = """
        SELECT
            LoaiMoocId,
            TenLoai
        FROM LoaiMooc
        WHERE TrangThai = 1
        ORDER BY TenLoai;
        """;

        // Danh sách dùng để chứa kết quả
        List<DanhMucItem> danhSach = new();

        // Tạo kết nối SQL Server
        using SqlConnection connection = Database.GetConnection();

        // Tạo câu lệnh SQL
        using SqlCommand command = new(sql, connection);

        // Mở kết nối
        connection.Open();

        // Chạy câu SELECT
        using SqlDataReader reader = command.ExecuteReader();

        // Đọc từng dòng dữ liệu
        while (reader.Read())
        {
            DanhMucItem item = new()
            {
                // Lấy ID loại moóc
                Id = reader.GetInt32(
                    reader.GetOrdinal("LoaiMoocId")
                ),

                // Lấy tên loại moóc
                Ten = reader.GetString(
                    reader.GetOrdinal("TenLoai")
                )
            };

            // Thêm vào danh sách
            danhSach.Add(item);
        }

        // Trả danh sách về Form
        return danhSach;
    }
    // Lấy danh sách vị trí bãi để hiển thị lên ComboBox
    public List<DanhMucItem> GetViTriBai()
    {
        // Câu SQL lấy ID, mã vị trí, khu vực và tên vị trí
        const string sql = """
        SELECT
            ViTriId,
            MaViTri,
            KhuVuc,
            TenViTri
        FROM ViTriBai
        WHERE TrangThai = 1
        ORDER BY MaViTri;
        """;

        // Danh sách dùng để chứa kết quả
        List<DanhMucItem> danhSach = new();

        // Tạo kết nối tới SQL Server
        using SqlConnection connection = Database.GetConnection();

        // Tạo câu lệnh SQL
        using SqlCommand command = new(sql, connection);

        // Mở kết nối
        connection.Open();

        // Chạy câu SELECT
        using SqlDataReader reader = command.ExecuteReader();

        // Đọc từng dòng dữ liệu
        while (reader.Read())
        {
            // Lấy mã vị trí
            string maViTri = reader.GetString(
                reader.GetOrdinal("MaViTri")
            );

            // Lấy tên khu vực
            string khuVuc = reader.GetString(
                reader.GetOrdinal("KhuVuc")
            );

            // Lấy tên vị trí
            string tenViTri = reader.GetString(
                reader.GetOrdinal("TenViTri")
            );

            // Tạo đối tượng hiển thị trong ComboBox
            DanhMucItem item = new()
            {
                // ID thật trong database
                Id = reader.GetInt32(
                    reader.GetOrdinal("ViTriId")
                ),

                // Nội dung hiển thị trên ComboBox
                Ten = $"{maViTri} - {khuVuc} - {tenViTri}"
            };

            // Thêm vị trí vào danh sách
            danhSach.Add(item);
        }

        // Trả danh sách về Form
        return danhSach;
    }
    // Thêm một moóc mới vào database
    public int Add(MoocInput input)
    {
        const string sql = """
        INSERT INTO Mooc
        (
            MaMooc,
            SoKhung,
            BienSo,
            LoaiMoocId,
            ViTriId,
            NhanHieu,
            Model,
            NamSanXuat,
            TaiTrong,
            TuTrong,
            TongTaiTrong,
            GiaNhap,
            GiaBanDuKien,
            MauSac,
            TrangThai,
            NgayNhapBai,
            GhiChu
        )
        VALUES
        (
            @MaMooc,
            @SoKhung,
            @BienSo,
            @LoaiMoocId,
            @ViTriId,
            @NhanHieu,
            @Model,
            @NamSanXuat,
            @TaiTrong,
            @TuTrong,
            @TongTaiTrong,
            @GiaNhap,
            @GiaBanDuKien,
            @MauSac,
            'TRONG_KHO',
            @NgayNhapBai,
            @GhiChu
        );

        SELECT CAST(SCOPE_IDENTITY() AS INT);
        """;

        using SqlConnection connection = Database.GetConnection();

        using SqlCommand command = new(sql, connection);

        command.Parameters.AddWithValue("@MaMooc", input.MaMooc);
        command.Parameters.AddWithValue("@SoKhung", input.SoKhung);
        command.Parameters.AddWithValue("@BienSo",
            string.IsNullOrWhiteSpace(input.BienSo)
                ? DBNull.Value
                : input.BienSo);

        command.Parameters.AddWithValue("@LoaiMoocId", input.LoaiMoocId);

        command.Parameters.AddWithValue("@ViTriId",
            input.ViTriId.HasValue
                ? input.ViTriId.Value
                : DBNull.Value);

        command.Parameters.AddWithValue("@NhanHieu", input.NhanHieu);

        command.Parameters.AddWithValue("@Model",
            string.IsNullOrWhiteSpace(input.Model)
                ? DBNull.Value
                : input.Model);

        command.Parameters.AddWithValue("@NamSanXuat",
            input.NamSanXuat.HasValue
                ? input.NamSanXuat.Value
                : DBNull.Value);

        command.Parameters.AddWithValue("@TaiTrong",
            input.TaiTrong.HasValue
                ? input.TaiTrong.Value
                : DBNull.Value);

        command.Parameters.AddWithValue("@TuTrong",
            input.TuTrong.HasValue
                ? input.TuTrong.Value
                : DBNull.Value);

        command.Parameters.AddWithValue("@TongTaiTrong",
            input.TongTaiTrong.HasValue
                ? input.TongTaiTrong.Value
                : DBNull.Value);

        command.Parameters.AddWithValue("@GiaNhap", input.GiaNhap);

        command.Parameters.AddWithValue("@GiaBanDuKien", input.GiaBanDuKien);

        command.Parameters.AddWithValue("@MauSac",
            string.IsNullOrWhiteSpace(input.MauSac)
                ? DBNull.Value
                : input.MauSac);

        command.Parameters.AddWithValue("@NgayNhapBai", input.NgayNhapBai);

        command.Parameters.AddWithValue("@GhiChu",
            string.IsNullOrWhiteSpace(input.GhiChu)
                ? DBNull.Value
                : input.GhiChu);

        connection.Open();

        object? result = command.ExecuteScalar();

        return Convert.ToInt32(result);
    }
    // ============================================
    // Tìm kiếm moóc
    // ============================================
    public List<Mooc> Search(string tuKhoa)
    {
        const string sql = """
            SELECT
                m.MoocId,
                m.MaMooc,
                m.SoKhung,
                m.BienSo,
                lm.TenLoai,
                m.NhanHieu,
                m.Model,
                m.NamSanXuat,
                m.TaiTrong,
                vt.MaViTri,
                vt.TenViTri,
                vt.KhuVuc,
                m.GiaNhap,
                m.GiaBanDuKien,
                m.TrangThai,
                m.NgayNhapBai
            FROM Mooc AS m

            INNER JOIN LoaiMooc AS lm
                ON m.LoaiMoocId = lm.LoaiMoocId

            LEFT JOIN ViTriBai AS vt
                ON m.ViTriId = vt.ViTriId

            WHERE
                m.MaMooc LIKE @TuKhoa
                OR m.SoKhung LIKE @TuKhoa
                OR ISNULL(m.BienSo,'') LIKE @TuKhoa
                OR lm.TenLoai LIKE @TuKhoa
                OR ISNULL(m.Model,'') LIKE @TuKhoa

            ORDER BY m.MoocId DESC;
            """;

        List<Mooc> danhSach = [];

        using SqlConnection connection = Database.GetConnection();

        using SqlCommand command = new(sql, connection);

        command.Parameters.AddWithValue(
            "@TuKhoa",
            $"%{tuKhoa.Trim()}%"
        );

        connection.Open();

        using SqlDataReader reader = command.ExecuteReader();

        while (reader.Read())
        {
            danhSach.Add(DocMoocTuReader(reader));
        }

        return danhSach;
    }

    // ============================================
    // Đọc dữ liệu từ SqlDataReader
    // ============================================
    private static Mooc DocMoocTuReader(SqlDataReader reader)
    {
        return new Mooc
        {
            // ID
            MoocId = reader.GetInt32(
                reader.GetOrdinal("MoocId")
            ),

            // Mã moóc
            MaMooc = reader.GetString(
                reader.GetOrdinal("MaMooc")
            ),

            // Số khung
            SoKhung = reader.GetString(
                reader.GetOrdinal("SoKhung")
            ),

            // Biển số
            BienSo =
                reader.IsDBNull(reader.GetOrdinal("BienSo"))
                ? null
                : reader.GetString(reader.GetOrdinal("BienSo")),

            // Tên loại
            TenLoai = reader.GetString(
                reader.GetOrdinal("TenLoai")
            ),

            // Nhãn hiệu
            NhanHieu = reader.GetString(
                reader.GetOrdinal("NhanHieu")
            ),

            // Model
            Model =
                reader.IsDBNull(reader.GetOrdinal("Model"))
                ? null
                : reader.GetString(reader.GetOrdinal("Model")),

            // Năm sản xuất
            NamSanXuat =
                reader.IsDBNull(reader.GetOrdinal("NamSanXuat"))
                ? null
                : reader.GetInt32(reader.GetOrdinal("NamSanXuat")),

            // Tải trọng
            TaiTrong =
                reader.IsDBNull(reader.GetOrdinal("TaiTrong"))
                ? null
                : reader.GetDecimal(reader.GetOrdinal("TaiTrong")),

            // Mã vị trí
            MaViTri =
                reader.IsDBNull(reader.GetOrdinal("MaViTri"))
                ? null
                : reader.GetString(reader.GetOrdinal("MaViTri")),

            // Tên vị trí
            TenViTri =
                reader.IsDBNull(reader.GetOrdinal("TenViTri"))
                ? null
                : reader.GetString(reader.GetOrdinal("TenViTri")),

            // Khu vực
            KhuVuc =
                reader.IsDBNull(reader.GetOrdinal("KhuVuc"))
                ? null
                : reader.GetString(reader.GetOrdinal("KhuVuc")),

            // Giá nhập
            GiaNhap = reader.GetDecimal(
                reader.GetOrdinal("GiaNhap")
            ),

            // Giá bán dự kiến
            GiaBanDuKien = reader.GetDecimal(
                reader.GetOrdinal("GiaBanDuKien")
            ),

            // Trạng thái
            TrangThai = reader.GetString(
                reader.GetOrdinal("TrangThai")
            ),

            // Ngày nhập bãi
            NgayNhapBai = reader.GetDateTime(
                reader.GetOrdinal("NgayNhapBai")
            )
        };
    }
    // Lấy thông tin một moóc theo ID để đưa lên Form sửa
    public MoocInput? GetById(int moocId)
    {
        const string sql = """
        SELECT
            MaMooc,
            SoKhung,
            BienSo,
            LoaiMoocId,
            ViTriId,
            NhanHieu,
            Model,
            NamSanXuat,
            TaiTrong,
            TuTrong,
            TongTaiTrong,
            GiaNhap,
            GiaBanDuKien,
            MauSac,
            NgayNhapBai,
            GhiChu
        FROM Mooc
        WHERE MoocId = @MoocId;
        """;

        // Tạo kết nối tới SQL Server
        using SqlConnection connection = Database.GetConnection();

        // Tạo câu lệnh SQL
        using SqlCommand command = new(sql, connection);

        // Truyền ID moóc vào câu SQL
        command.Parameters
            .Add("@MoocId", SqlDbType.Int)
            .Value = moocId;

        // Mở kết nối
        connection.Open();

        // Thực hiện truy vấn
        using SqlDataReader reader = command.ExecuteReader();

        // Không tìm thấy moóc thì trả về null
        if (!reader.Read())
        {
            return null;
        }

        // Chuyển dữ liệu SQL thành MoocInput
        return new MoocInput
        {
            MaMooc = reader.GetString(
                reader.GetOrdinal("MaMooc")
            ),

            SoKhung = reader.GetString(
                reader.GetOrdinal("SoKhung")
            ),

            BienSo = reader.IsDBNull(
                reader.GetOrdinal("BienSo")
            )
                ? null
                : reader.GetString(
                    reader.GetOrdinal("BienSo")
                ),

            LoaiMoocId = reader.GetInt32(
                reader.GetOrdinal("LoaiMoocId")
            ),

            ViTriId = reader.IsDBNull(
                reader.GetOrdinal("ViTriId")
            )
                ? null
                : reader.GetInt32(
                    reader.GetOrdinal("ViTriId")
                ),

            NhanHieu = reader.GetString(
                reader.GetOrdinal("NhanHieu")
            ),

            Model = reader.IsDBNull(
                reader.GetOrdinal("Model")
            )
                ? null
                : reader.GetString(
                    reader.GetOrdinal("Model")
                ),

            NamSanXuat = reader.IsDBNull(
                reader.GetOrdinal("NamSanXuat")
            )
                ? null
                : reader.GetInt32(
                    reader.GetOrdinal("NamSanXuat")
                ),

            TaiTrong = reader.IsDBNull(
                reader.GetOrdinal("TaiTrong")
            )
                ? null
                : reader.GetDecimal(
                    reader.GetOrdinal("TaiTrong")
                ),

            TuTrong = reader.IsDBNull(
                reader.GetOrdinal("TuTrong")
            )
                ? null
                : reader.GetDecimal(
                    reader.GetOrdinal("TuTrong")
                ),

            TongTaiTrong = reader.IsDBNull(
                reader.GetOrdinal("TongTaiTrong")
            )
                ? null
                : reader.GetDecimal(
                    reader.GetOrdinal("TongTaiTrong")
                ),

            GiaNhap = reader.GetDecimal(
                reader.GetOrdinal("GiaNhap")
            ),

            GiaBanDuKien = reader.GetDecimal(
                reader.GetOrdinal("GiaBanDuKien")
            ),

            MauSac = reader.IsDBNull(
                reader.GetOrdinal("MauSac")
            )
                ? null
                : reader.GetString(
                    reader.GetOrdinal("MauSac")
                ),

            NgayNhapBai = reader.GetDateTime(
                reader.GetOrdinal("NgayNhapBai")
            ),

            GhiChu = reader.IsDBNull(
                reader.GetOrdinal("GhiChu")
            )
                ? null
                : reader.GetString(
                    reader.GetOrdinal("GhiChu")
                )
        };
    }

    // Tạo tham số SQL kiểu decimal, có thể nhận NULL
    private static void AddDecimalParameter(
        SqlCommand command,
        string tenThamSo,
        decimal? giaTri,
        byte precision = 10,
        byte scale = 2)
    {
        // Tạo tham số decimal
        SqlParameter parameter =
            command.Parameters.Add(
                tenThamSo,
                SqlDbType.Decimal
            );

        // Tổng số chữ số
        parameter.Precision = precision;

        // Số chữ số sau dấu phẩy
        parameter.Scale = scale;

        // Nếu không có giá trị thì lưu NULL
        parameter.Value = giaTri.HasValue
            ? giaTri.Value
            : DBNull.Value;
    }

    // Cập nhật thông tin một moóc theo ID
    public bool Update(
        int moocId,
        MoocInput input)
    {
        /*
         * Câu SQL cập nhật thông tin moóc.
         * WHERE MoocId = @MoocId giúp chỉ sửa đúng một moóc.
         */
        const string sql = """
        UPDATE Mooc
        SET
            MaMooc = @MaMooc,
            SoKhung = @SoKhung,
            BienSo = @BienSo,
            LoaiMoocId = @LoaiMoocId,
            ViTriId = @ViTriId,
            NhanHieu = @NhanHieu,
            Model = @Model,
            NamSanXuat = @NamSanXuat,
            TaiTrong = @TaiTrong,
            TuTrong = @TuTrong,
            TongTaiTrong = @TongTaiTrong,
            GiaNhap = @GiaNhap,
            GiaBanDuKien = @GiaBanDuKien,
            MauSac = @MauSac,
            NgayNhapBai = @NgayNhapBai,
            GhiChu = @GhiChu,
            NgayCapNhat = SYSDATETIME()
        WHERE MoocId = @MoocId;
        """;

        // Tạo kết nối tới SQL Server
        using SqlConnection connection =
            Database.GetConnection();

        // Tạo câu lệnh SQL
        using SqlCommand command =
            new(sql, connection);

        // ID moóc cần cập nhật
        command.Parameters
            .Add("@MoocId", SqlDbType.Int)
            .Value = moocId;

        // Mã moóc
        command.Parameters
            .Add("@MaMooc", SqlDbType.VarChar, 30)
            .Value = input.MaMooc.Trim();

        // Số khung
        command.Parameters
            .Add("@SoKhung", SqlDbType.VarChar, 100)
            .Value = input.SoKhung.Trim();

        // Biển số có thể để trống
        command.Parameters
            .Add("@BienSo", SqlDbType.VarChar, 20)
            .Value = string.IsNullOrWhiteSpace(input.BienSo)
                ? DBNull.Value
                : input.BienSo.Trim();

        // ID loại moóc
        command.Parameters
            .Add("@LoaiMoocId", SqlDbType.Int)
            .Value = input.LoaiMoocId;

        // ID vị trí có thể NULL
        command.Parameters
            .Add("@ViTriId", SqlDbType.Int)
            .Value = input.ViTriId.HasValue
                ? input.ViTriId.Value
                : DBNull.Value;

        // Nhãn hiệu
        command.Parameters
            .Add("@NhanHieu", SqlDbType.NVarChar, 100)
            .Value = input.NhanHieu.Trim();

        // Model có thể để trống
        command.Parameters
            .Add("@Model", SqlDbType.NVarChar, 100)
            .Value = string.IsNullOrWhiteSpace(input.Model)
                ? DBNull.Value
                : input.Model.Trim();

        // Năm sản xuất có thể NULL
        command.Parameters
            .Add("@NamSanXuat", SqlDbType.Int)
            .Value = input.NamSanXuat.HasValue
                ? input.NamSanXuat.Value
                : DBNull.Value;

        // Tải trọng
        AddDecimalParameter(
            command,
            "@TaiTrong",
            input.TaiTrong
        );

        // Tự trọng
        AddDecimalParameter(
            command,
            "@TuTrong",
            input.TuTrong
        );

        // Tổng tải trọng
        AddDecimalParameter(
            command,
            "@TongTaiTrong",
            input.TongTaiTrong
        );

        // Giá nhập
        AddDecimalParameter(
            command,
            "@GiaNhap",
            input.GiaNhap,
            18,
            2
        );

        // Giá bán dự kiến
        AddDecimalParameter(
            command,
            "@GiaBanDuKien",
            input.GiaBanDuKien,
            18,
            2
        );

        // Màu sắc có thể để trống
        command.Parameters
            .Add("@MauSac", SqlDbType.NVarChar, 50)
            .Value = string.IsNullOrWhiteSpace(input.MauSac)
                ? DBNull.Value
                : input.MauSac.Trim();

        // Ngày nhập bãi
        command.Parameters
            .Add("@NgayNhapBai", SqlDbType.Date)
            .Value = input.NgayNhapBai.Date;

        // Ghi chú có thể để trống
        command.Parameters
            .Add("@GhiChu", SqlDbType.NVarChar, 1000)
            .Value = string.IsNullOrWhiteSpace(input.GhiChu)
                ? DBNull.Value
                : input.GhiChu.Trim();

        // Mở kết nối
        connection.Open();

        /*
         * ExecuteNonQuery trả về số dòng bị ảnh hưởng.
         * Nếu lớn hơn 0 nghĩa là cập nhật thành công.
         */
        int soDongAnhHuong =
            command.ExecuteNonQuery();

        return soDongAnhHuong > 0;
    }
    // Chuyển trạng thái moóc sang NGUNG_SU_DUNG
    public bool NgungSuDung(int moocId)
    {
        /*
         * Không xóa bản ghi khỏi database.
         * Chỉ cập nhật trạng thái để giữ lại lịch sử moóc.
         */
        const string sql = """
        UPDATE Mooc
        SET
            TrangThai = 'NGUNG_SU_DUNG',
            NgayCapNhat = SYSDATETIME()
        WHERE MoocId = @MoocId
          AND TrangThai <> 'NGUNG_SU_DUNG';
        """;

        // Tạo kết nối đến SQL Server
        using SqlConnection connection =
            Database.GetConnection();

        // Tạo lệnh SQL
        using SqlCommand command =
            new(sql, connection);

        // Truyền ID moóc cần ngừng sử dụng
        command.Parameters
            .Add("@MoocId", SqlDbType.Int)
            .Value = moocId;

        // Mở kết nối
        connection.Open();

        /*
         * ExecuteNonQuery trả về số dòng đã được cập nhật.
         * Lớn hơn 0 nghĩa là cập nhật thành công.
         */
        int soDongAnhHuong =
            command.ExecuteNonQuery();

        return soDongAnhHuong > 0;
    }
    // Lọc danh sách moóc theo từ khóa, loại moóc và trạng thái
    public List<Mooc> Filter(
        string? tuKhoa,
        int? loaiMoocId,
        string? trangThai)
    {
        /*
         * Điều kiện có dạng:
         *
         * @TuKhoa IS NULL
         * nghĩa là nếu không nhập từ khóa thì bỏ qua điều kiện tìm kiếm.
         *
         * @LoaiMoocId IS NULL
         * nghĩa là nếu chọn tất cả loại thì không lọc loại.
         *
         * @TrangThai IS NULL
         * nghĩa là nếu chọn tất cả trạng thái thì không lọc trạng thái.
         */
        const string sql = """
        SELECT
            m.MoocId,
            m.MaMooc,
            m.SoKhung,
            m.BienSo,
            lm.TenLoai,
            m.NhanHieu,
            m.Model,
            m.NamSanXuat,
            m.TaiTrong,
            vt.MaViTri,
            vt.TenViTri,
            vt.KhuVuc,
            m.GiaNhap,
            m.GiaBanDuKien,
            m.TrangThai,
            m.NgayNhapBai
        FROM Mooc AS m

        INNER JOIN LoaiMooc AS lm
            ON m.LoaiMoocId = lm.LoaiMoocId

        LEFT JOIN ViTriBai AS vt
            ON m.ViTriId = vt.ViTriId

        WHERE
        (
            @TuKhoa IS NULL
            OR m.MaMooc LIKE @TuKhoaTimKiem
            OR m.SoKhung LIKE @TuKhoaTimKiem
            OR ISNULL(m.BienSo, '') LIKE @TuKhoaTimKiem
            OR ISNULL(m.Model, '') LIKE @TuKhoaTimKiem
            OR lm.TenLoai LIKE @TuKhoaTimKiem
        )

        AND
        (
            @LoaiMoocId IS NULL
            OR m.LoaiMoocId = @LoaiMoocId
        )

        AND
        (
            @TrangThai IS NULL
            OR m.TrangThai = @TrangThai
        )

        ORDER BY m.MoocId DESC;
        """;

        // Danh sách chứa kết quả lọc
        List<Mooc> danhSach = new();

        // Tạo kết nối SQL Server
        using SqlConnection connection =
            Database.GetConnection();

        // Tạo câu lệnh SQL
        using SqlCommand command =
            new(sql, connection);

        // Chuẩn hóa từ khóa
        string? tuKhoaDaXuLy =
            string.IsNullOrWhiteSpace(tuKhoa)
                ? null
                : tuKhoa.Trim();

        /*
         * @TuKhoa chỉ dùng để kiểm tra NULL.
         * Nếu người dùng không nhập gì thì truyền DBNull.Value.
         */
        command.Parameters
            .Add("@TuKhoa", SqlDbType.NVarChar, 200)
            .Value = tuKhoaDaXuLy == null
                ? DBNull.Value
                : tuKhoaDaXuLy;

        /*
         * @TuKhoaTimKiem dùng cho LIKE.
         * Ví dụ người dùng nhập "ben"
         * thì gửi xuống SQL là "%ben%".
         */
        command.Parameters
            .Add("@TuKhoaTimKiem", SqlDbType.NVarChar, 202)
            .Value = tuKhoaDaXuLy == null
                ? DBNull.Value
                : $"%{tuKhoaDaXuLy}%";

        // Loại moóc; NULL nghĩa là tất cả loại
        command.Parameters
            .Add("@LoaiMoocId", SqlDbType.Int)
            .Value = loaiMoocId.HasValue
                ? loaiMoocId.Value
                : DBNull.Value;

        // Trạng thái; NULL nghĩa là tất cả trạng thái
        command.Parameters
            .Add("@TrangThai", SqlDbType.VarChar, 30)
            .Value = string.IsNullOrWhiteSpace(trangThai)
                ? DBNull.Value
                : trangThai;

        // Mở kết nối
        connection.Open();

        // Chạy câu SELECT
        using SqlDataReader reader =
            command.ExecuteReader();

        // Đọc từng dòng kết quả
        while (reader.Read())
        {
            danhSach.Add(
                DocMoocTuReader(reader)
            );
        }

        // Trả danh sách về Form
        return danhSach;
    }
    

}