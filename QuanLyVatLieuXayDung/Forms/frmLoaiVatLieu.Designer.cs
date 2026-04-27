namespace QuanLyVatLieuXayDung.Forms
{
    partial class frmLoaiVatLieu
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
            groupBox1 = new GroupBox();
            btnXuat = new Button();
            btnNhap = new Button();
            btnHuyBo = new Button();
            btnXoa = new Button();
            btnLuu = new Button();
            btnSua = new Button();
            btnThem = new Button();
            txtTenLoai = new TextBox();
            label1 = new Label();
            groupBox2 = new GroupBox();
            dgvLoaiVatLieu = new DataGridView();
            ID = new DataGridViewTextBoxColumn();
            TenLoai = new DataGridViewTextBoxColumn();
            txtTimKiem = new TextBox();
            btnTimKiem = new Button();
            groupBox3 = new GroupBox();
            label2 = new Label();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLoaiVatLieu).BeginInit();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.Transparent;
            groupBox1.Controls.Add(btnXuat);
            groupBox1.Controls.Add(btnNhap);
            groupBox1.Controls.Add(btnHuyBo);
            groupBox1.Controls.Add(btnXoa);
            groupBox1.Controls.Add(btnLuu);
            groupBox1.Controls.Add(btnSua);
            groupBox1.Controls.Add(btnThem);
            groupBox1.Controls.Add(txtTenLoai);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(14, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1046, 113);
            groupBox1.TabIndex = 4;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin loại vật liệu:";
            // 
            // btnXuat
            // 
            btnXuat.Location = new Point(830, 60);
            btnXuat.Name = "btnXuat";
            btnXuat.Size = new Size(88, 27);
            btnXuat.TabIndex = 37;
            btnXuat.Text = "Xuất.....";
            btnXuat.UseVisualStyleBackColor = true;
            btnXuat.Click += btnXuat_Click;
            // 
            // btnNhap
            // 
            btnNhap.Location = new Point(726, 60);
            btnNhap.Name = "btnNhap";
            btnNhap.Size = new Size(88, 27);
            btnNhap.TabIndex = 36;
            btnNhap.Text = "Nhập...";
            btnNhap.UseVisualStyleBackColor = true;
            btnNhap.Click += btnNhap_Click;
            // 
            // btnHuyBo
            // 
            btnHuyBo.Location = new Point(616, 60);
            btnHuyBo.Name = "btnHuyBo";
            btnHuyBo.Size = new Size(88, 27);
            btnHuyBo.TabIndex = 6;
            btnHuyBo.Text = "Hủy Bỏ";
            btnHuyBo.UseVisualStyleBackColor = true;
            btnHuyBo.Click += btnHuyBo_Click;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(500, 60);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(88, 27);
            btnXoa.TabIndex = 5;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnLuu
            // 
            btnLuu.Location = new Point(384, 60);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(88, 27);
            btnLuu.TabIndex = 4;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(268, 60);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(88, 27);
            btnSua.TabIndex = 3;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(152, 60);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(88, 27);
            btnThem.TabIndex = 2;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // txtTenLoai
            // 
            txtTenLoai.Location = new Point(275, 22);
            txtTenLoai.Name = "txtTenLoai";
            txtTenLoai.Size = new Size(587, 23);
            txtTenLoai.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(158, 26);
            label1.Name = "label1";
            label1.Size = new Size(104, 15);
            label1.TabIndex = 0;
            label1.Text = "Tên loại vật liệu(*):";
            // 
            // groupBox2
            // 
            groupBox2.BackColor = Color.Transparent;
            groupBox2.Controls.Add(dgvLoaiVatLieu);
            groupBox2.Location = new Point(14, 153);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1522, 461);
            groupBox2.TabIndex = 5;
            groupBox2.TabStop = false;
            groupBox2.Text = "danh sách vật liệu:";
            // 
            // dgvLoaiVatLieu
            // 
            dgvLoaiVatLieu.AllowUserToAddRows = false;
            dgvLoaiVatLieu.AllowUserToDeleteRows = false;
            dgvLoaiVatLieu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLoaiVatLieu.BackgroundColor = SystemColors.ButtonHighlight;
            dgvLoaiVatLieu.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLoaiVatLieu.Columns.AddRange(new DataGridViewColumn[] { ID, TenLoai });
            dgvLoaiVatLieu.Dock = DockStyle.Fill;
            dgvLoaiVatLieu.Location = new Point(3, 19);
            dgvLoaiVatLieu.MultiSelect = false;
            dgvLoaiVatLieu.Name = "dgvLoaiVatLieu";
            dgvLoaiVatLieu.Size = new Size(1516, 439);
            dgvLoaiVatLieu.TabIndex = 0;
            // 
            // ID
            // 
            ID.DataPropertyName = "ID";
            ID.HeaderText = "ID";
            ID.Name = "ID";
            // 
            // TenLoai
            // 
            TenLoai.DataPropertyName = "TenLoai";
            TenLoai.HeaderText = "Tên loại sản phẩm";
            TenLoai.Name = "TenLoai";
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(28, 60);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(187, 23);
            txtTimKiem.TabIndex = 38;
            // 
            // btnTimKiem
            // 
            btnTimKiem.Location = new Point(221, 56);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(104, 27);
            btnTimKiem.TabIndex = 39;
            btnTimKiem.Text = "Tìm";
            btnTimKiem.UseVisualStyleBackColor = true;
            btnTimKiem.Click += btnTimKiem_Click;
            // 
            // groupBox3
            // 
            groupBox3.BackColor = Color.Transparent;
            groupBox3.Controls.Add(label2);
            groupBox3.Controls.Add(btnTimKiem);
            groupBox3.Controls.Add(txtTimKiem);
            groupBox3.Location = new Point(1082, 12);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(392, 113);
            groupBox3.TabIndex = 6;
            groupBox3.TabStop = false;
            groupBox3.Text = "Tìm kiếm:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(28, 28);
            label2.Name = "label2";
            label2.Size = new Size(102, 15);
            label2.TabIndex = 40;
            label2.Text = "Nhập loại vật liệu:";
            // 
            // frmLoaiVatLieu
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.Nền1;
            BackgroundImageLayout = ImageLayout.Center;
            ClientSize = new Size(1525, 642);
            Controls.Add(groupBox3);
            Controls.Add(groupBox1);
            Controls.Add(groupBox2);
            Name = "frmLoaiVatLieu";
            Text = "frmLoaiVatLieu";
            WindowState = FormWindowState.Maximized;
            Load += frmLoaiVatLieu_Load;
            KeyDown += frmLoaiVatLieu_KeyDown;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvLoaiVatLieu).EndInit();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Button btnXuat;
        private Button btnNhap;
        private Button btnHuyBo;
        private Button btnXoa;
        private Button btnLuu;
        private Button btnSua;
        private Button btnThem;
        private TextBox txtTenLoai;
        private Label label1;
        private GroupBox groupBox2;
        private DataGridView dgvLoaiVatLieu;
        private DataGridViewTextBoxColumn ID;
        private DataGridViewTextBoxColumn TenLoai;
        private Button btnTimKiem;
        private TextBox txtTimKiem;
        private GroupBox groupBox3;
        private Label label2;
    }
}