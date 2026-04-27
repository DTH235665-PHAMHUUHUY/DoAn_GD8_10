using ClosedXML.Excel;
using Microsoft.EntityFrameworkCore;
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
    public partial class frmHoaDon : Form
    {
        QLVLDbContext context = new QLVLDbContext();
        int id;

        public frmHoaDon()
        {
            InitializeComponent();
        }

        private void frmHoaDon_Load(object sender, EventArgs e)
        {
            dgvHoaDon.AutoGenerateColumns = false;
            List<DanhSachHoaDon> hd = new List<DanhSachHoaDon>();

            // Thêm các lệnh Include ở đây
            hd = context.HoaDon
                .Include(r => r.NhanVien)
                .Include(r => r.KhachHang)
                .Include(r => r.HoaDon_ChiTiet)
                .AsEnumerable()
                .Select(r => new DanhSachHoaDon
                {
                    ID = r.ID,
                    NhanVienID = r.NhanVienID,
                    HoVaTenNhanVien = r.NhanVien?.HoVaTen,
                    KhachHangID = r.KhachHangID,
                    HoVaTenKhachHang = r.KhachHang?.HoVaTen,
                    NgayLap = r.NgayLap,
                    GhiChuHoaDon = r.GhiChuHoaDon,
                    TongTienHoaDon = r.HoaDon_ChiTiet.Sum(ct => (double)ct.SoLuongBan * (double)ct.DonGiaBan),
                    TinhTrang = r.TinhTrang,
                    XemChiTiet = "Xem chi tiết"
                }).ToList();

            dgvHoaDon.DataSource = hd;
            dgvHoaDon.Columns["TongTienHoaDon"].DefaultCellStyle.Format = "N0";
            dgvHoaDon.Columns["XemChiTiet"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvHoaDon.Columns["TongTienHoaDon"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

        }

        private void btnLapHoaDon_Click(object sender, EventArgs e)
        {
            frmHoaDon_ChiTiet chiTiet = new frmHoaDon_ChiTiet();
            chiTiet.MdiParent = this.MdiParent;
            chiTiet.Show();
            this.Close();
        }

        private void btnInHoaDon_Click(object sender, EventArgs e)
        {
            if (dgvHoaDon.CurrentRow != null)
            {
                int idHD = Convert.ToInt32(dgvHoaDon.CurrentRow.Cells["ID"].Value);
                frmInHoaDon inHoaDon = new frmInHoaDon(idHD); // Truyền ID vào đây
                inHoaDon.MdiParent = this.MdiParent;
                inHoaDon.Show();
                // this.Close(); // Cân nhắc có nên đóng form danh sách không
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            // Kiểm tra tình trạng hóa đơn đang chọn
            string tinhTrang = dgvHoaDon.CurrentRow.Cells["TinhTrang"].Value?.ToString();
            if (tinhTrang == "Đã thanh toán")
            {
                MessageBox.Show("Hóa đơn đã thanh toán không được phép sửa!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Dừng lại, không chạy code phía dưới nữa
            }

            // Phần code mở form sửa cũ của bạn giữ nguyên
            id = Convert.ToInt32(dgvHoaDon.CurrentRow.Cells["ID"].Value.ToString());
            using (frmHoaDon_ChiTiet chiTiet = new frmHoaDon_ChiTiet(id))
            {
                chiTiet.ShowDialog();
                frmHoaDon_Load(sender, e); // Nhớ thêm dòng Load lại này cho đồng bộ nhé
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            // Kiểm tra tình trạng hóa đơn đang chọn
            string tinhTrang = dgvHoaDon.CurrentRow.Cells["TinhTrang"].Value?.ToString();
            if (tinhTrang == "Đã thanh toán")
            {
                MessageBox.Show("Hóa đơn đã thanh toán không được phép xóa!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Dừng lại, không hiện xác nhận xóa
            }

            // Phần code xác nhận xóa cũ của bạn giữ nguyên
            if (MessageBox.Show("Xác nhận xóa hóa đơn số " + dgvHoaDon.CurrentRow.Cells["ID"].Value.ToString() + "?", "Xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                id = Convert.ToInt32(dgvHoaDon.CurrentRow.Cells["ID"].Value.ToString());
                HoaDon hd = context.HoaDon.Find(id);
                if (hd != null)
                {
                    context.HoaDon.Remove(hd);
                }
                context.SaveChanges();
                frmHoaDon_Load(sender, e);
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string tuKhoa = textBox1.Text.Trim();

            var query = context.HoaDon
                .Include(r => r.NhanVien)
                .Include(r => r.KhachHang)
                .Include(r => r.HoaDon_ChiTiet)
                .AsQueryable();

            if (!string.IsNullOrEmpty(tuKhoa))
            {
                query = query.Where(r => r.KhachHang.HoVaTen.Contains(tuKhoa));
            }

            var hd = query.AsEnumerable().Select(r => new DanhSachHoaDon
            {
                ID = r.ID,
                NhanVienID = r.NhanVienID,
                HoVaTenNhanVien = r.NhanVien?.HoVaTen,
                KhachHangID = r.KhachHangID,
                HoVaTenKhachHang = r.KhachHang?.HoVaTen,
                NgayLap = r.NgayLap,
                GhiChuHoaDon = r.GhiChuHoaDon,
                TongTienHoaDon = r.HoaDon_ChiTiet.Sum(ct => (double)ct.SoLuongBan * (double)ct.DonGiaBan),
                TinhTrang = r.TinhTrang,
                XemChiTiet = "Xem chi tiết"
            }).ToList();

            dgvHoaDon.DataSource = hd;

            if (hd.Count == 0 && !string.IsNullOrEmpty(tuKhoa))
            {
                MessageBox.Show("Không tìm thấy hóa đơn nào của khách hàng có tên chứa: " + tuKhoa, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnXuat_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Title = "Xuất dữ liệu ra tập tin Excel";
            saveFileDialog.Filter = "Tập tin Excel|*.xls;*.xlsx";
            saveFileDialog.FileName = "HoaDon_" + DateTime.Now.ToShortDateString().Replace("/", "_") + ".xlsx";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (XLWorkbook workbook = new XLWorkbook())
                    {
                        var worksheet = workbook.Worksheets.Add("HoaDon");

                        worksheet.Cell(1, 1).Value = "ID";
                        worksheet.Cell(1, 2).Value = "Nhân viên";
                        worksheet.Cell(1, 3).Value = "Khách hàng";
                        worksheet.Cell(1, 4).Value = "Ngày lập";
                        worksheet.Cell(1, 5).Value = "Tổng tiền";
                        worksheet.Cell(1, 6).Value = "Tình trạng"; 

                        var headerRange = worksheet.Range("A1:F1");
                        headerRange.Style.Font.Bold = true;
                        headerRange.Style.Fill.BackgroundColor = XLColor.LightGray;
                        headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                        var listHoaDon = dgvHoaDon.DataSource as List<DanhSachHoaDon>;

                        if (listHoaDon != null && listHoaDon.Count > 0)
                        {
                            int currentRow = 2; 
                            foreach (var item in listHoaDon)
                            {
                                worksheet.Cell(currentRow, 1).Value = item.ID;
                                worksheet.Cell(currentRow, 2).Value = item.HoVaTenNhanVien;
                                worksheet.Cell(currentRow, 3).Value = item.HoVaTenKhachHang;

                                if (item.NgayLap != null)
                                {
                                    worksheet.Cell(currentRow, 4).Value = item.NgayLap.ToString("dd/MM/yyyy");
                                }

                                worksheet.Cell(currentRow, 5).Value = item.TongTienHoaDon;
                                worksheet.Cell(currentRow, 5).Style.NumberFormat.Format = "#,##0";

                                worksheet.Cell(currentRow, 6).Value = item.TinhTrang;

                                currentRow++;
                            }
                        }

                        worksheet.Columns().AdjustToContents();

                        workbook.SaveAs(saveFileDialog.FileName);
                        MessageBox.Show("Đã xuất dữ liệu ra tập tin Excel thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xuất dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dgvHoaDon_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            if (dgvHoaDon.Columns[e.ColumnIndex].Name == "XemChiTiet")
            {
                int idHD = Convert.ToInt32(dgvHoaDon.Rows[e.RowIndex].Cells["ID"].Value);
                frmHoaDon_ChiTiet chiTiet = new frmHoaDon_ChiTiet(idHD);
                chiTiet.MdiParent = this.MdiParent;
                chiTiet.Show();
                this.Close();

                return;
            }

            if (dgvHoaDon.Columns[e.ColumnIndex].Name == "ThanhToan")
            {
                string tinhTrangHienTai = dgvHoaDon.Rows[e.RowIndex].Cells["TinhTrang"].Value?.ToString();

                if (tinhTrangHienTai == "Đã thanh toán")
                {
                    MessageBox.Show("Hóa đơn này đã được xác nhận thanh toán trước đó.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                DialogResult dr = MessageBox.Show("Xác nhận hóa đơn này đã thanh toán?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (dr == DialogResult.Yes)
                {
                    int idHD = Convert.ToInt32(dgvHoaDon.Rows[e.RowIndex].Cells["ID"].Value);

                    //Dhùng .Include() để lấy kèm danh sách chi tiết của hóa đơn này
                    var hd = context.HoaDon
                                    .Include(h => h.HoaDon_ChiTiet)
                                    .FirstOrDefault(h => h.ID == idHD);

                    if (hd != null)
                    {
                        // 1. Cập nhật trạng thái hóa đơn
                        hd.TinhTrang = "Đã thanh toán";

                        // 2. Cập nhật trừ số lượng kho bên bảng Vật Liệu
                        if (hd.HoaDon_ChiTiet != null)
                        {
                            foreach (var chiTiet in hd.HoaDon_ChiTiet)
                            {
                                var vatLieu = context.VatLieu.Find(chiTiet.VatLieuID);

                                if (vatLieu != null)
                                {
                                    // Trừ số lượng tồn kho
                                    vatLieu.SoLuong -= chiTiet.SoLuongBan;

                                    // (Tùy chọn) Đảm bảo số lượng không bị rơi xuống âm nếu bán quá tay
                                    if (vatLieu.SoLuong < 0)
                                    {
                                        vatLieu.SoLuong = 0;
                                    }
                                }
                            }
                        }

                        // 3. Lưu tất cả thay đổi (cả Hóa Đơn và Vật Liệu) vào Database trong cùng 1 Transaction ngầm
                        context.SaveChanges();

                        MessageBox.Show("Đã xác nhận thanh toán và cập nhật lại số lượng kho thành công!", "Hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        frmHoaDon_Load(sender, e);
                    }
                }
            }
        }

        private void dgvHoaDon_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            if (dgvHoaDon.Columns[e.ColumnIndex].Name == "TongTienHoaDon")
            {
                if (e.Value != null)
                {
                    e.Value = string.Format("{0:N0} VND", e.Value);
                    e.FormattingApplied = true;
                }
            }

            if (dgvHoaDon.Columns[e.ColumnIndex].Name == "TinhTrang" && e.Value != null)
            {
                string status = e.Value.ToString();

                if (status == "Đã thanh toán")
                {
                    e.CellStyle.BackColor = Color.Green;
                    e.CellStyle.ForeColor = Color.White;
                    e.CellStyle.SelectionBackColor = Color.DarkGreen;
                }
                else if (status == "Chưa thanh toán")
                {
                    e.CellStyle.BackColor = Color.Red;
                    e.CellStyle.ForeColor = Color.White;
                    e.CellStyle.SelectionBackColor = Color.DarkRed;
                }

                e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
        }
    }
}
