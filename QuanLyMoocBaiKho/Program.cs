using QuanLyMoocBaiKho.Forms;

namespace QuanLyMoocBaiKho;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        // Khởi tạo cấu hình mặc định của WinForms
        ApplicationConfiguration.Initialize();

        // Mở màn hình danh sách moóc đầu tiên
        Application.Run(new FrmDanhSachMooc());

        Application.Run(
            new FrmDanhSachLoaiMooc());
    }
}