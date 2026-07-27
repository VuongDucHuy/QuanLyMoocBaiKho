using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyMoocBaiKho.Models;

/// <summary>
/// Dữ liệu nhận từ Form khi thêm hoặc sửa loại moóc.
/// </summary>
public class LoaiMoocInput
{
    // Mã loại moóc
    public string MaLoai { get; set; } = string.Empty;

    // Tên loại moóc
    public string TenLoai { get; set; } = string.Empty;

    // Mô tả loại moóc
    public string? MoTa { get; set; }
}
