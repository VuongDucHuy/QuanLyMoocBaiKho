namespace QuanLyMoocBaiKho.Models;

// Đại diện cho một dòng moóc lấy từ database
public class Mooc
{
    // ID nội bộ trong database
    public int MoocId { get; set; }

    // Mã quản lý moóc
    public string MaMooc { get; set; } = string.Empty;

    // Số khung
    public string SoKhung { get; set; } = string.Empty;

    // Biển số có thể chưa có nên dùng dấu ?
    public string? BienSo { get; set; }

    // Tên loại moóc
    public string TenLoai { get; set; } = string.Empty;

    // Nhãn hiệu
    public string NhanHieu { get; set; } = string.Empty;

    // Model có thể để trống
    public string? Model { get; set; }

    // Năm sản xuất có thể để trống
    public int? NamSanXuat { get; set; }

    // Tải trọng có thể để trống
    public decimal? TaiTrong { get; set; }

    // Mã vị trí có thể để trống
    public string? MaViTri { get; set; }

    // Tên vị trí
    public string? TenViTri { get; set; }

    // Khu vực
    public string? KhuVuc { get; set; }

    // Giá nhập
    public decimal GiaNhap { get; set; }

    // Giá bán dự kiến
    public decimal GiaBanDuKien { get; set; }

    // Trạng thái moóc
    public string TrangThai { get; set; } = string.Empty;

    // Ngày nhập bãi
    public DateTime NgayNhapBai { get; set; }
}