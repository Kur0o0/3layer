namespace QuanLiSinhVien.UI
{
    partial class Form1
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
            lblHoTen = new Label();
            lblDiem = new Label();
            txtHoTen = new TextBox();
            txtDiem = new TextBox();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnTaiLai = new Button();
            btnLocDat = new Button();
            dgvSinhVien = new DataGridView();
            lblTrangThai = new Label();
            lblLop = new Label();
            cboLop = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).BeginInit();
            SuspendLayout();
            // 
            // lblHoTen
            // 
            lblHoTen.AutoSize = true;
            lblHoTen.Location = new Point(123, 96);
            lblHoTen.Margin = new Padding(5, 0, 5, 0);
            lblHoTen.Name = "lblHoTen";
            lblHoTen.Size = new Size(95, 32);
            lblHoTen.TabIndex = 0;
            lblHoTen.Text = "Họ Tên:";
            // 
            // lblDiem
            // 
            lblDiem.AutoSize = true;
            lblDiem.Location = new Point(818, 103);
            lblDiem.Margin = new Padding(5, 0, 5, 0);
            lblDiem.Name = "lblDiem";
            lblDiem.Size = new Size(76, 32);
            lblDiem.TabIndex = 1;
            lblDiem.Text = "Điểm:";
            // 
            // txtHoTen
            // 
            txtHoTen.Location = new Point(248, 96);
            txtHoTen.Margin = new Padding(5);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(201, 39);
            txtHoTen.TabIndex = 2;
            // 
            // txtDiem
            // 
            txtDiem.Location = new Point(918, 100);
            txtDiem.Margin = new Padding(5);
            txtDiem.Name = "txtDiem";
            txtDiem.Size = new Size(201, 39);
            txtDiem.TabIndex = 3;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(99, 185);
            btnThem.Margin = new Padding(5);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(153, 46);
            btnThem.TabIndex = 4;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(332, 185);
            btnSua.Margin = new Padding(5);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(153, 46);
            btnSua.TabIndex = 5;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(586, 185);
            btnXoa.Margin = new Padding(5);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(153, 46);
            btnXoa.TabIndex = 6;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            // 
            // btnTaiLai
            // 
            btnTaiLai.Location = new Point(799, 185);
            btnTaiLai.Margin = new Padding(5);
            btnTaiLai.Name = "btnTaiLai";
            btnTaiLai.Size = new Size(226, 46);
            btnTaiLai.TabIndex = 7;
            btnTaiLai.Text = "Tải lại danh sách";
            btnTaiLai.UseVisualStyleBackColor = true;
            // 
            // btnLocDat
            // 
            btnLocDat.Location = new Point(1098, 185);
            btnLocDat.Margin = new Padding(5);
            btnLocDat.Name = "btnLocDat";
            btnLocDat.Size = new Size(257, 46);
            btnLocDat.TabIndex = 8;
            btnLocDat.Text = "Loc SV dat (LINQ)";
            btnLocDat.UseVisualStyleBackColor = true;
            // 
            // dgvSinhVien
            // 
            dgvSinhVien.BackgroundColor = SystemColors.ButtonHighlight;
            dgvSinhVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSinhVien.Location = new Point(99, 330);
            dgvSinhVien.Margin = new Padding(5);
            dgvSinhVien.Name = "dgvSinhVien";
            dgvSinhVien.RowHeadersWidth = 51;
            dgvSinhVien.Size = new Size(1256, 301);
            dgvSinhVien.TabIndex = 9;
            // 
            // lblTrangThai
            // 
            lblTrangThai.AutoSize = true;
            lblTrangThai.Location = new Point(99, 662);
            lblTrangThai.Margin = new Padding(5, 0, 5, 0);
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(110, 32);
            lblTrangThai.TabIndex = 10;
            lblTrangThai.Text = "Sẵn sàng";
            // 
            // lblLop
            // 
            lblLop.AutoSize = true;
            lblLop.Location = new Point(110, 260);
            lblLop.Name = "lblLop";
            lblLop.Size = new Size(58, 32);
            lblLop.TabIndex = 11;
            lblLop.Text = "Lớp:";
            // 
            // cboLop
            // 
            cboLop.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLop.FormattingEnabled = true;
            cboLop.Location = new Point(174, 260);
            cboLop.Name = "cboLop";
            cboLop.Size = new Size(242, 40);
            cboLop.TabIndex = 12;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1467, 720);
            Controls.Add(cboLop);
            Controls.Add(lblLop);
            Controls.Add(lblTrangThai);
            Controls.Add(dgvSinhVien);
            Controls.Add(btnLocDat);
            Controls.Add(btnTaiLai);
            Controls.Add(btnXoa);
            Controls.Add(btnSua);
            Controls.Add(btnThem);
            Controls.Add(txtDiem);
            Controls.Add(txtHoTen);
            Controls.Add(lblDiem);
            Controls.Add(lblHoTen);
            Margin = new Padding(5);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblHoTen;
        private Label lblDiem;
        private TextBox txtHoTen;
        private TextBox txtDiem;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnTaiLai;
        private Button btnLocDat;
        private DataGridView dgvSinhVien;
        private Label lblTrangThai;
        private Label lblLop;
        private ComboBox cboLop;
    }
}
