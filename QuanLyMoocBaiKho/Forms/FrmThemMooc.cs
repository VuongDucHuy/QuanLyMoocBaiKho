using Microsoft.Data.SqlClient;
using QuanLyMoocBaiKho.Models;
using QuanLyMoocBaiKho.Repositories;


namespace QuanLyMoocBaiKho.Forms;

public partial class FrmThemMooc : Form
{
    // ID moóc đang sửa
    // Nếu bằng 0 thì Form đang ở chế độ thêm mới
    private readonly int _moocId;
    // Repository thao tác với SQL Server
    private readonly MoocRepository _repository = new();

    public FrmThemMooc(int moocId = 0)
    {
        // Khởi tạo giao diện
        InitializeComponent();

        // Lưu ID moóc đang sửa
        _moocId = moocId;

        // Chạy sự kiện khi Form mở
        Load += FrmThemMooc_Load;
    }

    /// <summary>
    /// Chạy khi Form vừa mở
    /// </summary>
    private void FrmThemMooc_Load(
    object sender,
    EventArgs e)
    {
        // Tải loại moóc vào ComboBox
        TaiLoaiMooc();

        // Tải vị trí bãi vào ComboBox
        TaiViTri();

        // Nếu thêm mới
        if (_moocId == 0)
        {
            // Tiêu đề Form
            Text = "Thêm moóc mới";

            // Ngày nhập mặc định là hôm nay
            dtpNgayNhapBai.Value = DateTime.Today;

            // Nhãn hiệu mặc định
            txtNhanHieu.Text = "HATICO";

            // Đưa con trỏ vào ô mã moóc
            txtMaMooc.Focus();
        }
        else
        {
            // Nếu có ID thì chuyển sang chế độ sửa
            Text = "Sửa thông tin moóc";

            // Tải dữ liệu moóc cần sửa lên Form
            TaiDuLieuLenForm();
        }
    }

    // Tải dữ liệu của moóc cần sửa lên các control
    private void TaiDuLieuLenForm()
    {
        try
        {
            // Lấy dữ liệu theo ID
            MoocInput? mooc =
                _repository.GetById(_moocId);

            // Không tìm thấy dữ liệu
            if (mooc == null)
            {
                MessageBox.Show(
                    "Không tìm thấy thông tin moóc.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                Close();
                return;
            }

            // Đưa dữ liệu lên các ô nhập liệu
            txtMaMooc.Text = mooc.MaMooc;
            txtSoKhung.Text = mooc.SoKhung;
            txtBienSo.Text = mooc.BienSo ?? string.Empty;

            // Chọn đúng loại moóc
            cboLoaiMooc.SelectedValue =
                mooc.LoaiMoocId;

            // Nếu chưa có vị trí thì chọn mục ID = 0
            cboViTri.SelectedValue =
                mooc.ViTriId ?? 0; 

            txtNhanHieu.Text = mooc.NhanHieu;
            txtModel.Text = mooc.Model ?? string.Empty;

            // Gán giá trị cho NumericUpDown
            nudNamSanXuat.Value =
                mooc.NamSanXuat ?? DateTime.Today.Year;

            nudTaiTrong.Value =
                mooc.TaiTrong ?? 0;

            nudTuTrong.Value =
                mooc.TuTrong ?? 0;

            nudTongTaiTrong.Value =
                mooc.TongTaiTrong ?? 0;

            nudGiaNhap.Value =
                mooc.GiaNhap;

            nudGiaBanDuKien.Value =
                mooc.GiaBanDuKien;

            txtMauSac.Text =
                mooc.MauSac ?? string.Empty;

            dtpNgayNhapBai.Value =
                mooc.NgayNhapBai;

            txtGhiChu.Text =
                mooc.GhiChu ?? string.Empty;
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Không thể tải dữ liệu moóc.\n\n{ex.Message}",
                "Lỗi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
    }
    /// <summary>
    /// Load danh sách loại moóc
    /// </summary>
    private void TaiLoaiMooc()
    {
        cboLoaiMooc.DataSource =
            _repository.GetLoaiMooc();

        cboLoaiMooc.DisplayMember = "Ten";

        cboLoaiMooc.ValueMember = "Id";

        cboLoaiMooc.SelectedIndex = -1;
    }

    /// <summary>
    /// Load vị trí bãi
    /// </summary>
    private void TaiViTri()
    {
        List<DanhMucItem> ds =
            _repository.GetViTriBai();

        ds.Insert(0, new DanhMucItem
        {
            Id = 0,
            Ten = "-- Chưa xếp vị trí --"
        });

        cboViTri.DataSource = ds;

        cboViTri.DisplayMember = "Ten";

        cboViTri.ValueMember = "Id";

        cboViTri.SelectedIndex = 0;
    }

    /// <summary>
    /// Kiểm tra dữ liệu nhập
    /// </summary>
    private bool KiemTraDuLieu()
    {
        if (string.IsNullOrWhiteSpace(txtMaMooc.Text))
        {
            MessageBox.Show("Chưa nhập mã moóc.");

            txtMaMooc.Focus();

            return false;
        }

        if (string.IsNullOrWhiteSpace(txtSoKhung.Text))
        {
            MessageBox.Show("Chưa nhập số khung.");

            txtSoKhung.Focus();

            return false;
        }

        if (cboLoaiMooc.SelectedIndex < 0)
        {
            MessageBox.Show("Chưa chọn loại moóc.");

            cboLoaiMooc.Focus();

            return false;
        }

        return true;
    }

    /// <summary>
    /// Lấy dữ liệu từ Form
    /// </summary>
    private MoocInput LayDuLieu()
    {
        int viTri =
            Convert.ToInt32(cboViTri.SelectedValue);

        return new MoocInput
        {
            MaMooc = txtMaMooc.Text.Trim(),

            SoKhung = txtSoKhung.Text.Trim(),

            BienSo = txtBienSo.Text.Trim(),

            LoaiMoocId =
                Convert.ToInt32(cboLoaiMooc.SelectedValue),

            ViTriId =
                viTri == 0 ? null : viTri,

            NhanHieu = txtNhanHieu.Text,

            Model = txtModel.Text,

            NamSanXuat =
                Convert.ToInt32(nudNamSanXuat.Value),

            TaiTrong = nudTaiTrong.Value,

            TuTrong = nudTuTrong.Value,

            TongTaiTrong = nudTongTaiTrong.Value,

            GiaNhap = nudGiaNhap.Value,

            GiaBanDuKien =
                nudGiaBanDuKien.Value,

            MauSac = txtMauSac.Text,

            NgayNhapBai =
                dtpNgayNhapBai.Value,

            GhiChu = txtGhiChu.Text
        };
    }

    /// <summary>
    /// Nút lưu
    /// </summary>
    private void btnLuu_Click(
        object sender,
        EventArgs e)
    {
        if (!KiemTraDuLieu())
            return;

        try
        {
            MoocInput input =
                LayDuLieu();

            if (_moocId == 0)
            {
                _repository.Add(input);

                MessageBox.Show("Thêm thành công.");
            }
            else
            {
                _repository.Update(_moocId, input);

                MessageBox.Show("Cập nhật thành công.");
            }

            MessageBox.Show(
                "Thêm moóc thành công.");

            DialogResult = DialogResult.OK;

            Close();
        }
        catch (SqlException ex)
        {
            if (ex.Number == 2627 ||
                ex.Number == 2601)
            {
                MessageBox.Show(
                    "Mã moóc hoặc số khung đã tồn tại.");
            }
            else
            {
                MessageBox.Show(ex.Message);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }

    /// <summary>
    /// Nút hủy
    /// </summary>
    private void btnHuy_Click(
        object sender,
        EventArgs e)
    {
        Close();
    }
}