using ClosedXML.Excel;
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

namespace QuanLyVatLieuXayDung.Forms
{
    public partial class frmLoaiVatLieu : Form
    {
        QLVLDbContext context = new QLVLDbContext();
        bool xuLyThem = false;
        int id;

        public frmLoaiVatLieu()
        {
            InitializeComponent();
        }
        private void BatTatChucNang(bool giaTri)
        {
            btnLuu.Enabled = giaTri;
            btnHuyBo.Enabled = giaTri;
            txtTenLoai.Enabled = giaTri;
            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
        }

        private void frmLoaiVatLieu_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);
            List<LoaiVatLieu> lsp = new List<LoaiVatLieu>();
            lsp = context.LoaiVatLieu.ToList();
            BindingSource bindingSource = new BindingSource();
            bindingSource.DataSource = lsp;
            txtTenLoai.DataBindings.Clear();
            txtTenLoai.DataBindings.Add("Text", bindingSource, "TenLoai", false, DataSourceUpdateMode.Never);
            dgvLoaiVatLieu.DataSource = bindingSource;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);
            txtTenLoai.Clear();
            txtTenLoai.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            xuLyThem = false;
            BatTatChucNang(true);
            id = Convert.ToInt32(dgvLoaiVatLieu.CurrentRow.Cells["ID"].Value.ToString());
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenLoai.Text))
                MessageBox.Show("Vui lòng nhập tên loại sản phẩm?", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else
            {
                if (xuLyThem)
                {
                    LoaiVatLieu lsp = new LoaiVatLieu();
                    lsp.TenLoai = txtTenLoai.Text;
                    context.LoaiVatLieu.Add(lsp);
                    context.SaveChanges();
                }
                else
                {
                    LoaiVatLieu lsp = context.LoaiVatLieu.Find(id);
                    if (lsp != null)
                    {
                        lsp.TenLoai = txtTenLoai.Text;
                        context.LoaiVatLieu.Update(lsp);
                        context.SaveChanges();
                    }
                }
                frmLoaiVatLieu_Load(sender, e);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            id = Convert.ToInt32(dgvLoaiVatLieu.CurrentRow.Cells["ID"].Value);

            var l = context.LoaiVatLieu.Find(id);
            if (l != null)
            {
                context.LoaiVatLieu.Remove(l);
                context.SaveChanges();
            }

            frmLoaiVatLieu_Load(sender, e);
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            BatTatChucNang(false);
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
                            // Đọc dòng tiêu đề (dòng đầu tiên)
                            if (firstRow)
                            {
                                readRange = string.Format("{0}:{1}", 1, row.LastCellUsed().Address.ColumnNumber);
                                foreach (IXLCell cell in row.Cells(readRange))
                                    table.Columns.Add(cell.Value.ToString());
                                firstRow = false;
                            }
                            else // Đọc các dòng nội dung (các dòng tiếp theo)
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
                        if (table.Rows.Count > 0)
                        {
                            foreach (DataRow r in table.Rows)
                            {
                                LoaiVatLieu lsp = new LoaiVatLieu();
                                lsp.TenLoai = r["TenLoai"].ToString();
                                context.LoaiVatLieu.Add(lsp);
                            }
                            context.SaveChanges();
                            MessageBox.Show("Đã nhập thành công " + table.Rows.Count + " dòng.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            frmLoaiVatLieu_Load(sender, e);
                        }
                        if (firstRow)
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
            saveFileDialog.FileName = "LoaiVatLieu_" + DateTime.Now.ToShortDateString().Replace("/", "_") + ".xlsx";
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable table = new DataTable();
                    table.Columns.AddRange(new DataColumn[2] { new DataColumn("ID", typeof(int)), new DataColumn("TenLoai", typeof(string)) });
                    var loaiVatlLieu = context.LoaiVatLieu.ToList();
                    if (loaiVatlLieu != null)
                    {
                        foreach (var p in loaiVatlLieu)
                            table.Rows.Add(p.ID, p.TenLoai);
                    }
                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add(table, "LoaiVatLieu");
                        sheet.Columns().AdjustToContents();
                        wb.SaveAs(saveFileDialog.FileName);
                        MessageBox.Show("Đã xuất dữ liệu ra tập tin Excel thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtTimKiem.Text.Trim().ToLower();

            var ketQua = context.LoaiVatLieu
                        .Where(x => x.TenLoai.ToLower().Contains(tuKhoa))
                        .ToList();

            BindingSource bs = new BindingSource();
            bs.DataSource = ketQua;

            dgvLoaiVatLieu.DataSource = bs;

            txtTenLoai.DataBindings.Clear();
            txtTenLoai.DataBindings.Add("Text", bs, "TenLoai", false, DataSourceUpdateMode.Never);
        }

        private void frmLoaiVatLieu_KeyDown(object sender, KeyEventArgs e)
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
