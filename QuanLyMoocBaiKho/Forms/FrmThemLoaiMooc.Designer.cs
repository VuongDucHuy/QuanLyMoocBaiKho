namespace QuanLyMoocBaiKho.Forms
{
    partial class FrmThemLoaiMooc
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
            lblMaLoai = new Label();
            txtMaLoai = new TextBox();
            lblTenLoai = new Label();
            txtTenLoai = new TextBox();
            lblMoTa = new Label();
            txtMoTa = new TextBox();
            btnLuu = new Button();
            btnHuy = new Button();
            SuspendLayout();
            // 
            // lblTieuDe
            // 
            lblTieuDe.AutoSize = true;
            lblTieuDe.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTieuDe.Location = new Point(301, 9);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(187, 28);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "THÊM LOẠI MOÓC";
            // 
            // lblMaLoai
            // 
            lblMaLoai.AutoSize = true;
            lblMaLoai.Location = new Point(12, 29);
            lblMaLoai.Name = "lblMaLoai";
            lblMaLoai.Size = new Size(59, 20);
            lblMaLoai.TabIndex = 1;
            lblMaLoai.Text = "Mã loại";
            // 
            // txtMaLoai
            // 
            txtMaLoai.Location = new Point(142, 9);
            txtMaLoai.Name = "txtMaLoai";
            txtMaLoai.Size = new Size(125, 27);
            txtMaLoai.TabIndex = 2;
            // 
            // lblTenLoai
            // 
            lblTenLoai.AutoSize = true;
            lblTenLoai.Location = new Point(12, 59);
            lblTenLoai.Name = "lblTenLoai";
            lblTenLoai.Size = new Size(103, 20);
            lblTenLoai.TabIndex = 3;
            lblTenLoai.Text = "Tên loại moóc";
            // 
            // txtTenLoai
            // 
            txtTenLoai.Location = new Point(142, 49);
            txtTenLoai.Name = "txtTenLoai";
            txtTenLoai.Size = new Size(125, 27);
            txtTenLoai.TabIndex = 4;
            // 
            // lblMoTa
            // 
            lblMoTa.AutoSize = true;
            lblMoTa.Location = new Point(12, 95);
            lblMoTa.Name = "lblMoTa";
            lblMoTa.Size = new Size(48, 20);
            lblMoTa.TabIndex = 5;
            lblMoTa.Text = "Mô tả";
            // 
            // txtMoTa
            // 
            txtMoTa.Location = new Point(142, 92);
            txtMoTa.Multiline = true;
            txtMoTa.Name = "txtMoTa";
            txtMoTa.ScrollBars = ScrollBars.Vertical;
            txtMoTa.Size = new Size(125, 27);
            txtMoTa.TabIndex = 6;
            // 
            // btnLuu
            // 
            btnLuu.Location = new Point(388, 50);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(94, 29);
            btnLuu.TabIndex = 7;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnHuy
            // 
            btnHuy.Location = new Point(388, 109);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(94, 29);
            btnHuy.TabIndex = 8;
            btnHuy.Text = "Hủy";
            btnHuy.UseVisualStyleBackColor = true;
            btnHuy.Click += btnHuy_Click;
            // 
            // FrmThemLoaiMooc
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnHuy);
            Controls.Add(btnLuu);
            Controls.Add(txtMoTa);
            Controls.Add(lblMoTa);
            Controls.Add(txtTenLoai);
            Controls.Add(lblTenLoai);
            Controls.Add(txtMaLoai);
            Controls.Add(lblMaLoai);
            Controls.Add(lblTieuDe);
            Name = "FrmThemLoaiMooc";
            Text = "FrmThemLoaiMooc";
            Load += FrmThemLoaiMooc_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTieuDe;
        private Label lblMaLoai;
        private TextBox txtMaLoai;
        private Label lblTenLoai;
        private TextBox txtTenLoai;
        private Label lblMoTa;
        private TextBox txtMoTa;
        private Button btnLuu;
        private Button btnHuy;
    }
}