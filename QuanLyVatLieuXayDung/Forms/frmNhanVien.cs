using ClosedXML.Excel;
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
    public partial class frmNhanVien : Form
    {
        QLVLDbContext context = new QLVLDbContext();
        bool xuLyThem = false;
        int id;

        public frmNhanVien()
        {
            InitializeComponent();
        }
        private void BatTatChucNang(bool giaTri)
        {
            btnLuu.Enabled = giaTri;
            btnHuyBo.Enabled = giaTri;
            txtHoVaTen.Enabled = giaTri;
            txtDienThoai.Enabled = giaTri;
            txtDiaChi.Enabled = giaTri;
            txtTenDangNhap.Enabled = giaTri;
            txtMatKhau.Enabled = giaTri;
            cboQuyenHan.Enabled = giaTri;
            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
            btnTimKiem.Enabled = !giaTri;
            btnNhap.Enabled = !giaTri;
            btnXuat.Enabled = !giaTri;
        }

        private void frmNhanVien_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);
            dgvNhanVien.AutoGenerateColumns = false;
            List<NhanVien> nv = new List<NhanVien>(); nv = context.NhanVien.ToList();
            BindingSource bindingSource = new BindingSource();
            bindingSource.DataSource = nv;

            txtHoVaTen.DataBindings.Clear();
            txtHoVaTen.DataBindings.Add("Text", bindingSource, "HoVaTen", false, DataSourceUpdateMode.Never);

            txtTenDangNhap.DataBindings.Clear();
            txtTenDangNhap.DataBindings.Add("Text", bindingSource, "TenDangNhap", false, DataSourceUpdateMode.Never);

            txtDiaChi.DataBindings.Clear();
            txtDiaChi.DataBindings.Add("Text", bindingSource, "DiaChi", false, DataSourceUpdateMode.Never);

            txtDienThoai.DataBindings.Clear();
            txtDienThoai.DataBindings.Add("Text", bindingSource, "DienThoai", false, DataSourceUpdateMode.Never);

            cboQuyenHan.DataBindings.Clear();
            cboQuyenHan.DataBindings.Add("SelectedIndex", bindingSource, "QuyenHan", false, DataSourceUpdateMode.Never);

            dgvNhanVien.DataSource = bindingSource;
            dgvNhanVien.Columns["TrangThai"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);
            txtHoVaTen.Clear();
            txtDienThoai.Clear();
            txtDiaChi.Clear();
            txtTenDangNhap.Clear();
            txtMatKhau.Clear();
            cboQuyenHan.Text = "";
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            xuLyThem = false;
            BatTatChucNang(true);
            id = Convert.ToInt32(dgvNhanVien.CurrentRow.Cells["ID"].Value.ToString());
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtHoVaTen.Text) ||
               string.IsNullOrWhiteSpace(txtDienThoai.Text) ||
               string.IsNullOrWhiteSpace(txtTenDangNhap.Text) ||
               string.IsNullOrWhiteSpace(cboQuyenHan.Text))
            {
                MessageBox.Show("Vui lòng điền đầy đủ các thông tin bắt buộc (*)", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Kiểm tra độ dài số điện thoại (Phải đủ 10 số)
            string phoneInput = txtDienThoai.Text.Replace(".", "").Trim();
            if (phoneInput.Length != 10)
            {
                MessageBox.Show("Số điện thoại phải có đúng 10 chữ số!", "Lỗi định dạng", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtDienThoai.Focus();
                return;
            }

            // Định dạng số điện thoại thành 000.000.0000
            string phoneFormatted = phoneInput.Insert(3, ".").Insert(7, ".");

            try
            {
                if (xuLyThem)
                {
                    // Kiểm tra mật khẩu khi thêm mới
                    if (string.IsNullOrWhiteSpace(txtMatKhau.Text))
                    {
                        MessageBox.Show("Nhân viên mới bắt buộc phải có mật khẩu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    NhanVien nv = new NhanVien();
                    nv.HoVaTen = txtHoVaTen.Text.Trim();
                    nv.DienThoai = phoneFormatted; // Lưu số có dấu chấm
                    nv.DiaChi = txtDiaChi.Text.Trim();
                    nv.TenDangNhap = txtTenDangNhap.Text.Trim();
                    nv.MatKhau = BC.HashPassword(txtMatKhau.Text);
                    nv.QuyenHan = cboQuyenHan.SelectedIndex == 0; // Index 0 là Quản trị (true)

                    context.NhanVien.Add(nv);
                }
                else
                {
                    NhanVien nv = context.NhanVien.Find(id);
                    if (nv != null)
                    {
                        nv.HoVaTen = txtHoVaTen.Text.Trim();
                        nv.DienThoai = phoneFormatted;
                        nv.DiaChi = txtDiaChi.Text.Trim();
                        nv.TenDangNhap = txtTenDangNhap.Text.Trim();
                        nv.QuyenHan = cboQuyenHan.SelectedIndex == 0;
                        // Xử lý mật khẩu khi sửa
                        if (!string.IsNullOrEmpty(txtMatKhau.Text))
                        {
                            nv.MatKhau = BC.HashPassword(txtMatKhau.Text);
                        }

                        context.NhanVien.Update(nv);
                    }
                }

                context.SaveChanges();
                MessageBox.Show("Đã lưu thông tin nhân viên thành công!", "Thành công");
                frmNhanVien_Load(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hệ thống: " + ex.Message);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {

            if (MessageBox.Show("Xác nhận xóa nhân viên " + txtHoVaTen.Text + "?", "Xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                id = Convert.ToInt32(dgvNhanVien.CurrentRow.Cells["ID"].Value.ToString());
                NhanVien nv = context.NhanVien.Find(id);
                if (nv != null)
                {
                    context.NhanVien.Remove(nv);
                }
                context.SaveChanges();
                frmNhanVien_Load(sender, e);
            }
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmNhanVien_Load(sender, e);
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {

        }

        private void btnNhap_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "Nhập dữ liệu từ tập tin Excel";
            openFileDialog.Filter = "Tập tin Excel|*.xls;*.xlsx";
            openFileDialog.Multiselect = false;
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable table = new DataTable();
                    using (XLWorkbook workbook = new XLWorkbook(openFileDialog.FileName))
                    {
                        IXLWorksheet worksheet = workbook.Worksheet(1);
                        bool firstRow = true;
                        string readRange = "1:1";

                        foreach (IXLRow row in worksheet.RowsUsed())
                        {
                            if (firstRow) // Đọc dòng tiêu đề
                            {
                                readRange = string.Format("{0}:{1}", 1, row.LastCellUsed().Address.ColumnNumber);
                                foreach (IXLCell cell in row.Cells(readRange))
                                {
                                    table.Columns.Add(cell.Value.ToString());
                                }
                                firstRow = false;
                            }
                            else // Đọc các dòng nội dung
                            {
                                table.Rows.Add();
                                int cellIndex = 0;
                                foreach (IXLCell cell in row.Cells(readRange))
                                {
                                    table.Rows[table.Rows.Count - 1][cellIndex] = cell.Value.ToString();
                                    cellIndex++;
                                }
                            }
                        }
                    }

                    if (table.Rows.Count > 0)
                    {
                        foreach (DataRow r in table.Rows)
                        {
                            NhanVien nv = new NhanVien();
                            nv.HoVaTen = r["HoVaTen"].ToString();
                            nv.DienThoai = r["DienThoai"].ToString();
                            nv.DiaChi = r["DiaChi"].ToString();
                            nv.TenDangNhap = r["TenDangNhap"].ToString();

                            // Mã hóa mật khẩu khi nhập từ Excel để đảm bảo bảo mật
                            nv.MatKhau = BC.HashPassword(r["MatKhau"].ToString());

                            // Quyền hạn xử lý thành bool (True/False hoặc 1/0 từ Excel)
                            nv.QuyenHan = Convert.ToBoolean(r["QuyenHan"]);

                            context.NhanVien.Add(nv);
                        }
                        context.SaveChanges();
                        MessageBox.Show("Đã nhập thành công " + table.Rows.Count + " dòng.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        frmNhanVien_Load(sender, e);
                    }
                    else
                    {
                        MessageBox.Show("Tập tin Excel rỗng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
        }

        private void btnXuat_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Title = "Xuất dữ liệu ra tập tin Excel";
            saveFileDialog.Filter = "Tập tin Excel|*.xls;*.xlsx";
            saveFileDialog.FileName = "NhanVien_" + DateTime.Now.ToShortDateString().Replace("/", "_") + ".xlsx";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable table = new DataTable();
                    table.Columns.AddRange(new DataColumn[] {
                new DataColumn("ID", typeof(int)),
                new DataColumn("HoVaTen", typeof(string)),
                new DataColumn("DienThoai", typeof(string)),
                new DataColumn("DiaChi", typeof(string)),
                new DataColumn("TenDangNhap", typeof(string)),
                new DataColumn("QuyenHan", typeof(bool))
            });

                    var nhanVienList = context.NhanVien.ToList();
                    if (nhanVienList != null)
                    {
                        foreach (var p in nhanVienList)
                        {
                            table.Rows.Add(p.ID, p.HoVaTen, p.DienThoai, p.DiaChi, p.TenDangNhap, p.QuyenHan);
                        }
                    }

                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add(table, "NhanVien");
                        sheet.Columns().AdjustToContents();
                        wb.SaveAs(saveFileDialog.FileName);
                        MessageBox.Show("Đã xuất dữ liệu ra tập tin Excel thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
        }

        private void txtDienThoai_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void dgvNhanVien_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            // 1. Kiểm tra xem có nhấn đúng cột nút "Trạng thái" không
            if (dgvNhanVien.Columns[e.ColumnIndex].Name == "btnDoiTrangThai")
            {
                // 2. Lấy ID nhân viên từ dòng hiện tại
                int idNV = Convert.ToInt32(dgvNhanVien.Rows[e.RowIndex].Cells["ID"].Value);

                try
                {
                    // 3. Tìm nhân viên trong Database
                    var nv = context.NhanVien.Find(idNV);

                    if (nv != null)
                    {
                        // 4. LOGIC ĐỔI TRẠNG THÁI (Toggle)
                        // Nếu đang là "Đang làm" thì đổi thành "Đang nghỉ" và ngược lại
                        if (nv.TrangThai == "Đang làm")
                        {
                            nv.TrangThai = "Đang nghỉ";
                        }
                        else
                        {
                            nv.TrangThai = "Đang làm";
                        }

                        // 5. Lưu vào Database
                        context.SaveChanges();

                        // 6. Thông báo và Load lại lưới để cập nhật giao diện
                        MessageBox.Show($"Đã đổi trạng thái nhân viên {nv.HoVaTen} thành: {nv.TrangThai}", "Thông báo");
                        frmNhanVien_Load(sender, e);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi đổi trạng thái: " + ex.Message);
                }
            }
        }

        private void dgvNhanVien_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvNhanVien.Columns[e.ColumnIndex].Name == "TrangThai" && e.Value != null)
            {
                string status = e.Value.ToString();

                // 2. Kiểm tra giá trị và tô màu nền
                if (status == "Đang làm")
                {
                    e.CellStyle.BackColor = Color.Green;   // Nền xanh
                    e.CellStyle.ForeColor = Color.White;   // Chữ trắng cho dễ đọc
                }
                else if (status == "Đang nghỉ")
                {
                    e.CellStyle.BackColor = Color.Red;     // Nền đỏ
                    e.CellStyle.ForeColor = Color.White;   // Chữ trắng
                }
            }
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            string tenCanTim = txtTimTen.Text.Trim().ToLower();
            string diaChiCanTim = txtTimDiaChi.Text.Trim().ToLower();

            var query = context.NhanVien.AsQueryable();

            if (!string.IsNullOrEmpty(tenCanTim))
            {
                query = query.Where(nv => nv.HoVaTen.ToLower().Contains(tenCanTim));
            }
            if (!string.IsNullOrEmpty(diaChiCanTim))
            {
                query = query.Where(nv => nv.DiaChi.ToLower().Contains(diaChiCanTim));
            }

            List<NhanVien> ketQuaTimKiem = query.ToList();

            BindingSource bindingSource = new BindingSource();
            bindingSource.DataSource = ketQuaTimKiem;

            txtHoVaTen.DataBindings.Clear();
            txtDienThoai.DataBindings.Clear();
            txtDiaChi.DataBindings.Clear();

            txtHoVaTen.DataBindings.Add("Text", bindingSource, "HoVaTen", false, DataSourceUpdateMode.Never);
            txtDienThoai.DataBindings.Add("Text", bindingSource, "DienThoai", false, DataSourceUpdateMode.Never);
            txtDiaChi.DataBindings.Add("Text", bindingSource, "DiaChi", false, DataSourceUpdateMode.Never);

            dgvNhanVien.DataSource = bindingSource;

            if (ketQuaTimKiem.Count == 0)
            {
                MessageBox.Show("Không tìm thấy khách hàng nào khớp với thông tin tìm kiếm!",
                                "Kết quả tìm kiếm", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void frmNhanVien_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnLuu.PerformClick();
                e.SuppressKeyPress = true;
            }

            // DELETE → Xóa
            if (e.KeyCode == Keys.Delete)
            {
                btnXoa.PerformClick();
            }

            // ESC → Hủy
            if (e.KeyCode == Keys.Escape)
            {
                btnHuyBo.PerformClick();
            }

            // Ctrl + S → Lưu
            if (e.Control && e.KeyCode == Keys.S)
            {
                btnLuu.PerformClick();
            }

            // Ctrl + N → Thêm mới
            if (e.Control && e.KeyCode == Keys.N)
            {
                btnThem.PerformClick();
            }
        }
    }
}
