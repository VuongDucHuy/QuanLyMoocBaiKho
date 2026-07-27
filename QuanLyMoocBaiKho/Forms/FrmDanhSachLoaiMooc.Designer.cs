namespace QuanLyMoocBaiKho.Forms
{
    partial class FrmDanhSachLoaiMooc
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTieuDe = new Label();
            label2 = new Label();
            txtTuKhoa = new TextBox();
            btnTimKiem = new Button();
            btnThem = new Button();
            btnSua = new Button();
            btnNgungSuDung = new Button();
            btnKichHoatLai = new Button();
            btnTaiLai = new Button();
            dgvLoaiMooc = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvLoaiMooc).BeginInit();
            SuspendLayout();
            // 
            // lblTieuDe
            // 
            lblTieuDe.AutoSize = true;
            lblTieuDe.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTieuDe.Location = new Point(87, 9);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(227, 25);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "DANH SÁCH LOẠI MOÓC";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(51, 69);
            label2.Name = "label2";
            label2.Size = new Size(0, 20);
            label2.TabIndex = 1;
            // 
            // txtTuKhoa
            // 
            txtTuKhoa.Location = new Point(267, 37);
            txtTuKhoa.Name = "txtTuKhoa";
            txtTuKhoa.Size = new Size(125, 27);
            txtTuKhoa.TabIndex = 2;
            // 
            // btnTimKiem
            // 
            btnTimKiem.Location = new Point(110, 85);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(94, 29);
            btnTimKiem.TabIndex = 3;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.UseVisualStyleBackColor = true;
            btnTimKiem.Click += btnTimKiem_Click;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(110, 120);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(94, 29);
            btnThem.TabIndex = 4;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(110, 155);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(94, 29);
            btnSua.TabIndex = 5;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnNgungSuDung
            // 
            btnNgungSuDung.Location = new Point(110, 190);
            btnNgungSuDung.Name = "btnNgungSuDung";
            btnNgungSuDung.Size = new Size(123, 29);
            btnNgungSuDung.TabIndex = 6;
            btnNgungSuDung.Text = "Ngừng sử dụng";
            btnNgungSuDung.UseVisualStyleBackColor = true;
            btnNgungSuDung.Click += btnNgungSuDung_Click;
            // 
            // btnKichHoatLai
            // 
            btnKichHoatLai.Location = new Point(110, 225);
            btnKichHoatLai.Name = "btnKichHoatLai";
            btnKichHoatLai.Size = new Size(123, 29);
            btnKichHoatLai.TabIndex = 7;
            btnKichHoatLai.Text = "Kích hoạt lại";
            btnKichHoatLai.UseVisualStyleBackColor = true;
            btnKichHoatLai.Click += btnKichHoatLai_Click;
            // 
            // btnTaiLai
            // 
            btnTaiLai.Location = new Point(110, 260);
            btnTaiLai.Name = "btnTaiLai";
            btnTaiLai.Size = new Size(94, 29);
            btnTaiLai.TabIndex = 8;
            btnTaiLai.Text = "Tải lại";
            btnTaiLai.UseVisualStyleBackColor = true;
            btnTaiLai.Click += btnTaiLai_Click;
            // 
            // dgvLoaiMooc
            // 
            dgvLoaiMooc.AllowUserToAddRows = false;
            dgvLoaiMooc.AllowUserToDeleteRows = false;
            dgvLoaiMooc.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLoaiMooc.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLoaiMooc.Location = new Point(333, 110);
            dgvLoaiMooc.MultiSelect = false;
            dgvLoaiMooc.Name = "dgvLoaiMooc";
            dgvLoaiMooc.ReadOnly = true;
            dgvLoaiMooc.RowHeadersWidth = 51;
            dgvLoaiMooc.SelectionMode = DataGridViewSelectionMode.FullColumnSelect;
            dgvLoaiMooc.Size = new Size(300, 188);
            dgvLoaiMooc.TabIndex = 9;
            // 
            // FrmDanhSachLoaiMooc
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvLoaiMooc);
            Controls.Add(btnTaiLai);
            Controls.Add(btnKichHoatLai);
            Controls.Add(btnNgungSuDung);
            Controls.Add(btnSua);
            Controls.Add(btnThem);
            Controls.Add(btnTimKiem);
            Controls.Add(txtTuKhoa);
            Controls.Add(label2);
            Controls.Add(lblTieuDe);
            Name = "FrmDanhSachLoaiMooc";
            Text = "FrmDanhSachLoaiMooc";
            Load += FrmDanhSachLoaiMooc_Load;
            ((System.ComponentModel.ISupportInitialize)dgvLoaiMooc).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTieuDe;
        private Label label2;
        private TextBox txtTuKhoa;
        private Button btnTimKiem;
        private Button btnThem;
        private Button btnSua;
        private Button btnNgungSuDung;
        private Button btnKichHoatLai;
        private Button btnTaiLai;
        private DataGridView dgvLoaiMooc;
    }
}