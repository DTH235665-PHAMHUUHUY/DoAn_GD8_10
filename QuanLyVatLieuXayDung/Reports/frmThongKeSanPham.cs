using Microsoft.Reporting.WinForms;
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

namespace QuanLyVatLieuXayDung.Reports
{
    public partial class frmThongKeSanPham : Form
    {
        QLVLDbContext context = new QLVLDbContext();
        QLVLDataSet.DanhSachSanPhamDataTable danhSachSanPhamDataTable = new QLVLDataSet.DanhSachSanPhamDataTable();
        string reportsFolder = Application.StartupPath.Replace("bin\\Debug\\net8.0-windows", "Reports");

        public frmThongKeSanPham()
        {
            InitializeComponent();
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

        private void frmThongKeSanPham_Load(object sender, EventArgs e)
        {
            LayLoaiVatLieuVaoComboBox();
            LayNhaCungCapVaoComboBox();

            var danhSachSanPham = context.VatLieu.Select(r => new DanhSachSanPham
            {
                ID = r.ID,
                NhaCungCapID = r.NhaCungCapID,
                TenNhaCungCap = r.NhaCungCap.TenNhaCungCap,
                LoaiVatLieuID = r.LoaiVatLieuID,
                TenLoai = r.LoaiVatLieu.TenLoai,
                TenVatLieu = r.TenVatLieu,
                DonGia = r.DonGia,
                SoLuong = r.SoLuong,
                DonViTinh = r.DonViTinh,
                HinhAnh = r.HinhAnh
            }).ToList();
            danhSachSanPhamDataTable.Clear();
            foreach (var row in danhSachSanPham)
            {
                danhSachSanPhamDataTable.AddDanhSachSanPhamRow(row.ID,
                row.NhaCungCapID,
                row.TenNhaCungCap,
                row.LoaiVatLieuID,
                row.TenLoai,
                row.TenVatLieu,
                row.DonGia,
                row.SoLuong,
                row.DonViTinh,
                row.HinhAnh);
            }
            ReportDataSource reportDataSource = new ReportDataSource();
            reportDataSource.Name = "DanhSachSanPham";
            reportDataSource.Value = danhSachSanPhamDataTable;
            reportViewer1.LocalReport.DataSources.Clear();
            reportViewer1.LocalReport.DataSources.Add(reportDataSource);
            reportViewer1.LocalReport.ReportPath = Path.Combine(reportsFolder, "rptThongKeSanPham.rdlc");

            ReportParameter reportParameter = new ReportParameter("MoTaKetQuaHienThi", "(Tất cả sản phẩm)");
            reportViewer1.LocalReport.SetParameters(reportParameter);

            reportViewer1.SetDisplayMode(DisplayMode.PrintLayout);
            reportViewer1.ZoomMode = ZoomMode.Percent;
            reportViewer1.ZoomPercent = 100;
            reportViewer1.RefreshReport();

        }

        private void btnLoc_Click(object sender, EventArgs e)
        {
            if (cboNhaCungCap.Text == "" && cboLoaiVatLieu.Text == "")
            {
                // Nếu cả 2 ComboBox đều bỏ trống thì hiển thị tất cả
                frmThongKeSanPham_Load(sender, e);
            }
            else
            {
                var danhSachSanPham = context.VatLieu.Select(r => new DanhSachSanPham
                {
                    ID = r.ID,
                    NhaCungCapID = r.NhaCungCapID,
                    TenNhaCungCap = r.NhaCungCap.TenNhaCungCap,
                    LoaiVatLieuID = r.LoaiVatLieuID,
                    TenLoai = r.LoaiVatLieu.TenLoai,
                    TenVatLieu = r.TenVatLieu,
                    DonGia = r.DonGia,
                    SoLuong = r.SoLuong,
                    DonViTinh = r.DonViTinh,
                    HinhAnh = r.HinhAnh
                });
                string nhaCungCap = null;
                string loaiVatLieu = null;
                if (cboNhaCungCap.Text != "")
                {
                    int nhaCungCapID = Convert.ToInt32(cboNhaCungCap.SelectedValue.ToString());
                    nhaCungCap = "Nhà cung cấp: " + cboNhaCungCap.Text;
                    danhSachSanPham = danhSachSanPham.Where(r => r.NhaCungCapID == nhaCungCapID);
                }
                if (cboLoaiVatLieu.Text != "")
                {
                    int loaiVatLieuID = Convert.ToInt32(cboLoaiVatLieu.SelectedValue.ToString());
                    loaiVatLieu = "Phân loại: " + cboLoaiVatLieu.Text;
                    danhSachSanPham = danhSachSanPham.Where(r => r.LoaiVatLieuID == loaiVatLieuID);
                }
                danhSachSanPhamDataTable.Clear();
                foreach (var row in danhSachSanPham)
                {
                    danhSachSanPhamDataTable.AddDanhSachSanPhamRow(row.ID,
                    row.NhaCungCapID,
                    row.TenNhaCungCap,
                    row.LoaiVatLieuID,
                    row.TenLoai,
                    row.TenVatLieu,
                    row.DonGia,
                    row.SoLuong,
                    row.DonViTinh,
                    row.HinhAnh);
                }
                ReportDataSource reportDataSource = new ReportDataSource();
                reportDataSource.Name = "DanhSachSanPham";
                reportDataSource.Value = danhSachSanPhamDataTable;
                reportViewer1.LocalReport.DataSources.Clear();
                reportViewer1.LocalReport.DataSources.Add(reportDataSource);
                reportViewer1.LocalReport.ReportPath = Path.Combine(reportsFolder, "rptThongKeSanPham.rdlc"); ReportParameter reportParameter = new ReportParameter("MoTaKetQuaHienThi", "(" + nhaCungCap + " - " + loaiVatLieu + ")");
                reportViewer1.LocalReport.SetParameters(reportParameter);
                reportViewer1.SetDisplayMode(DisplayMode.PrintLayout);
                reportViewer1.ZoomMode = ZoomMode.Percent;
                reportViewer1.ZoomPercent = 100;
                reportViewer1.RefreshReport();
            }
        }
    }
}
