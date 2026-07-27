using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyMoocBaiKho.Models;

// Model chứa dữ liệu lấy từ Form thêm moóc
public class MoocInput
{
    // Mã quản lý nội bộ
    public string MaMooc { get; set; } = string.Empty;

    // Số khung
    public string SoKhung { get; set; } = string.Empty;

    // Biển số có thể để trống
    public string? BienSo { get; set; }

    // ID loại moóc
    public int LoaiMoocId { get; set; }

    // ID vị trí có thể để trống
    public int? ViTriId { get; set; }

    // Nhãn hiệu
    public string NhanHieu { get; set; } = "HATICO";

    // Model có thể để trống
    public string? Model { get; set; }

    // Năm sản xuất
    public int? NamSanXuat { get; set; }

    // Tải trọng
    public decimal? TaiTrong { get; set; }

    // Tự trọng
    public decimal? TuTrong { get; set; }

    // Tổng tải trọng
    public decimal? TongTaiTrong { get; set; }

    // Giá nhập
    public decimal GiaNhap { get; set; }

    // Giá bán dự kiến
    public decimal GiaBanDuKien { get; set; }

    // Màu sắc
    public string? MauSac { get; set; }

    // Ngày nhập bãi
    public DateTime NgayNhapBai { get; set; }

    // Ghi chú
    public string? GhiChu { get; set; }
}
