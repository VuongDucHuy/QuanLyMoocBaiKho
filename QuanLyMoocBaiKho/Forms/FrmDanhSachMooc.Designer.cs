namespace QuanLyMoocBaiKho
{
    partial class FrmDanhSachMooc
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTieuDe = new Label();
            btnKiemTraKetNoi = new Button();
            lblTrangThai = new Label();
            txtTuKhoa = new TextBox();
            btnTimKiem = new Button();
            btnLamMoi = new Button();
            btnNgungSuDung = new Button();
            btnSua = new Button();
            btnThem = new Button();
            dgvDanhSachMooc = new DataGridView();
            cboLocLoaiMooc = new ComboBox();
            label1 = new Label();
            cboLocTrangThai = new ComboBox();
            label2 = new Label();
            btnLoc = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvDanhSachMooc).BeginInit();
            SuspendLayout();
            // 
            // lblTieuDe
            // 
            lblTieuDe.AutoSize = true;
            lblTieuDe.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTieuDe.Location = new Point(191, 25);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(431, 46);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "QUẢN LÝ MOÓC BÃI KHO";
            // 
            // btnKiemTraKetNoi
            // 
            btnKiemTraKetNoi.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnKiemTraKetNoi.Location = new Point(12, 351);
            btnKiemTraKetNoi.Name = "btnKiemTraKetNoi";
            btnKiemTraKetNoi.Size = new Size(180, 40);
            btnKiemTraKetNoi.TabIndex = 1;
            btnKiemTraKetNoi.Text = "Kiểm tra kết nối";
            btnKiemTraKetNoi.UseVisualStyleBackColor = true;
            btnKiemTraKetNoi.Click += btnKiemTraKetNoi_Click;
            // 
            // lblTrangThai
            // 
            lblTrangThai.AutoSize = true;
            lblTrangThai.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTrangThai.Location = new Point(35, 394);
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(132, 28);
            lblTrangThai.TabIndex = 2;
            lblTrangThai.Text = "Chưa kết nối";
            // 
            // txtTuKhoa
            // 
            txtTuKhoa.Location = new Point(352, 87);
            txtTuKhoa.Name = "txtTuKhoa";
            txtTuKhoa.PlaceholderText = "Nhập mã moóc, số khung hoặc biển số";
            txtTuKhoa.Size = new Size(305, 27);
            txtTuKhoa.TabIndex = 3;
            // 
            // btnTimKiem
            // 
            btnTimKiem.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnTimKiem.Location = new Point(674, 87);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(114, 27);
            btnTimKiem.TabIndex = 4;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.UseVisualStyleBackColor = true;
            btnTimKiem.Click += btnTimKiem_Click;
            // 
            // btnLamMoi
            // 
            btnLamMoi.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLamMoi.Location = new Point(477, 354);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(112, 47);
            btnLamMoi.TabIndex = 5;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = true;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // btnNgungSuDung
            // 
            btnNgungSuDung.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNgungSuDung.Location = new Point(595, 354);
            btnNgungSuDung.Name = "btnNgungSuDung";
            btnNgungSuDung.Size = new Size(182, 47);
            btnNgungSuDung.TabIndex = 6;
            btnNgungSuDung.Text = "Ngừng sử dụng";
            btnNgungSuDung.UseVisualStyleBackColor = true;
            btnNgungSuDung.Click += btnNgungSuDung_Click;
            // 
            // btnSua
            // 
            btnSua.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSua.Location = new Point(352, 354);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(119, 44);
            btnSua.TabIndex = 7;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnThem
            // 
            btnThem.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnThem.Location = new Point(225, 351);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(121, 47);
            btnThem.TabIndex = 8;
            btnThem.Text = "Thêm moóc";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // dgvDanhSachMooc
            // 
            dgvDanhSachMooc.AllowUserToAddRows = false;
            dgvDanhSachMooc.AllowUserToDeleteRows = false;
            dgvDanhSachMooc.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvDanhSachMooc.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDanhSachMooc.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDanhSachMooc.Location = new Point(12, 138);
            dgvDanhSachMooc.MultiSelect = false;
            dgvDanhSachMooc.Name = "dgvDanhSachMooc";
            dgvDanhSachMooc.ReadOnly = true;
            dgvDanhSachMooc.RowHeadersVisible = false;
            dgvDanhSachMooc.RowHeadersWidth = 51;
            dgvDanhSachMooc.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDanhSachMooc.Size = new Size(669, 188);
            dgvDanhSachMooc.TabIndex = 9;
            // 
            // cboLocLoaiMooc
            // 
            cboLocLoaiMooc.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLocLoaiMooc.FormattingEnabled = true;
            cboLocLoaiMooc.Location = new Point(12, 40);
            cboLocLoaiMooc.Name = "cboLocLoaiMooc";
            cboLocLoaiMooc.Size = new Size(151, 28);
            cboLocLoaiMooc.TabIndex = 10;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(104, 28);
            label1.TabIndex = 11;
            label1.Text = "Loại moóc";
            // 
            // cboLocTrangThai
            // 
            cboLocTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLocTrangThai.FormattingEnabled = true;
            cboLocTrangThai.Location = new Point(12, 104);
            cboLocTrangThai.Name = "cboLocTrangThai";
            cboLocTrangThai.Size = new Size(151, 28);
            cboLocTrangThai.TabIndex = 12;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.Location = new Point(10, 73);
            label2.Name = "label2";
            label2.Size = new Size(106, 28);
            label2.TabIndex = 13;
            label2.Text = "Trạng thái";
            // 
            // btnLoc
            // 
            btnLoc.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLoc.Location = new Point(182, 74);
            btnLoc.Name = "btnLoc";
            btnLoc.Size = new Size(68, 40);
            btnLoc.TabIndex = 14;
            btnLoc.Text = "Lọc";
            btnLoc.UseVisualStyleBackColor = true;
            btnLoc.Click += btnLoc_Click;
            // 
            // FrmDanhSachMooc
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnLoc);
            Controls.Add(label2);
            Controls.Add(cboLocTrangThai);
            Controls.Add(label1);
            Controls.Add(cboLocLoaiMooc);
            Controls.Add(dgvDanhSachMooc);
            Controls.Add(btnThem);
            Controls.Add(btnSua);
            Controls.Add(btnNgungSuDung);
            Controls.Add(btnLamMoi);
            Controls.Add(btnTimKiem);
            Controls.Add(txtTuKhoa);
            Controls.Add(lblTrangThai);
            Controls.Add(btnKiemTraKetNoi);
            Controls.Add(lblTieuDe);
            Name = "FrmDanhSachMooc";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý moóc bãi kho";
            WindowState = FormWindowState.Maximized;
            Load += FrmDanhSachMooc_Load;
            ((System.ComponentModel.ISupportInitialize)dgvDanhSachMooc).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTieuDe;
        private Button btnKiemTraKetNoi;
        private Label lblTrangThai;
        private TextBox txtTuKhoa;
        private Button btnTimKiem;
        private Button btnLamMoi;
        private Button btnNgungSuDung;
        private Button btnSua;
        private Button btnThem;
        private DataGridView dgvDanhSachMooc;
        private ComboBox cboLocLoaiMooc;
        private Label label1;
        private ComboBox cboLocTrangThai;
        private Label label2;
        private Button btnLoc;
    }
}
