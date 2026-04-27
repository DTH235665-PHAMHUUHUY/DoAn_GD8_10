using QuanLyVatLieuXayDung.Data;
using QuanLyVatLieuXayDung.Reports;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyVatLieuXayDung.Forms
{
    public partial class frmHoaDon_ChiTiet : Form
    {
        QLVLDbContext context = new QLVLDbContext();
        int id;
        BindingList<DanhSachHoaDon_ChiTiet> hoaDonChiTiet = new BindingList<DanhSachHoaDon_ChiTiet>();

        public frmHoaDon_ChiTiet(int maHoaDon = 0)
        {
            InitializeComponent();
            id = maHoaDon;
        }

        public static class LuuThongTinDangNhap
        {
            public static int NhanVienID { get; set; }
            public static string TenNhanVien { get; set; }
        }

        public void LayKhachHangVaoComboBox()
        {
            cboKhachHang.DataSource = context.KhachHang.ToList();
            cboKhachHang.ValueMember = "ID";
            cboKhachHang.DisplayMember = "HoVaTen";
        }
        public void LayVatLieuVaoComboBox()
        {
            var dsVatLieu = context.VatLieu.ToList();
            cboVatLieu.DisplayMember = "TenVatLieu";
            cboVatLieu.ValueMember = "ID";
            cboVatLieu.DataSource = dsVatLieu;
        }
        public void BatTatChucNang()
        {
            if (id == 0 && dgvChiTietHoaDon.Rows.Count == 0) // Thêm
            {
                // Xóa trắng các trường
                cboKhachHang.Text = "";
                cboVatLieu.Text = "";
                numDonGiaBan.Value = 1;
                numSoLuongBan.Value = 0;
            }
            // Nút lưu và xóa chỉ sáng khi có sản phẩm
            btnLuuHoaDon.Enabled = dgvChiTietHoaDon.Rows.Count > 0;
            btnXoa.Enabled = dgvChiTietHoaDon.Rows.Count > 0;
        }

        public frmHoaDon_ChiTiet()
        {
            InitializeComponent();
        }

        private void frmHoaDon_ChiTiet_Load(object sender, EventArgs e)
        {
            LayKhachHangVaoComboBox();
            LayVatLieuVaoComboBox();
            dgvChiTietHoaDon.AutoGenerateColumns = false;

            if (id != 0) // Trường hợp Đã tồn tại hóa đơn (Sửa)
            {
                var hoaDon = context.HoaDon.Where(r => r.ID == id).SingleOrDefault();
                if (hoaDon != null)
                {
                    // Tìm tên nhân viên đã lập hóa đơn này
                    var nv = context.NhanVien.Find(hoaDon.NhanVienID);
                    txtNhanVien.Text = nv != null ? nv.HoVaTen : "Không xác định";

                    cboKhachHang.SelectedValue = hoaDon.KhachHangID;
                    txtGhiChuHoaDon.Text = hoaDon.GhiChuHoaDon;

                    // Tải chi tiết hóa đơn
                    var ct = context.HoaDon_ChiTiet.Where(r => r.HoaDonID == id).Select(r => new DanhSachHoaDon_ChiTiet
                    {
                        ID = r.ID,
                        HoaDonID = r.HoaDonID,
                        VatLieuID = r.VatLieuID,
                        TenVatLieu = r.VatLieu.TenVatLieu,
                        SoLuongBan = r.SoLuongBan,
                        DonViTinh = r.VatLieu.DonViTinh,
                        DonGiaBan = r.DonGiaBan,
                        ThanhTien = Convert.ToInt32(r.SoLuongBan * r.DonGiaBan)
                    }).ToList();
                    hoaDonChiTiet = new BindingList<DanhSachHoaDon_ChiTiet>(ct);
                }
            }
            else
            {
                txtNhanVien.Text = LuuThongTinDangNhap.TenNhanVien;
            }

            dgvChiTietHoaDon.DataSource = hoaDonChiTiet;
            BatTatChucNang();
        }

        private void btnXacNhanBan_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cboVatLieu.Text))
                MessageBox.Show("Vui lòng chọn Vật liệu.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else if (numDonGiaBan.Value <= 0)
                MessageBox.Show("Số lượng bán phải lớn hơn 0.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else if (numSoLuongBan.Value <= 0)
                MessageBox.Show("Đơn giá bán sản phẩm phải lớn hơn 0.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else
            {
                int maVatLieu = Convert.ToInt32(cboVatLieu.SelectedValue.ToString());
                var chiTiet = hoaDonChiTiet.FirstOrDefault(x => x.VatLieuID == maVatLieu);

                if (chiTiet != null)
                {
                    chiTiet.SoLuongBan = (short)numSoLuongBan.Value;
                    chiTiet.DonGiaBan = Convert.ToInt32(numDonGiaBan.Value);
                    chiTiet.ThanhTien = Convert.ToInt32(numDonGiaBan.Value * numSoLuongBan.Value);
                    dgvChiTietHoaDon.Refresh();
                }
                else // Nếu chưa có sản phẩm thì thêm vào
                {
                    // Nếu chưa có sản phẩm nào
                    DanhSachHoaDon_ChiTiet ct = new DanhSachHoaDon_ChiTiet
                    {
                        ID = 0,
                        HoaDonID = id,
                        VatLieuID = maVatLieu,
                        TenVatLieu = cboVatLieu.Text,
                        SoLuongBan = (short)numSoLuongBan.Value,
                        DonViTinh = txtDonViTinh.Text,
                        DonGiaBan = Convert.ToInt32(numDonGiaBan.Value),
                        ThanhTien = Convert.ToInt32(numDonGiaBan.Value * numSoLuongBan.Value)
                    };
                    hoaDonChiTiet.Add(ct);
                }
                BatTatChucNang();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvChiTietHoaDon.CurrentRow != null)
            {
                var item = dgvChiTietHoaDon.CurrentRow.DataBoundItem as DanhSachHoaDon_ChiTiet;

                if (item != null)
                {
                    var dr = MessageBox.Show($"Bạn có chắc muốn xóa vật liệu '{item.TenVatLieu}' khỏi hóa đơn?",
                                            "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (dr == DialogResult.Yes)
                    {
                        hoaDonChiTiet.Remove(item);
                        BatTatChucNang();
                    }
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một dòng để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnLuuHoaDon_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cboKhachHang.Text))
                MessageBox.Show("Vui lòng chọn khách hàng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else
            {
                if (id != 0)
                {
                    HoaDon hd = context.HoaDon.Find(id);
                    if (hd != null)
                    {
                        hd.NhanVienID = LuuThongTinDangNhap.NhanVienID;

                        hd.KhachHangID = Convert.ToInt32(cboKhachHang.SelectedValue.ToString());
                        hd.GhiChuHoaDon = txtGhiChuHoaDon.Text;
                        context.HoaDon.Update(hd);

                        var old = context.HoaDon_ChiTiet.Where(r => r.HoaDonID == id).ToList();
                        context.HoaDon_ChiTiet.RemoveRange(old);

                        foreach (var item in hoaDonChiTiet.ToList())
                        {
                            HoaDon_ChiTiet ct = new HoaDon_ChiTiet();
                            ct.HoaDonID = id;
                            ct.VatLieuID = item.VatLieuID;
                            ct.SoLuongBan = item.SoLuongBan;
                            ct.DonGiaBan = item.DonGiaBan;
                            context.HoaDon_ChiTiet.Add(ct);
                        }
                        context.SaveChanges();
                    }
                }
                else // Thêm mới hóa đơn
                {
                    HoaDon hd = new HoaDon();
                    // Lấy ID nhân viên từ class lưu trạng thái đăng nhập
                    hd.NhanVienID = LuuThongTinDangNhap.NhanVienID;

                    hd.KhachHangID = Convert.ToInt32(cboKhachHang.SelectedValue.ToString());
                    hd.NgayLap = DateTime.Now;
                    hd.GhiChuHoaDon = txtGhiChuHoaDon.Text;
                    context.HoaDon.Add(hd);
                    context.SaveChanges(); // Lưu để phát sinh HoaDonID

                    // Thêm chi tiết hóa đơn
                    foreach (var item in hoaDonChiTiet.ToList())
                    {
                        HoaDon_ChiTiet ct = new HoaDon_ChiTiet();
                        ct.HoaDonID = hd.ID;
                        ct.VatLieuID = item.VatLieuID;

                        // Gán trực tiếp đối tượng Vật Liệu để EF Core tự xử lý
                        ct.VatLieu = context.VatLieu.Find(item.VatLieuID);

                        ct.SoLuongBan = item.SoLuongBan;
                        ct.DonGiaBan = item.DonGiaBan;

                        context.HoaDon_ChiTiet.Add(ct);
                    }
                    context.SaveChanges();
                }

                MessageBox.Show("Đã lưu thành công!", "Hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
        }

        private void btnInHoaDon_Click(object sender, EventArgs e)
        {
            if (this.id != 0)
            {
                frmInHoaDon inHoaDon = new frmInHoaDon(this.id);
                inHoaDon.MdiParent = this.MdiParent; // Nếu bạn dùng Form Cha (MDI)
                inHoaDon.Show();
            }
            else
            {
                // Trường hợp hóa đơn mới chưa lưu vào DB nên chưa có ID
                MessageBox.Show("Vui lòng lưu hóa đơn trước khi thực hiện in!",
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void cboVatLieu_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboVatLieu.SelectedValue != null && int.TryParse(cboVatLieu.SelectedValue.ToString(), out int maVatLieu))
            {
                var vatLieu = context.VatLieu.Find(maVatLieu);
                if (vatLieu != null)
                {
                    numDonGiaBan.Value = vatLieu.DonGia;

                    txtDonViTinh.Text = vatLieu.DonViTinh;
                }
            }
        }

        private void dgvChiTietHoaDon_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvChiTietHoaDon.Columns[e.ColumnIndex].Name == "ThanhTien")
            {
                if (e.Value != null)
                {
                    e.Value = string.Format("{0:N0} VND", e.Value);
                    e.FormattingApplied = true;
                }
            }
        }
    }
}
