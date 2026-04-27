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

namespace QuanLyVatLieuXayDung.Forms
{
    public partial class frmVatLieu : Form
    {
        QLVLDbContext context = new QLVLDbContext();
        bool xuLyThem = false;
        int id;
        string imagesFolder = Application.StartupPath.Replace("bin\\Debug\\net8.0-windows", "Images");

        public frmVatLieu()
        {
            InitializeComponent();
        }
        private void BatTatChucNang(bool giaTri)
        {
            btnLuu.Enabled = giaTri;
            btnHuyBo.Enabled = giaTri;
            cboNhaCungCap.Enabled = giaTri;
            cboLoaiVatLieu.Enabled = giaTri;
            txtTenVatLieu.Enabled = giaTri;
            numSoLuong.Enabled = giaTri;
            numDonGia.Enabled = giaTri;
            cboDonViTinh.Enabled = giaTri;
            picHinhAnh.Enabled = giaTri;

            btnDoiAnh.Enabled = giaTri;

            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
            btnNhap.Enabled = !giaTri;
            btnXuat.Enabled = !giaTri;
        }

        public void LayLoaiVatLieuVaoComboBox()
        {
            cboLoaiVatLieu.DataSource = context.LoaiVatLieu.ToList();
            cboLoaiVatLieu.ValueMember = "ID";
            cboLoaiVatLieu.DisplayMember = "TenLoai";
        }

        public void LayNhaCungCapVaoComboBox()
        {
            cboNhaCungCap.DataSource = context.NhaCungCap.ToList();
            cboNhaCungCap.ValueMember = "ID";
            cboNhaCungCap.DisplayMember = "TenNhaCungCap";
        }

        public void LayLoaiVatLieuVaoComboBoxLoc()
        {
            cboLocLoaiVatLieu.DataSource = context.LoaiVatLieu.ToList();
            cboLocLoaiVatLieu.ValueMember = "ID";
            cboLocLoaiVatLieu.DisplayMember = "TenLoai";

            cboLocLoaiVatLieu.SelectedIndex = -1;
        }

        public void LayNhaCungCapVaoComboBoxLoc()
        {
            cboLocNhaCungCap.DataSource = context.NhaCungCap.ToList();
            cboLocNhaCungCap.ValueMember = "ID";
            cboLocNhaCungCap.DisplayMember = "TenNhaCungCap";

            cboLocNhaCungCap.SelectedIndex = -1;
        }

        private void frmVatLieu_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);

            numSoLuong.ThousandsSeparator = true;
            numDonGia.ThousandsSeparator = true;

            LayLoaiVatLieuVaoComboBox();
            LayNhaCungCapVaoComboBox();

            LayLoaiVatLieuVaoComboBoxLoc();
            LayNhaCungCapVaoComboBoxLoc();

            dgvVatLieu.AutoGenerateColumns = false;
            List<DanhSachSanPham> sp = new List<DanhSachSanPham>();
            sp = context.VatLieu.Select(r => new DanhSachSanPham
            {
                ID = r.ID,
                LoaiVatLieuID = r.LoaiVatLieuID,
                TenLoai = r.LoaiVatLieu.TenLoai,
                NhaCungCapID = r.NhaCungCapID,
                TenNhaCungCap = r.NhaCungCap.TenNhaCungCap,
                TenVatLieu = r.TenVatLieu,
                SoLuong = r.SoLuong,
                DonViTinh = r.DonViTinh,
                DonGia = r.DonGia,
                HinhAnh = r.HinhAnh
            }).ToList();
            BindingSource bindingSource = new BindingSource();
            bindingSource.DataSource = sp;
            cboLoaiVatLieu.DataBindings.Clear();
            cboLoaiVatLieu.DataBindings.Add("SelectedValue", bindingSource, "LoaiVatLieuID", false, DataSourceUpdateMode.Never);

            cboNhaCungCap.DataBindings.Clear();
            cboNhaCungCap.DataBindings.Add("SelectedValue", bindingSource, "NhaCungCapID", false, DataSourceUpdateMode.Never);

            cboDonViTinh.DataBindings.Clear();
            cboDonViTinh.DataBindings.Add("Text", bindingSource, "DonViTinh", false, DataSourceUpdateMode.Never);

            txtTenVatLieu.DataBindings.Clear();
            txtTenVatLieu.DataBindings.Add("Text", bindingSource, "TenVatLieu", false, DataSourceUpdateMode.Never);

            numSoLuong.DataBindings.Clear();
            numSoLuong.DataBindings.Add("Value", bindingSource, "SoLuong", false, DataSourceUpdateMode.Never);

            numDonGia.DataBindings.Clear();
            numDonGia.DataBindings.Add("Value", bindingSource, "DonGia", false, DataSourceUpdateMode.Never);

            picHinhAnh.DataBindings.Clear();
            Binding hinhAnh = new Binding("ImageLocation", bindingSource, "HinhAnh");
            hinhAnh.Format += (s, e) =>
            {
                if (e.Value != null)
                    e.Value = Path.Combine(imagesFolder, e.Value.ToString());
            };
            picHinhAnh.DataBindings.Add(hinhAnh);
            dgvVatLieu.DataSource = bindingSource;

            dgvVatLieu.Columns["DonGia"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgvVatLieu.Columns["SoLuong"].DefaultCellStyle.Format = "N0";
            dgvVatLieu.Columns["DonGia"].DefaultCellStyle.Format = "N0";
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);
            cboLoaiVatLieu.Text = "";
            cboNhaCungCap.Text = "";
            cboDonViTinh.Text = "";
            txtTenVatLieu.Clear();
            numSoLuong.Value = 0;
            numDonGia.Value = 0;
            picHinhAnh.Image = null;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            xuLyThem = false;
            BatTatChucNang(true);
            id = Convert.ToInt32(dgvVatLieu.CurrentRow.Cells["ID"].Value.ToString());
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cboLoaiVatLieu.Text))
                MessageBox.Show("Vui lòng chọn loại vật liệu.");
            else if (string.IsNullOrWhiteSpace(cboNhaCungCap.Text))
                MessageBox.Show("Vui lòng chọn nhà cung cấp.");
            else if (string.IsNullOrWhiteSpace(txtTenVatLieu.Text))
                MessageBox.Show("Vui lòng nhập tên vật liệu.");
            else if (numSoLuong.Value <= 0)
                MessageBox.Show("Số lượng phải > 0.");
            else if (numDonGia.Value <= 0)
                MessageBox.Show("Đơn giá phải > 0.");
            else
            {
                string tenAnh = picHinhAnh.ImageLocation != null ? Path.GetFileName(picHinhAnh.ImageLocation) : null;

                if (xuLyThem)
                {
                    VatLieu sp = new VatLieu();
                    sp.LoaiVatLieuID = (int)cboLoaiVatLieu.SelectedValue;
                    sp.NhaCungCapID = (int)cboNhaCungCap.SelectedValue;
                    sp.TenVatLieu = txtTenVatLieu.Text;
                    sp.DonGia = (int)numDonGia.Value;
                    sp.SoLuong = (int)numSoLuong.Value;
                    sp.DonViTinh = cboDonViTinh.Text;
                    sp.HinhAnh = tenAnh;

                    context.VatLieu.Add(sp);
                }
                else
                {
                    VatLieu sp = context.VatLieu.Find(id);
                    if (sp != null)
                    {
                        sp.LoaiVatLieuID = (int)cboLoaiVatLieu.SelectedValue;
                        sp.NhaCungCapID = (int)cboNhaCungCap.SelectedValue;
                        sp.TenVatLieu = txtTenVatLieu.Text;
                        sp.DonGia = (int)numDonGia.Value;
                        sp.SoLuong = (int)numSoLuong.Value;
                        sp.DonViTinh = cboDonViTinh.Text;
                        sp.HinhAnh = tenAnh;
                    }
                }

                context.SaveChanges();
                frmVatLieu_Load(sender, e);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Xác nhận xóa sản phẩm " + txtTenVatLieu.Text + "?", "Xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                id = Convert.ToInt32(dgvVatLieu.CurrentRow.Cells["ID"].Value.ToString());

                VatLieu sp = context.VatLieu.Find(id);
                if (sp != null)
                {
                    context.VatLieu.Remove(sp);
                }
                context.SaveChanges();
                frmVatLieu_Load(sender, e);
            }
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmVatLieu_Load(sender, e);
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
                            if (firstRow)
                            {
                                readRange = string.Format("{0}:{1}", 1, row.LastCellUsed().Address.ColumnNumber);
                                foreach (IXLCell cell in row.Cells(readRange))
                                {
                                    table.Columns.Add(cell.Value.ToString());
                                }
                                firstRow = false;
                            }
                            else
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
                            VatLieu sp = new VatLieu();
                            sp.LoaiVatLieuID = Convert.ToInt32(r["LoaiVatLieuID"]);
                            sp.NhaCungCapID = Convert.ToInt32(r["NhaCungCapID"]);
                            sp.TenVatLieu = r["TenVatLieu"].ToString();
                            sp.SoLuong = Convert.ToInt32(r["SoLuong"]);
                            sp.DonViTinh = r["DonViTinh"].ToString();
                            sp.DonGia = Convert.ToInt32(r["DonGia"]);
                            sp.HinhAnh = r["HinhAnh"].ToString();

                            context.VatLieu.Add(sp);
                        }
                        context.SaveChanges();
                        MessageBox.Show("Đã nhập thành công " + table.Rows.Count + " dòng.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        frmVatLieu_Load(sender, e);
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
            saveFileDialog.FileName = "VatLieu_" + DateTime.Now.ToShortDateString().Replace("/", "_") + ".xlsx";
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable table = new DataTable();
                    table.Columns.AddRange(new DataColumn[] {
                        new DataColumn("ID", typeof(int)),
                        new DataColumn("LoaiVatLieuID", typeof(int)),
                        new DataColumn("NhaCungCapID", typeof(int)),
                        new DataColumn("TenVatLieu", typeof(string)),
                        new DataColumn("SoLuong", typeof(int)),
                        new DataColumn("DonViTinh", typeof(string)),
                        new DataColumn("DonGia", typeof(int)),
                        new DataColumn("HinhAnh", typeof(string))
                    });

                    var vatLieuList = context.VatLieu.ToList();
                    if (vatLieuList != null)
                    {
                        foreach (var p in vatLieuList)
                        {
                            table.Rows.Add(p.ID, p.LoaiVatLieuID, p.NhaCungCapID, p.TenVatLieu, p.SoLuong, p.DonViTinh, p.DonGia, p.HinhAnh);
                        }
                    }

                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add(table, "VatLieu");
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

        private void btnDoiAnh_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.jpg;*.png;*.jpeg";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                // 1. Kiểm tra xem thư mục đích có tồn tại không, nếu không thì tạo mới
                if (!Directory.Exists(imagesFolder))
                {
                    Directory.CreateDirectory(imagesFolder);
                }

                string fileName = Path.GetFileName(ofd.FileName);
                string destPath = Path.Combine(imagesFolder, fileName);

                // 2. Thực hiện copy ảnh
                File.Copy(ofd.FileName, destPath, true);

                picHinhAnh.ImageLocation = destPath;
            }
        }

        private void dgvVatLieu_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvVatLieu.Columns[e.ColumnIndex].Name == "HinhAnh")
            {
                if (e.Value != null)
                {
                    string imagePath = Path.Combine(imagesFolder, e.Value.ToString());

                    if (File.Exists(imagePath))
                    {
                        Image img = Image.FromFile(imagePath);
                        e.Value = new Bitmap(img, 24, 24);
                    }
                }
            }

            if (dgvVatLieu.Columns[e.ColumnIndex].Name == "DonGia")
            {
                if (e.Value != null)
                {
                    e.Value = string.Format("{0:N0} VND", e.Value);
                    e.FormattingApplied = true;
                }
            }
        }

        private void btnTaiAnh_Click(object sender, EventArgs e)
        {
            if (picHinhAnh.Image == null || string.IsNullOrEmpty(picHinhAnh.ImageLocation))
            {
                MessageBox.Show("Không tìm thấy ảnh của vật liệu này để tải về!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Title = "Chọn nơi lưu ảnh vật liệu";

            string fileNameGoc = Path.GetFileName(picHinhAnh.ImageLocation);
            sfd.FileName = fileNameGoc;

            sfd.Filter = "Image Files|*.jpg;*.png;*.jpeg;*.bmp";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    File.Copy(picHinhAnh.ImageLocation, sfd.FileName, true);

                    MessageBox.Show("Đã tải ảnh về máy thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi tải ảnh: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnLoc_Click(object sender, EventArgs e)
        {
            var query = context.VatLieu.AsQueryable();

            if (cboLocLoaiVatLieu.SelectedValue != null && cboLocLoaiVatLieu.SelectedIndex != -1)
            {
                int maLoai = Convert.ToInt32(cboLocLoaiVatLieu.SelectedValue);
                query = query.Where(x => x.LoaiVatLieuID == maLoai);
            }

            if (cboLocNhaCungCap.SelectedValue != null && cboLocNhaCungCap.SelectedIndex != -1)
            {
                int maNCC = Convert.ToInt32(cboLocNhaCungCap.SelectedValue);
                query = query.Where(x => x.NhaCungCapID == maNCC);
            }

            if (!string.IsNullOrWhiteSpace(txtLocDonGia.Text))
            {
                string donGiaStr = txtLocDonGia.Text.Replace(".", "").Replace(",", "").Trim();

                if (int.TryParse(donGiaStr, out int donGiaLoc))
                {
                    query = query.Where(x => x.DonGia == donGiaLoc);
                }
            }

            if (radLonHon100.Checked)
            {
                query = query.Where(x => x.SoLuong > 100);
            }
            else if (radNhoHon100.Checked)
            {
                query = query.Where(x => x.SoLuong < 100);
            }

            var ketQuaLoc = query.Select(r => new DanhSachSanPham
            {
                ID = r.ID,
                LoaiVatLieuID = r.LoaiVatLieuID,
                TenLoai = r.LoaiVatLieu.TenLoai,
                NhaCungCapID = r.NhaCungCapID,
                TenNhaCungCap = r.NhaCungCap.TenNhaCungCap,
                TenVatLieu = r.TenVatLieu,
                SoLuong = r.SoLuong,
                DonViTinh = r.DonViTinh,
                DonGia = r.DonGia,
                HinhAnh = r.HinhAnh
            }).ToList();

            BindingSource bindingSourceLoc = new BindingSource();
            bindingSourceLoc.DataSource = ketQuaLoc;
            dgvVatLieu.DataSource = bindingSourceLoc;

            if (ketQuaLoc.Count == 0)
            {
                MessageBox.Show("Không tìm thấy vật liệu nào thỏa mãn điều kiện lọc!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void frmVatLieu_KeyDown(object sender, KeyEventArgs e)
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
