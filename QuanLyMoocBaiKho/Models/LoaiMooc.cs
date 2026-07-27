using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyMoocBaiKho.Models;

/// <summary>
/// Đại diện cho một loại moóc trong cơ sở dữ liệu.
/// </summary>
public class LoaiMooc
{
    // Khóa chính của bảng LoaiMooc
    public int LoaiMoocId { get; set; }

    // Mã loại moóc, ví dụ: MB, MS, MX
    public string MaLoai { get; set; } = string.Empty;

    // Tên loại moóc, ví dụ: Moóc ben
    public string TenLoai { get; set; } = string.Empty;

    // Mô tả chi tiết, có thể để trống
    public string? MoTa { get; set; }

    // true = đang sử dụng
    // false = ngừng sử dụng
    public bool TrangThai { get; set; }

    // Ngày tạo bản ghi
    public DateTime NgayTao { get; set; }
}