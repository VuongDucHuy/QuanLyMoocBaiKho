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
    public partial class FrmThemLoaiMooc : Form
    {

       // Repository xử lý dữ liệu loại moóc
        private readonly LoaiMoocRepository _repository = new();

        // ID = 0 nghĩa là đang thêm mới
        // ID > 0 nghĩa là đang chỉnh sửa
        private readonly int _loaiMoocId;

        public FrmThemLoaiMooc(int loaiMoocId = 0)
        {
            InitializeComponent();

            _loaiMoocId = loaiMoocId;

            Load += FrmThemLoaiMooc_Load;

            // Nhấn Enter tương đương nút Lưu
            AcceptButton = btnLuu;

            // Nhấn Escape tương đương nút Hủy
            CancelButton = btnHuy;
        }

        /// <summary>
        /// Chạy khi Form được mở.
        /// </summary>
        private void FrmThemLoaiMooc_Load(
            object? sender,
            EventArgs e)
        {
            if (_loaiMoocId > 0)
            {
                lblTieuDe.Text = "SỬA LOẠI MOÓC";
                Text = "Sửa loại moóc";

                TaiDuLieuLenForm();
            }
            else
            {
                lblTieuDe.Text = "THÊM LOẠI MOÓC";
                Text = "Thêm loại moóc";

                txtMaLoai.Focus();
            }
        }

        /// <summary>
        /// Lấy dữ liệu loại moóc theo ID và đưa lên Form.
        /// </summary>
        private void TaiDuLieuLenForm()
        {
            try
            {
                LoaiMooc? loaiMooc =
                    _repository.GetById(_loaiMoocId);

                if (loaiMooc == null)
                {
                    MessageBox.Show(
                        "Không tìm thấy loại moóc.",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    DialogResult = DialogResult.Cancel;
                    Close();
                    return;
                }

                txtMaLoai.Text = loaiMooc.MaLoai;
                txtTenLoai.Text = loaiMooc.TenLoai;
                txtMoTa.Text = loaiMooc.MoTa ?? string.Empty;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Không thể tải dữ liệu loại moóc.\n\n{ex.Message}",
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                DialogResult = DialogResult.Cancel;
                Close();
            }
        }

        /// <summary>
        /// Kiểm tra dữ liệu người dùng nhập.
        /// </summary>
        private bool KiemTraDuLieu()
        {
            string maLoai = txtMaLoai.Text.Trim();
            string tenLoai = txtTenLoai.Text.Trim();

            if (string.IsNullOrWhiteSpace(maLoai))
            {
                MessageBox.Show(
                    "Vui lòng nhập mã loại moóc.",
                    "Thiếu dữ liệu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtMaLoai.Focus();
                return false;
            }

            if (maLoai.Length > 30)
            {
                MessageBox.Show(
                    "Mã loại moóc không được vượt quá 30 ký tự.",
                    "Dữ liệu không hợp lệ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtMaLoai.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(tenLoai))
            {
                MessageBox.Show(
                    "Vui lòng nhập tên loại moóc.",
                    "Thiếu dữ liệu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtTenLoai.Focus();
                return false;
            }

            if (tenLoai.Length > 100)
            {
                MessageBox.Show(
                    "Tên loại moóc không được vượt quá 100 ký tự.",
                    "Dữ liệu không hợp lệ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtTenLoai.Focus();
                return false;
            }

            if (txtMoTa.Text.Trim().Length > 500)
            {
                MessageBox.Show(
                    "Mô tả không được vượt quá 500 ký tự.",
                    "Dữ liệu không hợp lệ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtMoTa.Focus();
                return false;
            }

            bool maLoaiDaTonTai =
                _repository.MaLoaiDaTonTai(
                    maLoai,
                    _loaiMoocId);

            if (maLoaiDaTonTai)
            {
                MessageBox.Show(
                    "Mã loại moóc đã tồn tại.",
                    "Dữ liệu bị trùng",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtMaLoai.Focus();
                txtMaLoai.SelectAll();

                return false;
            }

            return true;
        }

        /// <summary>
        /// Lấy dữ liệu từ các control trên Form.
        /// </summary>
        private LoaiMoocInput LayDuLieu()
        {
            return new LoaiMoocInput
            {
                MaLoai = txtMaLoai.Text.Trim(),
                TenLoai = txtTenLoai.Text.Trim(),

                MoTa = string.IsNullOrWhiteSpace(txtMoTa.Text)
                    ? null
                    : txtMoTa.Text.Trim()
            };
        }

        /// <summary>
        /// Lưu dữ liệu thêm mới hoặc cập nhật.
        /// </summary>
        private void btnLuu_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                if (!KiemTraDuLieu())
                {
                    return;
                }

                LoaiMoocInput input = LayDuLieu();

                if (_loaiMoocId == 0)
                {
                    _repository.Add(input);

                    MessageBox.Show(
                        "Thêm loại moóc thành công.",
                        "Thành công",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    _repository.Update(
                        _loaiMoocId,
                        input);

                    MessageBox.Show(
                        "Cập nhật loại moóc thành công.",
                        "Thành công",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }

                // Báo cho Form danh sách biết dữ liệu đã thay đổi
                DialogResult = DialogResult.OK;

                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Không thể lưu loại moóc.\n\n{ex.Message}",
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Đóng Form mà không lưu.
        /// </summary>
        private void btnHuy_Click(
            object sender,
            EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
