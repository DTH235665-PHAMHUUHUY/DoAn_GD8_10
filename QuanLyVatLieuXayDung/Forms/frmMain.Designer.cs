namespace QuanLyVatLieuXayDung.Forms
{
    partial class frmMain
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
            lblLienKet = new ToolStripStatusLabel();
            mnuDangNhap = new ToolStripMenuItem();
            mnuDangXuat = new ToolStripMenuItem();
            mnuDoiMatKhau = new ToolStripMenuItem();
            mnuThoat = new ToolStripMenuItem();
            mnuKhachHang = new ToolStripMenuItem();
            mnuQuanLy = new ToolStripMenuItem();
            mnuLoaiVatLieu = new ToolStripMenuItem();
            mnuNhaCungCap = new ToolStripMenuItem();
            mnuVatLieu = new ToolStripMenuItem();
            mnuNhanVien = new ToolStripMenuItem();
            mnuHoaDon = new ToolStripMenuItem();
            mnuHeThong = new ToolStripMenuItem();
            mnuBaoCaoThongKe = new ToolStripMenuItem();
            mnuThongKeSanPham = new ToolStripMenuItem();
            mnuThongKeDoanhThu = new ToolStripMenuItem();
            mnuTroGiup = new ToolStripMenuItem();
            mnuHuongDanSuDung = new ToolStripMenuItem();
            toolStripStatusLabel1 = new ToolStripStatusLabel();
            statusStrip = new StatusStrip();
            lblTrangThai = new ToolStripStatusLabel();
            menuStrip = new MenuStrip();
            sqlCommand1 = new Microsoft.Data.SqlClient.SqlCommand();
            panel1 = new Panel();
            btnThoat = new Button();
            btnDangXuat = new Button();
            pictureBox1 = new PictureBox();
            btnLapHoaDon = new Button();
            btnHoaDon = new Button();
            btnVatLieu = new Button();
            btnNhanVien = new Button();
            btnKhachHang = new Button();
            btnNhaCungCap = new Button();
            btnLoaiVatLieu = new Button();
            statusStrip.SuspendLayout();
            menuStrip.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // lblLienKet
            // 
            lblLienKet.IsLink = true;
            lblLienKet.Name = "lblLienKet";
            lblLienKet.Size = new Size(63, 17);
            lblLienKet.Text = "© 2024 FIT";
            // 
            // mnuDangNhap
            // 
            mnuDangNhap.Name = "mnuDangNhap";
            mnuDangNhap.Size = new Size(157, 22);
            mnuDangNhap.Text = "Đăng &nhập ...";
            mnuDangNhap.Click += mnuDangNhap_Click;
            // 
            // mnuDangXuat
            // 
            mnuDangXuat.Name = "mnuDangXuat";
            mnuDangXuat.Size = new Size(157, 22);
            mnuDangXuat.Text = "Đăng &xuất";
            mnuDangXuat.Click += mnuDangXuat_Click;
            // 
            // mnuDoiMatKhau
            // 
            mnuDoiMatKhau.Name = "mnuDoiMatKhau";
            mnuDoiMatKhau.Size = new Size(157, 22);
            mnuDoiMatKhau.Text = "Đổi &mật khẩu ...";
            mnuDoiMatKhau.Click += mnuDoiMatKhau_Click;
            // 
            // mnuThoat
            // 
            mnuThoat.Name = "mnuThoat";
            mnuThoat.ShortcutKeys = Keys.Alt | Keys.F4;
            mnuThoat.Size = new Size(157, 22);
            mnuThoat.Text = "Thoát";
            mnuThoat.Click += mnuThoat_Click;
            // 
            // mnuKhachHang
            // 
            mnuKhachHang.Name = "mnuKhachHang";
            mnuKhachHang.Size = new Size(185, 22);
            mnuKhachHang.Text = "&Khách hàng ...";
            mnuKhachHang.Click += mnuKhachHang_Click;
            // 
            // mnuQuanLy
            // 
            mnuQuanLy.DropDownItems.AddRange(new ToolStripItem[] { mnuLoaiVatLieu, mnuNhaCungCap, mnuVatLieu, mnuKhachHang, mnuNhanVien, mnuHoaDon });
            mnuQuanLy.Name = "mnuQuanLy";
            mnuQuanLy.Size = new Size(57, 22);
            mnuQuanLy.Text = "&Quản lí";
            // 
            // mnuLoaiVatLieu
            // 
            mnuLoaiVatLieu.Name = "mnuLoaiVatLieu";
            mnuLoaiVatLieu.Size = new Size(185, 22);
            mnuLoaiVatLieu.Text = "&Loại vật Liệu ...";
            mnuLoaiVatLieu.Click += mnuLoaiVatLieu_Click;
            // 
            // mnuNhaCungCap
            // 
            mnuNhaCungCap.Name = "mnuNhaCungCap";
            mnuNhaCungCap.Size = new Size(185, 22);
            mnuNhaCungCap.Text = "&Nhà cung cấp ...";
            mnuNhaCungCap.Click += mnuNhaCungCap_Click;
            // 
            // mnuVatLieu
            // 
            mnuVatLieu.Name = "mnuVatLieu";
            mnuVatLieu.Size = new Size(185, 22);
            mnuVatLieu.Text = "&Vật Liệu ...";
            mnuVatLieu.Click += mnuVatLieu_Click;
            // 
            // mnuNhanVien
            // 
            mnuNhanVien.Name = "mnuNhanVien";
            mnuNhanVien.Size = new Size(185, 22);
            mnuNhanVien.Text = "&Nhân viên ...";
            mnuNhanVien.Click += mnuNhanVien_Click;
            // 
            // mnuHoaDon
            // 
            mnuHoaDon.Name = "mnuHoaDon";
            mnuHoaDon.Size = new Size(185, 22);
            mnuHoaDon.Text = "&Hóa đơn bán hàng ...";
            mnuHoaDon.Click += mnuHoaDon_Click;
            // 
            // mnuHeThong
            // 
            mnuHeThong.DropDownItems.AddRange(new ToolStripItem[] { mnuDangNhap, mnuDangXuat, mnuDoiMatKhau, mnuThoat });
            mnuHeThong.Name = "mnuHeThong";
            mnuHeThong.Size = new Size(69, 22);
            mnuHeThong.Text = "&Hệ thống";
            // 
            // mnuBaoCaoThongKe
            // 
            mnuBaoCaoThongKe.DropDownItems.AddRange(new ToolStripItem[] { mnuThongKeSanPham, mnuThongKeDoanhThu });
            mnuBaoCaoThongKe.Name = "mnuBaoCaoThongKe";
            mnuBaoCaoThongKe.Size = new Size(121, 22);
            mnuBaoCaoThongKe.Text = "&Báo cáo - Thống kê";
            // 
            // mnuThongKeSanPham
            // 
            mnuThongKeSanPham.Name = "mnuThongKeSanPham";
            mnuThongKeSanPham.Size = new Size(193, 22);
            mnuThongKeSanPham.Text = "Thống kê &sản phẩm ...";
            mnuThongKeSanPham.Click += mnuThongKeSanPham_Click;
            // 
            // mnuThongKeDoanhThu
            // 
            mnuThongKeDoanhThu.Name = "mnuThongKeDoanhThu";
            mnuThongKeDoanhThu.Size = new Size(193, 22);
            mnuThongKeDoanhThu.Text = "Thống kê &doanh thu ...";
            mnuThongKeDoanhThu.Click += mnuThongKeDoanhThu_Click;
            // 
            // mnuTroGiup
            // 
            mnuTroGiup.DropDownItems.AddRange(new ToolStripItem[] { mnuHuongDanSuDung });
            mnuTroGiup.Name = "mnuTroGiup";
            mnuTroGiup.Size = new Size(62, 22);
            mnuTroGiup.Text = "&Trợ giúp";
            // 
            // mnuHuongDanSuDung
            // 
            mnuHuongDanSuDung.Name = "mnuHuongDanSuDung";
            mnuHuongDanSuDung.ShortcutKeys = Keys.Control | Keys.F1;
            mnuHuongDanSuDung.Size = new Size(226, 22);
            mnuHuongDanSuDung.Text = "&Hướng dẫn sử dụng";
            mnuHuongDanSuDung.Click += mnuHuongDanSuDung_Click;
            // 
            // toolStripStatusLabel1
            // 
            toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            toolStripStatusLabel1.Size = new Size(1353, 17);
            toolStripStatusLabel1.Spring = true;
            // 
            // statusStrip
            // 
            statusStrip.ImageScalingSize = new Size(24, 24);
            statusStrip.Items.AddRange(new ToolStripItem[] { lblTrangThai, toolStripStatusLabel1, lblLienKet });
            statusStrip.Location = new Point(0, 1030);
            statusStrip.Name = "statusStrip";
            statusStrip.Padding = new Padding(1, 0, 10, 0);
            statusStrip.Size = new Size(1525, 22);
            statusStrip.TabIndex = 6;
            statusStrip.Text = "statusStrip1";
            // 
            // lblTrangThai
            // 
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(98, 17);
            lblTrangThai.Text = "Chưa đăng nhập.";
            // 
            // menuStrip
            // 
            menuStrip.ImageScalingSize = new Size(24, 24);
            menuStrip.Items.AddRange(new ToolStripItem[] { mnuHeThong, mnuQuanLy, mnuBaoCaoThongKe, mnuTroGiup });
            menuStrip.Location = new Point(0, 0);
            menuStrip.Name = "menuStrip";
            menuStrip.Padding = new Padding(4, 1, 0, 1);
            menuStrip.Size = new Size(1525, 24);
            menuStrip.TabIndex = 5;
            menuStrip.Text = "menuStrip1";
            // 
            // sqlCommand1
            // 
            sqlCommand1.CommandTimeout = 30;
            sqlCommand1.EnableOptimizedParameterBinding = false;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(31, 45, 58);
            panel1.Controls.Add(btnThoat);
            panel1.Controls.Add(btnDangXuat);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(btnLapHoaDon);
            panel1.Controls.Add(btnHoaDon);
            panel1.Controls.Add(btnVatLieu);
            panel1.Controls.Add(btnNhanVien);
            panel1.Controls.Add(btnKhachHang);
            panel1.Controls.Add(btnNhaCungCap);
            panel1.Controls.Add(btnLoaiVatLieu);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 24);
            panel1.MaximumSize = new Size(220, 0);
            panel1.MinimumSize = new Size(220, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(220, 1006);
            panel1.TabIndex = 8;
            // 
            // btnThoat
            // 
            btnThoat.BackColor = Color.FromArgb(44, 62, 80);
            btnThoat.BackgroundImageLayout = ImageLayout.None;
            btnThoat.FlatStyle = FlatStyle.Flat;
            btnThoat.ForeColor = Color.White;
            btnThoat.Location = new Point(10, 883);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(200, 45);
            btnThoat.TabIndex = 11;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = false;
            btnThoat.Click += btnThoat_Click;
            // 
            // btnDangXuat
            // 
            btnDangXuat.BackColor = Color.FromArgb(44, 62, 80);
            btnDangXuat.BackgroundImageLayout = ImageLayout.None;
            btnDangXuat.FlatStyle = FlatStyle.Flat;
            btnDangXuat.ForeColor = Color.White;
            btnDangXuat.Location = new Point(10, 832);
            btnDangXuat.Name = "btnDangXuat";
            btnDangXuat.Size = new Size(200, 45);
            btnDangXuat.TabIndex = 10;
            btnDangXuat.Text = "Đăng xuất";
            btnDangXuat.UseVisualStyleBackColor = false;
            btnDangXuat.Click += btnDangXuat_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.logo;
            pictureBox1.Location = new Point(70, 29);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(80, 80);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 8;
            pictureBox1.TabStop = false;
            // 
            // btnLapHoaDon
            // 
            btnLapHoaDon.BackColor = Color.FromArgb(44, 62, 80);
            btnLapHoaDon.FlatStyle = FlatStyle.Flat;
            btnLapHoaDon.ForeColor = Color.White;
            btnLapHoaDon.Location = new Point(10, 475);
            btnLapHoaDon.Name = "btnLapHoaDon";
            btnLapHoaDon.Size = new Size(200, 45);
            btnLapHoaDon.TabIndex = 7;
            btnLapHoaDon.Text = "Lập hóa đơn";
            btnLapHoaDon.UseVisualStyleBackColor = false;
            btnLapHoaDon.Click += btnLapHoaDon_Click;
            // 
            // btnHoaDon
            // 
            btnHoaDon.BackColor = Color.FromArgb(44, 62, 80);
            btnHoaDon.FlatStyle = FlatStyle.Flat;
            btnHoaDon.ForeColor = Color.White;
            btnHoaDon.Location = new Point(10, 420);
            btnHoaDon.Name = "btnHoaDon";
            btnHoaDon.Size = new Size(200, 45);
            btnHoaDon.TabIndex = 6;
            btnHoaDon.Text = "Hóa đơn";
            btnHoaDon.UseVisualStyleBackColor = false;
            btnHoaDon.Click += btnHoaDon_Click;
            // 
            // btnVatLieu
            // 
            btnVatLieu.BackColor = Color.FromArgb(44, 62, 80);
            btnVatLieu.FlatStyle = FlatStyle.Flat;
            btnVatLieu.ForeColor = Color.White;
            btnVatLieu.Location = new Point(10, 365);
            btnVatLieu.Name = "btnVatLieu";
            btnVatLieu.Size = new Size(200, 45);
            btnVatLieu.TabIndex = 5;
            btnVatLieu.Text = "Vật liệu";
            btnVatLieu.UseVisualStyleBackColor = false;
            btnVatLieu.Click += btnVatLieu_Click;
            // 
            // btnNhanVien
            // 
            btnNhanVien.BackColor = Color.FromArgb(44, 62, 80);
            btnNhanVien.FlatStyle = FlatStyle.Flat;
            btnNhanVien.ForeColor = Color.White;
            btnNhanVien.Location = new Point(10, 310);
            btnNhanVien.Name = "btnNhanVien";
            btnNhanVien.Size = new Size(200, 45);
            btnNhanVien.TabIndex = 4;
            btnNhanVien.Text = "Nhân viên";
            btnNhanVien.UseVisualStyleBackColor = false;
            btnNhanVien.Click += btnNhanVien_Click;
            // 
            // btnKhachHang
            // 
            btnKhachHang.BackColor = Color.FromArgb(44, 62, 80);
            btnKhachHang.FlatStyle = FlatStyle.Flat;
            btnKhachHang.ForeColor = Color.White;
            btnKhachHang.Location = new Point(10, 255);
            btnKhachHang.Name = "btnKhachHang";
            btnKhachHang.Size = new Size(200, 45);
            btnKhachHang.TabIndex = 3;
            btnKhachHang.Text = "Khách hàng";
            btnKhachHang.UseVisualStyleBackColor = false;
            btnKhachHang.Click += btnKhachHang_Click;
            // 
            // btnNhaCungCap
            // 
            btnNhaCungCap.BackColor = Color.FromArgb(44, 62, 80);
            btnNhaCungCap.FlatStyle = FlatStyle.Flat;
            btnNhaCungCap.ForeColor = Color.White;
            btnNhaCungCap.Location = new Point(10, 200);
            btnNhaCungCap.Name = "btnNhaCungCap";
            btnNhaCungCap.Size = new Size(200, 45);
            btnNhaCungCap.TabIndex = 2;
            btnNhaCungCap.Text = "Nhà cung cấp";
            btnNhaCungCap.UseVisualStyleBackColor = false;
            btnNhaCungCap.Click += btnNhaCungCap_Click;
            // 
            // btnLoaiVatLieu
            // 
            btnLoaiVatLieu.BackColor = Color.FromArgb(44, 62, 80);
            btnLoaiVatLieu.BackgroundImageLayout = ImageLayout.None;
            btnLoaiVatLieu.FlatStyle = FlatStyle.Flat;
            btnLoaiVatLieu.ForeColor = Color.White;
            btnLoaiVatLieu.Location = new Point(10, 145);
            btnLoaiVatLieu.Name = "btnLoaiVatLieu";
            btnLoaiVatLieu.Size = new Size(200, 45);
            btnLoaiVatLieu.TabIndex = 1;
            btnLoaiVatLieu.Text = "Loại vật liệu";
            btnLoaiVatLieu.UseVisualStyleBackColor = false;
            btnLoaiVatLieu.Click += btnLoaiVatLieu_Click;
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.Nền1;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1525, 1052);
            Controls.Add(panel1);
            Controls.Add(statusStrip);
            Controls.Add(menuStrip);
            IsMdiContainer = true;
            Name = "frmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmMain";
            WindowState = FormWindowState.Maximized;
            Load += frmMain_Load;
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            menuStrip.ResumeLayout(false);
            menuStrip.PerformLayout();
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ToolStripStatusLabel lblLienKet;
        private ToolStripMenuItem mnuDangNhap;
        private ToolStripMenuItem mnuDangXuat;
        private ToolStripMenuItem mnuDoiMatKhau;
        private ToolStripMenuItem mnuThoat;
        private ToolStripMenuItem mnuKhachHang;
        private ToolStripMenuItem mnuQuanLy;
        private ToolStripMenuItem mnuLoaiVatLieu;
        private ToolStripMenuItem mnuNhaCungCap;
        private ToolStripMenuItem mnuVatLieu;
        private ToolStripMenuItem mnuNhanVien;
        private ToolStripMenuItem mnuHoaDon;
        private ToolStripMenuItem mnuHeThong;
        private ToolStripMenuItem mnuBaoCaoThongKe;
        private ToolStripMenuItem mnuThongKeSanPham;
        private ToolStripMenuItem mnuThongKeDoanhThu;
        private ToolStripMenuItem mnuTroGiup;
        private ToolStripMenuItem mnuHuongDanSuDung;
        private ToolStripStatusLabel toolStripStatusLabel1;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblTrangThai;
        private MenuStrip menuStrip;
        private Microsoft.Data.SqlClient.SqlCommand sqlCommand1;
        private Panel panel1;
        private Button btnLoaiVatLieu;
        private Button btnLapHoaDon;
        private Button btnHoaDon;
        private Button btnVatLieu;
        private Button btnNhanVien;
        private Button btnKhachHang;
        private Button btnNhaCungCap;
        private PictureBox pictureBox1;
        private Button btnDangXuat;
        private Button button1;
        private Button btnThoat;
    }
}