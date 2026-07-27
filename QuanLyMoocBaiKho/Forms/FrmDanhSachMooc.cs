// Lớp kiểm tra kết nối database
using QuanLyMoocBaiKho.Data;
using QuanLyMoocBaiKho.Forms;
using QuanLyMoocBaiKho.Models;

// Repository đọc dữ liệu moóc
using QuanLyMoocBaiKho.Repositories;

namespace QuanLyMoocBaiKho;

public partial class FrmDanhSachMooc : Form
{
    // Đối tượng dùng để đọc dữ liệu moóc
    private readonly MoocRepository _moocRepository = new();

    // Hàm được chạy khi Form được tạo
    public FrmDanhSachMooc()
    {
        // Tạo các control đã thiết kế
        InitializeComponent();

        // Gắn sự kiện Form Load bằng code
        Load += FrmDanhSachMooc_Load;

        // Nhấn Enter sẽ tự động bấm nút Tìm kiếm
        AcceptButton = btnTimKiem;
    }

    // Chạy khi Form danh sách vừa mở
    private void FrmDanhSachMooc_Load(
        object? sender,
        EventArgs e)
    {
        // Tải danh sách loại cho bộ lọc
        TaiBoLocLoaiMooc();

        // Tải danh sách trạng thái cho bộ lọc
        TaiBoLocTrangThai();

        // Tải toàn bộ danh sách moóc
        TaiDanhSachMooc();
    }



    // Tải danh sách loại moóc vào ComboBox lọc
    private void TaiBoLocLoaiMooc()
    {
        try
        {
            // Lấy loại moóc từ Repository
            List<DanhMucItem> danhSach =
                _moocRepository.GetLoaiMooc();

            // Thêm lựa chọn tất cả loại
            danhSach.Insert(
                0,
                new DanhMucItem
                {
                    Id = 0,
                    Ten = "-- Tất cả loại --"
                }
            );

            // Gán dữ liệu vào ComboBox
            cboLocLoaiMooc.DataSource = danhSach;

            // Nội dung hiển thị
            cboLocLoaiMooc.DisplayMember =
                nameof(DanhMucItem.Ten);

            // Giá trị thực
            cboLocLoaiMooc.ValueMember =
                nameof(DanhMucItem.Id);

            // Chọn tất cả loại mặc định
            cboLocLoaiMooc.SelectedIndex = 0;
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Không thể tải bộ lọc loại moóc.\n\n{ex.Message}",
                "Lỗi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
    }
    // Tải danh sách trạng thái vào ComboBox lọc
    private void TaiBoLocTrangThai()
    {
        /*
         * Key là giá trị lưu trong SQL Server.
         * Value là nội dung hiển thị cho người dùng.
         */
        Dictionary<string, string> trangThai =
            new()
            {
            { "", "-- Tất cả trạng thái --" },
            { "TRONG_KHO", "Trong kho" },
            { "DA_DAT_COC", "Đã đặt cọc" },
            { "DA_BAN", "Đã bán" },
            { "DANG_SUA_CHUA", "Đang sửa chữa" },
            { "CHO_BAN_GIAO", "Chờ bàn giao" },
            { "DA_BAN_GIAO", "Đã bàn giao" },
            { "NGUNG_SU_DUNG", "Ngừng sử dụng" }
            };

        // Đưa dữ liệu vào ComboBox
        cboLocTrangThai.DataSource =
            new BindingSource(
                trangThai,
                null
            );

        // Hiển thị phần Value
        cboLocTrangThai.DisplayMember = "Value";

        // Giá trị dùng để lọc là Key
        cboLocTrangThai.ValueMember = "Key";

        // Mặc định chọn tất cả
        cboLocTrangThai.SelectedIndex = 0;
    }


    // Chạy khi người dùng bấm Kiểm tra kết nối
    private void btnKiemTraKetNoi_Click(
        object sender,
        EventArgs e)
    {
        // Gọi hàm kiểm tra kết nối
        bool thanhCong =
            Database.TestConnection(out string message);

        // Hiển thị trạng thái lên Label
        lblTrangThai.Text = message;

        // Hiện hộp thông báo
        MessageBox.Show(
            message,
            thanhCong ? "Thành công" : "Lỗi kết nối",
            MessageBoxButtons.OK,
            thanhCong
                ? MessageBoxIcon.Information
                : MessageBoxIcon.Error
        );
    }

    // Chạy khi người dùng bấm Làm mới
    private void btnLamMoi_Click(
        object sender,
        EventArgs e)
    {
        // Xóa từ khóa tìm kiếm
        txtTuKhoa.Clear();

        // Chọn tất cả loại
        cboLocLoaiMooc.SelectedIndex = 0;

        // Chọn tất cả trạng thái
        cboLocTrangThai.SelectedIndex = 0;

        // Tải lại toàn bộ dữ liệu
        TaiDanhSachMooc();
    }

    // Hàm tải danh sách moóc lên DataGridView
    private void TaiDanhSachMooc()
    {
        try
        {
            // Cho phép tự tạo cột từ Model
            dgvDanhSachMooc.AutoGenerateColumns = true;

            // Gán danh sách lấy từ SQL cho bảng
            dgvDanhSachMooc.DataSource =
                _moocRepository.GetAll();

            // Đổi tên và định dạng cột
            DinhDangBang();

            // Hiển thị số lượng dòng
            lblTrangThai.Text =
                $"Đã tải {dgvDanhSachMooc.Rows.Count} moóc.";
        }
        catch (Exception ex)
        {
            // Hiện lỗi nếu không tải được dữ liệu
            MessageBox.Show(
                $"Không thể tải danh sách moóc.\n\n{ex.Message}",
                "Lỗi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
    }

    // Định dạng các cột của DataGridView
    private void DinhDangBang()
    {
        // Nếu chưa có cột thì không làm gì
        if (dgvDanhSachMooc.Columns.Count == 0)
        {
            return;
        }

        // Ẩn ID nội bộ
        dgvDanhSachMooc.Columns["MoocId"].Visible = false;

        // Đổi tiêu đề các cột sang tiếng Việt
        dgvDanhSachMooc.Columns["MaMooc"].HeaderText =
            "Mã moóc";

        dgvDanhSachMooc.Columns["SoKhung"].HeaderText =
            "Số khung";

        dgvDanhSachMooc.Columns["BienSo"].HeaderText =
            "Biển số";

        dgvDanhSachMooc.Columns["TenLoai"].HeaderText =
            "Loại moóc";

        dgvDanhSachMooc.Columns["NhanHieu"].HeaderText =
            "Nhãn hiệu";

        dgvDanhSachMooc.Columns["Model"].HeaderText =
            "Model";

        dgvDanhSachMooc.Columns["NamSanXuat"].HeaderText =
            "Năm sản xuất";

        dgvDanhSachMooc.Columns["TaiTrong"].HeaderText =
            "Tải trọng";

        dgvDanhSachMooc.Columns["MaViTri"].HeaderText =
            "Mã vị trí";

        dgvDanhSachMooc.Columns["TenViTri"].HeaderText =
            "Vị trí";

        dgvDanhSachMooc.Columns["KhuVuc"].HeaderText =
            "Khu vực";

        dgvDanhSachMooc.Columns["GiaNhap"].HeaderText =
            "Giá nhập";

        dgvDanhSachMooc.Columns["GiaBanDuKien"].HeaderText =
            "Giá bán dự kiến";

        dgvDanhSachMooc.Columns["TrangThai"].HeaderText =
            "Trạng thái";

        dgvDanhSachMooc.Columns["NgayNhapBai"].HeaderText =
            "Ngày nhập bãi";

        // Hiển thị giá có dấu phân cách hàng nghìn
        dgvDanhSachMooc
            .Columns["GiaNhap"]
            .DefaultCellStyle.Format = "N0";

        dgvDanhSachMooc
            .Columns["GiaBanDuKien"]
            .DefaultCellStyle.Format = "N0";

        // Hiển thị ngày theo dạng ngày/tháng/năm
        dgvDanhSachMooc
            .Columns["NgayNhapBai"]
            .DefaultCellStyle.Format = "dd/MM/yyyy";
    }

    // Chạy khi người dùng bấm nút Tìm kiếm
    private void btnTimKiem_Click(
        object sender,
        EventArgs e)
    {
        // Lấy từ khóa người dùng nhập
        string tuKhoa = txtTuKhoa.Text.Trim();

        // Nếu chưa nhập gì thì tải toàn bộ danh sách
        if (string.IsNullOrWhiteSpace(tuKhoa))
        {
            TaiDanhSachMooc();
            return;
        }

        try
        {
            // Gọi Repository để tìm dữ liệu
            dgvDanhSachMooc.DataSource =
                _moocRepository.Search(tuKhoa);

            // Định dạng lại bảng
            DinhDangBang();

            // Hiển thị số lượng kết quả tìm được
            lblTrangThai.Text =
                $"Tìm thấy {dgvDanhSachMooc.Rows.Count} moóc.";
        }
        catch (Exception ex)
        {
            // Hiện lỗi nếu tìm kiếm thất bại
            MessageBox.Show(
                $"Không thể tìm kiếm moóc.\n\n{ex.Message}",
                "Lỗi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
    }
    // Chạy khi người dùng bấm nút Thêm moóc
    private void btnThem_Click(
        object sender,
        EventArgs e)
    {
        // Tạo Form thêm moóc
        using FrmThemMooc formThem = new();

        // Mở Form dạng hộp thoại
        DialogResult result = formThem.ShowDialog(this);

        // Nếu thêm thành công thì tải lại danh sách
        if (result == DialogResult.OK)
        {
            TaiDanhSachMooc();
        }
    }

    private void btnSua_Click(object sender, EventArgs e)
    {
        int moocId = Convert.ToInt32(dgvDanhSachMooc.CurrentRow.Cells["MoocId"].Value);

        using FrmThemMooc frm =
            new FrmThemMooc(moocId);

        if (frm.ShowDialog() == DialogResult.OK)
        {
            TaiDanhSachMooc();
        }
    }

    // Chạy khi người dùng bấm nút Ngừng sử dụng
    private void btnNgungSuDung_Click(
        object sender,
        EventArgs e)
    {
        // Kiểm tra người dùng đã chọn một dòng hay chưa
        if (dgvDanhSachMooc.CurrentRow == null)
        {
            MessageBox.Show(
                "Vui lòng chọn moóc cần ngừng sử dụng.",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );

            return;
        }

        // Lấy ID của moóc đang được chọn
        object? giaTriId =
            dgvDanhSachMooc.CurrentRow
                .Cells["MoocId"]
                .Value;

        // Kiểm tra ID có hợp lệ không
        if (giaTriId == null ||
            !int.TryParse(
                giaTriId.ToString(),
                out int moocId))
        {
            MessageBox.Show(
                "Không lấy được ID của moóc.",
                "Lỗi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );

            return;
        }

        // Lấy mã moóc để đưa vào nội dung xác nhận
        string maMooc =
            dgvDanhSachMooc.CurrentRow
                .Cells["MaMooc"]
                .Value?
                .ToString()
            ?? string.Empty;

        // Lấy trạng thái hiện tại
        string trangThai =
            dgvDanhSachMooc.CurrentRow
                .Cells["TrangThai"]
                .Value?
                .ToString()
            ?? string.Empty;

        // Nếu đã ngừng sử dụng thì không xử lý lại
        if (trangThai == "NGUNG_SU_DUNG")
        {
            MessageBox.Show(
                $"Moóc {maMooc} đã ở trạng thái ngừng sử dụng.",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            return;
        }

        // Hỏi người dùng xác nhận trước khi cập nhật
        DialogResult xacNhan =
            MessageBox.Show(
                $"Bạn có chắc muốn ngừng sử dụng moóc {maMooc} không?\n\n" +
                "Dữ liệu moóc vẫn được giữ lại trong hệ thống.",
                "Xác nhận ngừng sử dụng",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

        // Nếu người dùng chọn No thì dừng
        if (xacNhan != DialogResult.Yes)
        {
            return;
        }

        try
        {
            // Gọi Repository để cập nhật trạng thái
            bool thanhCong =
                _moocRepository.NgungSuDung(moocId);

            if (!thanhCong)
            {
                MessageBox.Show(
                    "Không thể cập nhật trạng thái moóc.",
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return;
            }

            MessageBox.Show(
                $"Đã ngừng sử dụng moóc {maMooc}.",
                "Thành công",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            // Tải lại danh sách để hiển thị trạng thái mới
            TaiDanhSachMooc();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Không thể ngừng sử dụng moóc.\n\n{ex.Message}",
                "Lỗi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
    }

    // Chạy khi người dùng bấm nút Lọc
    private void btnLoc_Click(
        object sender,
        EventArgs e)
    {
        try
        {
            // Lấy từ khóa đang nhập
            string tuKhoa =
                txtTuKhoa.Text.Trim();

            // Mặc định không lọc loại
            int? loaiMoocId = null;

            // Kiểm tra loại đang chọn
            if (cboLocLoaiMooc.SelectedValue != null)
            {
                int giaTriLoai =
                    Convert.ToInt32(
                        cboLocLoaiMooc.SelectedValue
                    );

                // ID bằng 0 nghĩa là tất cả loại
                if (giaTriLoai > 0)
                {
                    loaiMoocId = giaTriLoai;
                }
            }

            // Mặc định không lọc trạng thái
            string? trangThai = null;

            // Lấy giá trị trạng thái đang chọn
            if (cboLocTrangThai.SelectedValue != null)
            {
                string giaTriTrangThai =
                    cboLocTrangThai.SelectedValue
                        .ToString()
                    ?? string.Empty;

                // Chuỗi rỗng nghĩa là tất cả trạng thái
                if (!string.IsNullOrWhiteSpace(
                    giaTriTrangThai))
                {
                    trangThai = giaTriTrangThai;
                }
            }

            // Gọi Repository để lọc
            dgvDanhSachMooc.DataSource =
                _moocRepository.Filter(
                    tuKhoa,
                    loaiMoocId,
                    trangThai
                );

            // Định dạng lại bảng
            DinhDangBang();

            // Hiển thị số lượng kết quả
            lblTrangThai.Text =
                $"Tìm thấy {dgvDanhSachMooc.Rows.Count} moóc.";
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Không thể lọc danh sách moóc.\n\n{ex.Message}",
                "Lỗi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
    }
}