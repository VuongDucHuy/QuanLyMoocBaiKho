using QuanLyMoocBaiKho.Models;
using QuanLyMoocBaiKho.Repositories;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace QuanLyMoocBaiKho.Forms
{
    public partial class FrmDanhSachLoaiMooc : Form
    {
       
        // Repository xử lý dữ liệu loại moóc
        private readonly LoaiMoocRepository _repository = new();

        public FrmDanhSachLoaiMooc()
        {
            InitializeComponent();

            // Gắn sự kiện khi Form được mở
            Load += FrmDanhSachLoaiMooc_Load;

            // Nhấn Enter sẽ thực hiện tìm kiếm
            AcceptButton = btnTimKiem;

            dgvLoaiMooc.CellDoubleClick += dgvLoaiMooc_CellDoubleClick;
        }

        /// <summary>
        /// Chạy khi Form được mở.
        /// </summary>
        private void FrmDanhSachLoaiMooc_Load(
            object? sender,
            EventArgs e)
        {
            TaiDanhSach();
        }

        private void dgvLoaiMooc_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            btnSua.PerformClick();
        }

        /// <summary>
        /// Tải toàn bộ danh sách loại moóc.
        /// </summary>
        /// 

        private void TaiDanhSach()
        {
            try
            {
                List<LoaiMooc> danhSach =
                    _repository.GetAll();

                HienThiDanhSach(danhSach);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Không thể tải danh sách loại moóc.\n\n{ex.Message}",
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Hiển thị dữ liệu lên DataGridView.
        /// </summary>
        private void HienThiDanhSach(
            List<LoaiMooc> danhSach)
        {
            dgvLoaiMooc.DataSource = null;

            // Tạo dữ liệu hiển thị riêng để đổi bool thành chữ
            dgvLoaiMooc.DataSource = danhSach.Select(x => new
            {
                x.LoaiMoocId,
                x.MaLoai,
                x.TenLoai,
                x.MoTa,

                TrangThaiHienThi =
                    x.TrangThai
                        ? "Đang sử dụng"
                        : "Ngừng sử dụng",

                x.NgayTao
            }).ToList();

            DinhDangCot();
        }

        /// <summary>
        /// Đặt tiêu đề và ẩn các cột không cần thiết.
        /// </summary>
        private void DinhDangCot()
        {
            if (dgvLoaiMooc.Columns.Count == 0)
            {
                return;
            }

            dgvLoaiMooc.Columns["LoaiMoocId"].Visible = false;

            dgvLoaiMooc.Columns["MaLoai"].HeaderText =
                "Mã loại";

            dgvLoaiMooc.Columns["TenLoai"].HeaderText =
                "Tên loại moóc";

            dgvLoaiMooc.Columns["MoTa"].HeaderText =
                "Mô tả";

            dgvLoaiMooc.Columns["TrangThaiHienThi"].HeaderText =
                "Trạng thái";

            dgvLoaiMooc.Columns["NgayTao"].HeaderText =
                "Ngày tạo";

            dgvLoaiMooc.Columns["NgayTao"].DefaultCellStyle.Format =
                "dd/MM/yyyy HH:mm";
        }

        /// <summary>
        /// Lấy ID loại moóc đang được chọn.
        /// </summary>
        private int? LayLoaiMoocIdDangChon()
        {
            if (dgvLoaiMooc.CurrentRow == null)
            {
                return null;
            }

            object? giaTri =
                dgvLoaiMooc.CurrentRow.Cells["LoaiMoocId"].Value;

            if (giaTri == null ||
                giaTri == DBNull.Value)
            {
                return null;
            }

            return Convert.ToInt32(giaTri);
        }

        /// <summary>
        /// Tìm kiếm loại moóc.
        /// </summary>
        private void btnTimKiem_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                string tuKhoa =
                    txtTuKhoa.Text.Trim();

                List<LoaiMooc> danhSach =
                    _repository.Search(tuKhoa);

                HienThiDanhSach(danhSach);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Không thể tìm kiếm.\n\n{ex.Message}",
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Tải lại toàn bộ danh sách.
        /// </summary>
        private void btnTaiLai_Click(
            object sender,
            EventArgs e)
        {
            txtTuKhoa.Clear();
            TaiDanhSach();
        }

        /// <summary>
        /// Ngừng sử dụng loại moóc đang chọn.
        /// </summary>
        private void btnNgungSuDung_Click(
            object sender,
            EventArgs e)
        {
            int? loaiMoocId =
                LayLoaiMoocIdDangChon();

            if (loaiMoocId == null)
            {
                MessageBox.Show(
                    "Vui lòng chọn loại moóc cần ngừng sử dụng.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            DialogResult ketQua =
                MessageBox.Show(
                    "Bạn có chắc muốn ngừng sử dụng loại moóc này không?",
                    "Xác nhận",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

            if (ketQua != DialogResult.Yes)
            {
                return;
            }

            try
            {
                _repository.NgungSuDung(
                    loaiMoocId.Value);

                MessageBox.Show(
                    "Đã ngừng sử dụng loại moóc.",
                    "Thành công",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                TaiDanhSach();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Không thể ngừng sử dụng.\n\n{ex.Message}",
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Kích hoạt lại loại moóc đang chọn.
        /// </summary>
        private void btnKichHoatLai_Click(
            object sender,
            EventArgs e)
        {
            int? loaiMoocId =
                LayLoaiMoocIdDangChon();

            if (loaiMoocId == null)
            {
                MessageBox.Show(
                    "Vui lòng chọn loại moóc cần kích hoạt.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            try
            {
                _repository.KichHoatLai(
                    loaiMoocId.Value);

                MessageBox.Show(
                    "Đã kích hoạt lại loại moóc.",
                    "Thành công",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                TaiDanhSach();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Không thể kích hoạt lại.\n\n{ex.Message}",
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnThem_Click( object sender, EventArgs e)
        {
            using FrmThemLoaiMooc form =
                new FrmThemLoaiMooc();

            DialogResult ketQua =
                form.ShowDialog(this);

            if (ketQua == DialogResult.OK)
            {
                TaiDanhSach();
            }
        }

        private void btnSua_Click(object sender,EventArgs e)
        {
            int? loaiMoocId =
                LayLoaiMoocIdDangChon();

            if (loaiMoocId == null)
            {
                MessageBox.Show(
                    "Vui lòng chọn loại moóc cần sửa.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            using FrmThemLoaiMooc form =
                new FrmThemLoaiMooc(
                    loaiMoocId.Value);

            DialogResult ketQua =
                form.ShowDialog(this);

            if (ketQua == DialogResult.OK)
            {
                TaiDanhSach();
            }
        }
    }
}
