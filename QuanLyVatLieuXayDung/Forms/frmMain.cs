using QuanLyVatLieuXayDung.Data;
using QuanLyVatLieuXayDung.Reports;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BC = BCrypt.Net.BCrypt;

namespace QuanLyVatLieuXayDung.Forms
{
    public partial class frmMain : Form
    {
        QLVLDbContext context = new QLVLDbContext(); // Khởi tạo biến ngữ cảnh CSDL
        frmLoaiVatLieu loaiVatLieu = null;
        frmNhaCungCap nhaCungCap = null;
        frmVatLieu vatLieu = null;
        frmKhachHang khachHang = null;
        frmNhanVien nhanVien = null;
        frmHoaDon hoaDon = null;
        frmHoaDon_ChiTiet hoaDon_ChiTiet = null;
        frmDangNhap dangNhap = null;
        frmDoiMatKhau doiMatKhau = null;
        frmThongKeSanPham thongKeSanPham = null;
        frmThongKeDoanhThu thongKeDoanhThu = null;
        string hoVaTenNhanVien = "";

        Button currentBtn;

        [DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
        private static extern IntPtr CreateRoundRectRgn(
            int nLeftRect,
            int nTopRect,
            int nRightRect,
            int nBottomRect,
            int nWidthEllipse,
            int nHeightEllipse
        );


        public frmMain()
        {
            InitializeComponent();

            this.DoubleBuffered = true;

            // Giúp các control con vẽ mượt hơn
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer |
                        ControlStyles.AllPaintingInWmPaint |
                        ControlStyles.UserPaint, true);
            this.UpdateStyles();

            foreach (Control c in panel1.Controls)
            {
                if (c is Button btn)
                {
                    btn.BackColor = Color.FromArgb(44, 62, 80);
                    btn.ForeColor = Color.White;

                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 0;
                    btn.UseVisualStyleBackColor = false;

                    BoGocButton(btn, 20);

                    btn.Resize += (s, e) =>
                    {
                        BoGocButton(btn, 20);
                    };

                    AddHover(btn);

                    btn.Click += (s, e) =>
                    {
                        ActivateButton(btn);
                    };
                }
            }
        }

        void BoGocButton(Button btn, int radius)
        {
            btn.Region = Region.FromHrgn(
                CreateRoundRectRgn(0, 0, btn.Width, btn.Height, radius, radius)
            );
        }

        void ActivateButton(Button btn)
        {
            if (currentBtn != null)
                currentBtn.BackColor = Color.FromArgb(44, 62, 80);

            currentBtn = btn;
            btn.BackColor = Color.FromArgb(22, 160, 133);
        }
        void AddHover(Button btn)
        {
            btn.MouseEnter += (s, e) =>
            {
                if (btn != currentBtn)
                    btn.BackColor = Color.FromArgb(26, 188, 156);
            };

            btn.MouseLeave += (s, e) =>
            {
                if (btn != currentBtn)
                    btn.BackColor = Color.FromArgb(44, 62, 80);
            };
        }

        public void ChuaDangNhap()
        {
            // Sáng đăng nhập
            mnuDangNhap.Enabled = true;
            // Mờ tất cả
            mnuDangXuat.Enabled = false;
            mnuDoiMatKhau.Enabled = false;
            mnuLoaiVatLieu.Enabled = false;
            mnuNhaCungCap.Enabled = false;
            mnuVatLieu.Enabled = false;
            mnuKhachHang.Enabled = false;
            mnuNhanVien.Enabled = false;
            mnuHoaDon.Enabled = false;
            mnuThongKeSanPham.Enabled = false;
            mnuThongKeDoanhThu.Enabled = false;

            btnLoaiVatLieu.Enabled = false;
            btnNhaCungCap.Enabled = false;
            btnVatLieu.Enabled = false;
            btnKhachHang.Enabled = false;
            btnNhanVien.Enabled = false;
            btnHoaDon.Enabled = false;
            btnLapHoaDon.Enabled = false;
            // Hiển thị thông tin trên thanh trạng thái
            lblTrangThai.Text = "Chưa đăng nhập.";
        }
        public void QuyenQuanLy()
        {
            // Mờ đăng nhập
            mnuDangNhap.Enabled = false;
            // Mờ các chức năng quản lý không được phép
            // Sáng đăng xuất và các chức năng quản lý được phép
            mnuDangXuat.Enabled = true;
            mnuDoiMatKhau.Enabled = true;
            mnuLoaiVatLieu.Enabled = true;
            mnuNhaCungCap.Enabled = true;
            mnuVatLieu.Enabled = true;
            mnuKhachHang.Enabled = true;
            mnuNhanVien.Enabled = true;
            mnuHoaDon.Enabled = true;
            mnuThongKeSanPham.Enabled = true;
            mnuThongKeDoanhThu.Enabled = true;

            btnLoaiVatLieu.Enabled = true;
            btnNhaCungCap.Enabled = true;
            btnVatLieu.Enabled = true;
            btnKhachHang.Enabled = true;
            btnNhanVien.Enabled = true;
            btnHoaDon.Enabled = true;
            btnLapHoaDon.Enabled = true;
            // Hiển thị thông tin trên thanh trạng thái
            lblTrangThai.Text = "Quản lý: " + hoVaTenNhanVien;
        }
        public void QuyenNhanVien()
        {
            // Mờ đăng nhập
            mnuDangNhap.Enabled = false;
            // Mờ các chức năng nhân viên không được phép
            mnuLoaiVatLieu.Enabled = false;
            mnuNhaCungCap.Enabled = false;
            mnuVatLieu.Enabled = false;
            mnuNhanVien.Enabled = false;
            // Sáng đăng xuất và các chức năng nhân viên được phép
            mnuDangXuat.Enabled = true;
            mnuDoiMatKhau.Enabled = true;
            mnuKhachHang.Enabled = true;
            mnuHoaDon.Enabled = true;
            mnuThongKeSanPham.Enabled = true;
            mnuThongKeDoanhThu.Enabled = true;

            btnLoaiVatLieu.Enabled = false;
            btnNhaCungCap.Enabled = false;
            btnVatLieu.Enabled = false;
            btnNhanVien.Enabled = false;

            btnKhachHang.Enabled = true;
            btnHoaDon.Enabled = true;
            btnLapHoaDon.Enabled = true;
            // Hiển thị thông tin trên thanh trạng thái
            lblTrangThai.Text = "Nhân viên: " + hoVaTenNhanVien;
        }
        private void DangNhap()
        {
        LamLai:
            if (dangNhap == null || dangNhap.IsDisposed)
                dangNhap = new frmDangNhap();

            dangNhap.txtTenDangNhap.Text = "";
            dangNhap.txtMatKhau.Text = "";
            if (dangNhap.ShowDialog() == DialogResult.OK)
            {
                string tenDangNhap = dangNhap.txtTenDangNhap.Text;
                string matKhau = dangNhap.txtMatKhau.Text;
                if (tenDangNhap.Trim() == "")
                {
                    MessageBox.Show("Tên đăng nhập không được bỏ trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    dangNhap.txtTenDangNhap.Focus();
                    goto LamLai;
                }
                else if (matKhau.Trim() == "")
                {
                    MessageBox.Show("Mật khẩu không được bỏ trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    dangNhap.txtMatKhau.Focus();
                    goto LamLai;
                }
                else
                {
                    var nhanVien = context.NhanVien.Where(r => r.TenDangNhap == tenDangNhap).SingleOrDefault();
                    if (nhanVien == null)
                    {
                        MessageBox.Show("Tên đăng nhập không chính xác!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        dangNhap.txtTenDangNhap.Focus();
                        goto LamLai;
                    }
                    else
                    {
                        if (BC.Verify(matKhau, nhanVien.MatKhau))
                        {
                            hoVaTenNhanVien = nhanVien.HoVaTen;

                            frmHoaDon_ChiTiet.LuuThongTinDangNhap.NhanVienID = nhanVien.ID;
                            frmHoaDon_ChiTiet.LuuThongTinDangNhap.TenNhanVien = nhanVien.HoVaTen;

                            if (nhanVien.QuyenHan == true)
                                QuyenQuanLy();
                            else if (nhanVien.QuyenHan == false)
                                QuyenNhanVien();
                            else
                                ChuaDangNhap();
                        }
                        else
                        {
                            MessageBox.Show("Mật khẩu không chính xác!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            dangNhap.txtMatKhau.Focus();
                            goto LamLai;
                        }
                    }
                }
            }
        }
        void CloseForm()
        {
            this.SuspendLayout();

            foreach (Form huy in this.MdiChildren)
            {
                huy.Close();
            }
        }
        private void frmMain_Load(object sender, EventArgs e)
        {
            ChuaDangNhap();
            DangNhap();
        }

        private void mnuDangNhap_Click(object sender, EventArgs e)
        {
            DangNhap();
        }

        private void mnuDangXuat_Click(object sender, EventArgs e)
        {
            foreach (Form child in MdiChildren)
            {
                child.Close();
            }
            ChuaDangNhap();
        }

        private void mnuDoiMatKhau_Click(object sender, EventArgs e)
        {
            if (doiMatKhau == null || doiMatKhau.IsDisposed)
            {
                CloseForm();

                doiMatKhau = new frmDoiMatKhau();
                doiMatKhau.MdiParent = this;
                doiMatKhau.Show();

                this.ResumeLayout();
            }
            else
                doiMatKhau.Activate();
        }

        private void mnuThoat_Click(object sender, EventArgs e)
        {
            DialogResult XN = MessageBox.Show("Bạn có chắc muốn thoát không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (XN == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void mnuLoaiVatLieu_Click(object sender, EventArgs e)
        {
            if (loaiVatLieu == null || loaiVatLieu.IsDisposed)
            {
                CloseForm();

                loaiVatLieu = new frmLoaiVatLieu();
                loaiVatLieu.MdiParent = this;
                loaiVatLieu.Show();

                this.ResumeLayout();
            }
            else
                loaiVatLieu.Activate();
        }

        private void mnuNhaCungCap_Click(object sender, EventArgs e)
        {
            if (nhaCungCap == null || nhaCungCap.IsDisposed)
            {
                CloseForm();

                nhaCungCap = new frmNhaCungCap();
                nhaCungCap.MdiParent = this;
                nhaCungCap.Show();

                this.ResumeLayout();
            }
            else
                nhaCungCap.Activate();
        }

        private void mnuVatLieu_Click(object sender, EventArgs e)
        {
            if (vatLieu == null || vatLieu.IsDisposed)
            {
                CloseForm();

                vatLieu = new frmVatLieu();
                vatLieu.MdiParent = this;
                vatLieu.Show();

                this.ResumeLayout();
            }
            else
                vatLieu.Activate();
        }

        private void mnuKhachHang_Click(object sender, EventArgs e)
        {
            if (khachHang == null || khachHang.IsDisposed)
            {
                CloseForm();

                khachHang = new frmKhachHang();
                khachHang.MdiParent = this;
                khachHang.Show();

                this.ResumeLayout();
            }
            else
                khachHang.Activate();
        }

        private void mnuNhanVien_Click(object sender, EventArgs e)
        {
            if (nhanVien == null || nhanVien.IsDisposed)
            {
                CloseForm();

                nhanVien = new frmNhanVien();
                nhanVien.MdiParent = this;
                nhanVien.Show();

                this.ResumeLayout();
            }
            else
                nhanVien.Activate();
        }

        private void mnuHoaDon_Click(object sender, EventArgs e)
        {
            if (hoaDon == null || hoaDon.IsDisposed)
            {
                CloseForm();

                hoaDon = new frmHoaDon();
                hoaDon.MdiParent = this;
                hoaDon.Show();

                this.ResumeLayout();
            }
            else
                hoaDon.Activate();
        }

        private void mnuThongKeSanPham_Click(object sender, EventArgs e)
        {
            if (thongKeSanPham == null || thongKeSanPham.IsDisposed)
            {
                CloseForm();

                thongKeSanPham = new frmThongKeSanPham();
                thongKeSanPham.MdiParent = this;
                thongKeSanPham.Show();

                this.ResumeLayout();
            }
            else
                thongKeSanPham.Activate();
        }

        private void mnuThongKeDoanhThu_Click(object sender, EventArgs e)
        {
            if (thongKeDoanhThu == null || thongKeDoanhThu.IsDisposed)
            {
                CloseForm();

                thongKeDoanhThu = new frmThongKeDoanhThu();
                thongKeDoanhThu.MdiParent = this;
                thongKeDoanhThu.Show();

                this.ResumeLayout();
            }
            else
                thongKeDoanhThu.Activate();
        }

        private void btnLoaiVatLieu_Click(object sender, EventArgs e)
        {
            if (loaiVatLieu == null || loaiVatLieu.IsDisposed)
            {
                CloseForm();

                loaiVatLieu = new frmLoaiVatLieu();
                loaiVatLieu.MdiParent = this;
                loaiVatLieu.Show();

                this.ResumeLayout();
            }
            else
                loaiVatLieu.Activate();
        }

        private void btnNhaCungCap_Click(object sender, EventArgs e)
        {
            if (nhaCungCap == null || nhaCungCap.IsDisposed)
            {
                CloseForm();

                nhaCungCap = new frmNhaCungCap();
                nhaCungCap.MdiParent = this;
                nhaCungCap.Show();

                this.ResumeLayout();
            }
            else
                nhaCungCap.Activate();
        }

        private void btnKhachHang_Click(object sender, EventArgs e)
        {
            if (khachHang == null || khachHang.IsDisposed)
            {
                CloseForm();

                khachHang = new frmKhachHang();
                khachHang.MdiParent = this;
                khachHang.Show();

                this.ResumeLayout();
            }
            else
                khachHang.Activate();
        }

        private void btnNhanVien_Click(object sender, EventArgs e)
        {
            if (nhanVien == null || nhanVien.IsDisposed)
            {
                CloseForm();

                nhanVien = new frmNhanVien();
                nhanVien.MdiParent = this;
                nhanVien.Show();

                this.ResumeLayout();
            }
            else
                nhanVien.Activate();
        }

        private void btnVatLieu_Click(object sender, EventArgs e)
        {
            if (vatLieu == null || vatLieu.IsDisposed)
            {
                CloseForm();

                vatLieu = new frmVatLieu();
                vatLieu.MdiParent = this;
                vatLieu.Show();

                this.ResumeLayout();
            }
            else
                vatLieu.Activate();
        }

        private void btnHoaDon_Click(object sender, EventArgs e)
        {
            if (hoaDon == null || hoaDon.IsDisposed)
            {
                CloseForm();

                hoaDon = new frmHoaDon();
                hoaDon.MdiParent = this;
                hoaDon.Show();

                this.ResumeLayout();
            }
            else
                hoaDon.Activate();
        }

        private void btnLapHoaDon_Click(object sender, EventArgs e)
        {
            if (hoaDon_ChiTiet == null || hoaDon_ChiTiet.IsDisposed)
            {
                CloseForm();

                hoaDon_ChiTiet = new frmHoaDon_ChiTiet();
                hoaDon_ChiTiet.MdiParent = this;
                hoaDon_ChiTiet.Show();

                this.ResumeLayout();
            }
            else
                hoaDon_ChiTiet.Activate();
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            foreach (Form child in MdiChildren)
            {
                child.Close();
            }
            ChuaDangNhap();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult XN = MessageBox.Show("Bạn có chắc muốn thoát không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (XN == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void mnuHuongDanSuDung_Click(object sender, EventArgs e)
        {
            try
            {
                // Thay link dưới đây bằng link GitHub Pages của bạn
                string url = "https://dth235665-phamhuuhuy.github.io/HuongDanSuDung/";

                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = url,
                    UseShellExecute = true // Quan trọng: Dòng này giúp mở trình duyệt mặc định trên máy
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể mở trang hướng dẫn: " + ex.Message);
            }
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                // Bật cờ WS_EX_COMPOSITED (0x02000000) giúp vẽ toàn bộ form và 
                // các control con trong một lượt, triệt tiêu hiện tượng nhấp nháy.
                cp.ExStyle |= 0x02000000;
                return cp;
            }
        }
    }
}
