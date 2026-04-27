namespace QuanLyVatLieuXayDung.Forms
{
    partial class frmVatLieu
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
            groupBox2 = new GroupBox();
            dgvVatLieu = new DataGridView();
            ID = new DataGridViewTextBoxColumn();
            TenLoai = new DataGridViewTextBoxColumn();
            TenNhaCungCap = new DataGridViewTextBoxColumn();
            TenVatLieu = new DataGridViewTextBoxColumn();
            SoLuong = new DataGridViewTextBoxColumn();
            DonViTinh = new DataGridViewTextBoxColumn();
            DonGia = new DataGridViewTextBoxColumn();
            HinhAnh = new DataGridViewImageColumn();
            btnDoiAnh = new Button();
            picHinhAnh = new PictureBox();
            btnXuat = new Button();
            btnNhap = new Button();
            btnThoat = new Button();
            btnHuyBo = new Button();
            btnXoa = new Button();
            btnLuu = new Button();
            btnSua = new Button();
            btnThem = new Button();
            numDonGia = new NumericUpDown();
            numSoLuong = new NumericUpDown();
            label4 = new Label();
            cboNhaCungCap = new ComboBox();
            cboLoaiVatLieu = new ComboBox();
            cboDonViTinh = new ComboBox();
            label6 = new Label();
            label5 = new Label();
            txtTenVatLieu = new TextBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            groupBox1 = new GroupBox();
            btnTaiAnh = new Button();
            groupBox3 = new GroupBox();
            btnLoc = new Button();
            radLonHon100 = new RadioButton();
            radNhoHon100 = new RadioButton();
            label10 = new Label();
            txtLocDonGia = new TextBox();
            label9 = new Label();
            cboLocNhaCungCap = new ComboBox();
            label8 = new Label();
            cboLocLoaiVatLieu = new ComboBox();
            label7 = new Label();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVatLieu).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picHinhAnh).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numDonGia).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numSoLuong).BeginInit();
            groupBox1.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox2
            // 
            groupBox2.BackColor = Color.Transparent;
            groupBox2.Controls.Add(dgvVatLieu);
            groupBox2.Location = new Point(12, 201);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1501, 429);
            groupBox2.TabIndex = 4;
            groupBox2.TabStop = false;
            groupBox2.Text = "Danh sách vật liệu:";
            // 
            // dgvVatLieu
            // 
            dgvVatLieu.AllowUserToAddRows = false;
            dgvVatLieu.AllowUserToDeleteRows = false;
            dgvVatLieu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvVatLieu.BackgroundColor = Color.White;
            dgvVatLieu.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvVatLieu.Columns.AddRange(new DataGridViewColumn[] { ID, TenLoai, TenNhaCungCap, TenVatLieu, SoLuong, DonViTinh, DonGia, HinhAnh });
            dgvVatLieu.Dock = DockStyle.Fill;
            dgvVatLieu.Location = new Point(3, 19);
            dgvVatLieu.MultiSelect = false;
            dgvVatLieu.Name = "dgvVatLieu";
            dgvVatLieu.Size = new Size(1495, 407);
            dgvVatLieu.TabIndex = 0;
            dgvVatLieu.CellFormatting += dgvVatLieu_CellFormatting;
            // 
            // ID
            // 
            ID.DataPropertyName = "ID";
            ID.HeaderText = "ID";
            ID.Name = "ID";
            ID.Resizable = DataGridViewTriState.True;
            // 
            // TenLoai
            // 
            TenLoai.DataPropertyName = "TenLoai";
            TenLoai.HeaderText = "Loại vật liệu";
            TenLoai.Name = "TenLoai";
            // 
            // TenNhaCungCap
            // 
            TenNhaCungCap.DataPropertyName = "TenNhaCungCap";
            TenNhaCungCap.HeaderText = "Nhà cung cấp";
            TenNhaCungCap.Name = "TenNhaCungCap";
            // 
            // TenVatLieu
            // 
            TenVatLieu.DataPropertyName = "TenVatLieu";
            TenVatLieu.HeaderText = "Tên vật liệu";
            TenVatLieu.Name = "TenVatLieu";
            // 
            // SoLuong
            // 
            SoLuong.DataPropertyName = "SoLuong";
            SoLuong.HeaderText = "Số lượng";
            SoLuong.Name = "SoLuong";
            // 
            // DonViTinh
            // 
            DonViTinh.DataPropertyName = "DonViTinh";
            DonViTinh.HeaderText = "Đơn vị";
            DonViTinh.Name = "DonViTinh";
            // 
            // DonGia
            // 
            DonGia.DataPropertyName = "DonGia";
            DonGia.HeaderText = "Đơn giá";
            DonGia.Name = "DonGia";
            // 
            // HinhAnh
            // 
            HinhAnh.DataPropertyName = "HinhAnh";
            HinhAnh.HeaderText = "Hình ảnh";
            HinhAnh.Name = "HinhAnh";
            HinhAnh.Resizable = DataGridViewTriState.True;
            HinhAnh.SortMode = DataGridViewColumnSortMode.Automatic;
            // 
            // btnDoiAnh
            // 
            btnDoiAnh.Location = new Point(852, 27);
            btnDoiAnh.Name = "btnDoiAnh";
            btnDoiAnh.Size = new Size(88, 27);
            btnDoiAnh.TabIndex = 37;
            btnDoiAnh.Text = "Đổi ảnh";
            btnDoiAnh.UseVisualStyleBackColor = true;
            btnDoiAnh.Click += btnDoiAnh_Click;
            // 
            // picHinhAnh
            // 
            picHinhAnh.Location = new Point(725, 17);
            picHinhAnh.Name = "picHinhAnh";
            picHinhAnh.Size = new Size(100, 116);
            picHinhAnh.SizeMode = PictureBoxSizeMode.StretchImage;
            picHinhAnh.TabIndex = 36;
            picHinhAnh.TabStop = false;
            // 
            // btnXuat
            // 
            btnXuat.Location = new Point(852, 145);
            btnXuat.Name = "btnXuat";
            btnXuat.Size = new Size(88, 27);
            btnXuat.TabIndex = 35;
            btnXuat.Text = "Xuất.....";
            btnXuat.UseVisualStyleBackColor = true;
            btnXuat.Click += btnXuat_Click;
            // 
            // btnNhap
            // 
            btnNhap.Location = new Point(731, 145);
            btnNhap.Name = "btnNhap";
            btnNhap.Size = new Size(88, 27);
            btnNhap.TabIndex = 34;
            btnNhap.Text = "Nhập...";
            btnNhap.UseVisualStyleBackColor = true;
            btnNhap.Click += btnNhap_Click;
            // 
            // btnThoat
            // 
            btnThoat.Location = new Point(610, 145);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(88, 27);
            btnThoat.TabIndex = 32;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            // 
            // btnHuyBo
            // 
            btnHuyBo.Location = new Point(495, 145);
            btnHuyBo.Name = "btnHuyBo";
            btnHuyBo.Size = new Size(88, 27);
            btnHuyBo.TabIndex = 31;
            btnHuyBo.Text = "Hủy Bỏ";
            btnHuyBo.UseVisualStyleBackColor = true;
            btnHuyBo.Click += btnHuyBo_Click;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(380, 145);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(88, 27);
            btnXoa.TabIndex = 30;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnLuu
            // 
            btnLuu.Location = new Point(265, 145);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(88, 27);
            btnLuu.TabIndex = 29;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(150, 145);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(88, 27);
            btnSua.TabIndex = 28;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(35, 145);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(88, 27);
            btnThem.TabIndex = 27;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // numDonGia
            // 
            numDonGia.Location = new Point(479, 104);
            numDonGia.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            numDonGia.Name = "numDonGia";
            numDonGia.Size = new Size(197, 23);
            numDonGia.TabIndex = 25;
            numDonGia.ThousandsSeparator = true;
            // 
            // numSoLuong
            // 
            numSoLuong.Location = new Point(479, 23);
            numSoLuong.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numSoLuong.Name = "numSoLuong";
            numSoLuong.Size = new Size(197, 23);
            numSoLuong.TabIndex = 24;
            numSoLuong.ThousandsSeparator = true;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(416, 27);
            label4.Name = "label4";
            label4.Size = new Size(57, 15);
            label4.TabIndex = 23;
            label4.Text = "Số lượng:";
            // 
            // cboNhaCungCap
            // 
            cboNhaCungCap.FormattingEnabled = true;
            cboNhaCungCap.Location = new Point(118, 63);
            cboNhaCungCap.Name = "cboNhaCungCap";
            cboNhaCungCap.Size = new Size(230, 23);
            cboNhaCungCap.TabIndex = 22;
            // 
            // cboLoaiVatLieu
            // 
            cboLoaiVatLieu.FormattingEnabled = true;
            cboLoaiVatLieu.Location = new Point(118, 23);
            cboLoaiVatLieu.Name = "cboLoaiVatLieu";
            cboLoaiVatLieu.Size = new Size(230, 23);
            cboLoaiVatLieu.TabIndex = 21;
            // 
            // cboDonViTinh
            // 
            cboDonViTinh.FormattingEnabled = true;
            cboDonViTinh.Items.AddRange(new object[] { "Tấn", "Cây", "Thùng", "Viên", "Cái", "Bao", "M" });
            cboDonViTinh.Location = new Point(479, 63);
            cboDonViTinh.Name = "cboDonViTinh";
            cboDonViTinh.Size = new Size(197, 23);
            cboDonViTinh.TabIndex = 26;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(421, 108);
            label6.Name = "label6";
            label6.Size = new Size(52, 15);
            label6.TabIndex = 10;
            label6.Text = "Đơn Giá:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(405, 67);
            label5.Name = "label5";
            label5.Size = new Size(68, 15);
            label5.TabIndex = 9;
            label5.Text = "Đơn vị tính:";
            // 
            // txtTenVatLieu
            // 
            txtTenVatLieu.Location = new Point(118, 104);
            txtTenVatLieu.Name = "txtTenVatLieu";
            txtTenVatLieu.Size = new Size(230, 23);
            txtTenVatLieu.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(43, 108);
            label3.Name = "label3";
            label3.Size = new Size(69, 15);
            label3.TabIndex = 2;
            label3.Text = "Tên vật liệu:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(15, 67);
            label2.Name = "label2";
            label2.Size = new Size(97, 15);
            label2.TabIndex = 1;
            label2.Text = "Nhà cung cấp(*):";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(26, 27);
            label1.Name = "label1";
            label1.Size = new Size(86, 15);
            label1.TabIndex = 0;
            label1.Text = "Loại vật liệu(*):";
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.Transparent;
            groupBox1.Controls.Add(btnTaiAnh);
            groupBox1.Controls.Add(btnDoiAnh);
            groupBox1.Controls.Add(picHinhAnh);
            groupBox1.Controls.Add(btnXuat);
            groupBox1.Controls.Add(btnNhap);
            groupBox1.Controls.Add(btnThoat);
            groupBox1.Controls.Add(btnHuyBo);
            groupBox1.Controls.Add(btnXoa);
            groupBox1.Controls.Add(btnLuu);
            groupBox1.Controls.Add(btnSua);
            groupBox1.Controls.Add(btnThem);
            groupBox1.Controls.Add(cboDonViTinh);
            groupBox1.Controls.Add(numDonGia);
            groupBox1.Controls.Add(numSoLuong);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(cboNhaCungCap);
            groupBox1.Controls.Add(cboLoaiVatLieu);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(txtTenVatLieu);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(975, 183);
            groupBox1.TabIndex = 3;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin nhân viên:";
            // 
            // btnTaiAnh
            // 
            btnTaiAnh.Location = new Point(852, 88);
            btnTaiAnh.Name = "btnTaiAnh";
            btnTaiAnh.Size = new Size(88, 27);
            btnTaiAnh.TabIndex = 39;
            btnTaiAnh.Text = "Tải ảnh";
            btnTaiAnh.UseVisualStyleBackColor = true;
            btnTaiAnh.Click += btnTaiAnh_Click;
            // 
            // groupBox3
            // 
            groupBox3.BackColor = Color.Transparent;
            groupBox3.Controls.Add(btnLoc);
            groupBox3.Controls.Add(radLonHon100);
            groupBox3.Controls.Add(radNhoHon100);
            groupBox3.Controls.Add(label10);
            groupBox3.Controls.Add(txtLocDonGia);
            groupBox3.Controls.Add(label9);
            groupBox3.Controls.Add(cboLocNhaCungCap);
            groupBox3.Controls.Add(label8);
            groupBox3.Controls.Add(cboLocLoaiVatLieu);
            groupBox3.Controls.Add(label7);
            groupBox3.Location = new Point(993, 12);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(517, 183);
            groupBox3.TabIndex = 5;
            groupBox3.TabStop = false;
            groupBox3.Text = "Lọc vật liệu:";
            // 
            // btnLoc
            // 
            btnLoc.Location = new Point(426, 63);
            btnLoc.Name = "btnLoc";
            btnLoc.Size = new Size(75, 23);
            btnLoc.TabIndex = 9;
            btnLoc.Text = "Lọc";
            btnLoc.UseVisualStyleBackColor = true;
            btnLoc.Click += btnLoc_Click;
            // 
            // radLonHon100
            // 
            radLonHon100.AutoSize = true;
            radLonHon100.Location = new Point(350, 153);
            radLonHon100.Name = "radLonHon100";
            radLonHon100.Size = new Size(54, 19);
            radLonHon100.TabIndex = 8;
            radLonHon100.TabStop = true;
            radLonHon100.Text = "> 100";
            radLonHon100.UseVisualStyleBackColor = true;
            // 
            // radNhoHon100
            // 
            radNhoHon100.AutoSize = true;
            radNhoHon100.Location = new Point(250, 153);
            radNhoHon100.Name = "radNhoHon100";
            radNhoHon100.Size = new Size(54, 19);
            radNhoHon100.TabIndex = 7;
            radNhoHon100.TabStop = true;
            radNhoHon100.Text = "< 100";
            radNhoHon100.UseVisualStyleBackColor = true;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(242, 123);
            label10.Name = "label10";
            label10.Size = new Size(86, 15);
            label10.TabIndex = 6;
            label10.Text = "chọn số lượng:";
            // 
            // txtLocDonGia
            // 
            txtLocDonGia.Location = new Point(22, 151);
            txtLocDonGia.Name = "txtLocDonGia";
            txtLocDonGia.Size = new Size(196, 23);
            txtLocDonGia.TabIndex = 5;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(22, 123);
            label9.Name = "label9";
            label9.Size = new Size(85, 15);
            label9.TabIndex = 4;
            label9.Text = " Nhập đơn giá:";
            // 
            // cboLocNhaCungCap
            // 
            cboLocNhaCungCap.FormattingEnabled = true;
            cboLocNhaCungCap.Location = new Point(232, 63);
            cboLocNhaCungCap.Name = "cboLocNhaCungCap";
            cboLocNhaCungCap.Size = new Size(172, 23);
            cboLocNhaCungCap.TabIndex = 3;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(232, 38);
            label8.Name = "label8";
            label8.Size = new Size(117, 15);
            label8.TabIndex = 2;
            label8.Text = " Chon nhà cung cấp:";
            // 
            // cboLocLoaiVatLieu
            // 
            cboLocLoaiVatLieu.FormattingEnabled = true;
            cboLocLoaiVatLieu.Location = new Point(22, 63);
            cboLocLoaiVatLieu.Name = "cboLocLoaiVatLieu";
            cboLocLoaiVatLieu.Size = new Size(196, 23);
            cboLocLoaiVatLieu.TabIndex = 1;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(22, 38);
            label7.Name = "label7";
            label7.Size = new Size(105, 15);
            label7.TabIndex = 0;
            label7.Text = " Chon loại vật liệu:";
            // 
            // frmVatLieu
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.Nền1;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1525, 642);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "frmVatLieu";
            Text = "frmVatLieu";
            WindowState = FormWindowState.Maximized;
            Load += frmVatLieu_Load;
            KeyDown += frmVatLieu_KeyDown;
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvVatLieu).EndInit();
            ((System.ComponentModel.ISupportInitialize)picHinhAnh).EndInit();
            ((System.ComponentModel.ISupportInitialize)numDonGia).EndInit();
            ((System.ComponentModel.ISupportInitialize)numSoLuong).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox2;
        private DataGridView dgvVatLieu;
        private DataGridViewTextBoxColumn ID;
        private DataGridViewTextBoxColumn TenLoai;
        private DataGridViewTextBoxColumn TenNhaCungCap;
        private DataGridViewTextBoxColumn TenVatLieu;
        private DataGridViewTextBoxColumn SoLuong;
        private DataGridViewTextBoxColumn DonViTinh;
        private DataGridViewTextBoxColumn DonGia;
        private DataGridViewImageColumn HinhAnh;
        private Button btnDoiAnh;
        private PictureBox picHinhAnh;
        private Button btnXuat;
        private Button btnNhap;
        private Button btnThoat;
        private Button btnHuyBo;
        private Button btnXoa;
        private Button btnLuu;
        private Button btnSua;
        private Button btnThem;
        private NumericUpDown numDonGia;
        private NumericUpDown numSoLuong;
        private Label label4;
        private ComboBox cboNhaCungCap;
        private ComboBox cboLoaiVatLieu;
        private ComboBox cboDonViTinh;
        private Label label6;
        private Label label5;
        private TextBox txtTenVatLieu;
        private Label label3;
        private Label label2;
        private Label label1;
        private GroupBox groupBox1;
        private Button btnTaiAnh;
        private GroupBox groupBox3;
        private Label label9;
        private ComboBox cboLocNhaCungCap;
        private Label label8;
        private ComboBox cboLocLoaiVatLieu;
        private Label label7;
        private TextBox txtLocDonGia;
        private RadioButton radLonHon100;
        private RadioButton radNhoHon100;
        private Label label10;
        private Button btnLoc;
    }
}