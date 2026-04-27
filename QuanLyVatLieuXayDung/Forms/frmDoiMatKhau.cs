using DocumentFormat.OpenXml.InkML;
using QuanLyVatLieuXayDung.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BC = BCrypt.Net.BCrypt;

namespace QuanLyVatLieuXayDung.Forms
{
    public partial class frmDoiMatKhau : Form
    {
        QLVLDbContext context = new QLVLDbContext();
        int id;
        public frmDoiMatKhau()
        {
            InitializeComponent();
        }

        private void btnDoiMatKhau_Click(object sender, EventArgs e)
        {
            string mkCu = txtMatKhauCu.Text.Trim();
            string mkMoi = txtMatKhauMoi.Text.Trim();
            string xacNhan = txtXacNhan.Text.Trim();

            // 1. Kiểm tra rỗng
            if (string.IsNullOrEmpty(mkCu) || string.IsNullOrEmpty(mkMoi))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            // 2. Kiểm tra xác nhận mật khẩu
            if (mkMoi != xacNhan)
            {
                MessageBox.Show("Mật khẩu xác nhận không khớp!");
                return;
            }

            // 3. Lấy nhân viên hiện tại
            var nv = context.NhanVien.Find(frmHoaDon_ChiTiet.LuuThongTinDangNhap.NhanVienID);

            if (nv == null)
            {
                MessageBox.Show("Không tìm thấy người dùng!");
                return;
            }

            // 🔥 4. KIỂM TRA MẬT KHẨU CŨ (BẮT BUỘC dùng Verify)
            if (!BC.Verify(mkCu, nv.MatKhau))
            {
                MessageBox.Show("Mật khẩu cũ không đúng!");
                return;
            }

            // 5. Không cho trùng mật khẩu cũ
            if (BC.Verify(mkMoi, nv.MatKhau))
            {
                MessageBox.Show("Mật khẩu mới không được trùng mật khẩu cũ!");
                return;
            }

            // 6. Hash mật khẩu mới
            nv.MatKhau = BC.HashPassword(mkMoi);

            context.SaveChanges();

            MessageBox.Show("Đổi mật khẩu thành công! Ứng dụng sẽ khởi động lại.",
                 "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

            Application.Restart();
        }

        private void chkHienThi_CheckedChanged(object sender, EventArgs e)
        {
            bool hien = chkHienThi.Checked;

            txtMatKhauCu.PasswordChar = hien ? '\0' : '*';
            txtMatKhauMoi.PasswordChar = hien ? '\0' : '*';
            txtXacNhan.PasswordChar = hien ? '\0' : '*';
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            txtMatKhauCu.Clear();
            txtMatKhauMoi.Clear();
            txtXacNhan.Clear();
            txtMatKhauCu.Focus();
        }
    }
}
