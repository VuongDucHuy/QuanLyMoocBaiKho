using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyMoocBaiKho.Models;

// Model dùng để đưa dữ liệu lên ComboBox
public class DanhMucItem
{
    // ID thật trong database
    public int Id { get; set; }

    // Tên hiển thị cho người dùng
    public string Ten { get; set; } = string.Empty;
}
