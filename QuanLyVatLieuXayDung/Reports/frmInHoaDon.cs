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
using Microsoft.EntityFrameworkCore;

namespace QuanLyVatLieuXayDung.Reports
{
    public partial class frmInHoaDon : Form
    {
        QLVLDbContext context = new QLVLDbContext();
        QLVLDataSet.DanhSachHoaDon_ChiTietDataTable danhSachHoaDon_ChiTietDataTable = new QLVLDataSet.DanhSachHoaDon_ChiTietDataTable();
        string reportsFolder = Application.StartupPath.Replace("bin\\Debug\\net8.0-windows", "Reports");
        int id;

        public frmInHoaDon(int maHoaDon = 0)
        {
            InitializeComponent();
            id = maHoaDon;
        }

        private void frmInHoaDon_Load(object sender, EventArgs e)
        {
            var hoaDon = context.HoaDon.Include(r => r.KhachHang).Include(r => r.HoaDon_ChiTiet)
               .Where(r => r.ID == id).SingleOrDefault();
            if (hoaDon != null)
            {
                var hoaDonChiTiet = context.HoaDon_ChiTiet.Where(r => r.HoaDonID == id).Select(r => new DanhSachHoaDon_ChiTiet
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
                danhSachHoaDon_ChiTietDataTable.Clear();
                foreach (var row in hoaDonChiTiet)
                {
                    danhSachHoaDon_ChiTietDataTable.AddDanhSachHoaDon_ChiTietRow(
                        row.ID,
                        row.HoaDonID,
                        row.VatLieuID,
                        row.TenVatLieu,
                        row.SoLuongBan,
                        row.DonViTinh,
                        row.DonGiaBan,
                        row.ThanhTien
                        );
                }
                ReportDataSource reportDataSource = new ReportDataSource();
                reportDataSource.Name = "DanhSachHoaDon_ChiTiet";
                reportDataSource.Value = danhSachHoaDon_ChiTietDataTable;
                reportViewer1.LocalReport.DataSources.Clear();
                reportViewer1.LocalReport.DataSources.Add(reportDataSource);
                reportViewer1.LocalReport.ReportPath = Path.Combine(reportsFolder, "rptInHoaDon.rdlc");
                IList<ReportParameter> param = new List<ReportParameter>
                {
                new ReportParameter("NgayLap", string.Format("Ngày {0} Tháng {1} Năm {2}",
                    hoaDon.NgayLap.Day,
                    hoaDon.NgayLap.Month,
                    hoaDon.NgayLap.Year)),
        
                new ReportParameter("DonViBanHang", "CÔNG TY TNHH LAZY ANT"), 
                new ReportParameter("DiaChi_CuaHang", "Mỹ Phước, TP. Long Xuyên, An Giang"),
                new ReportParameter("MST_CuaHang", "1602162070"),
                new ReportParameter("HoTen_KhachHang", hoaDon.KhachHang.HoVaTen),
                new ReportParameter("DiaChi_KhachHang", hoaDon.KhachHang.DiaChi),
                new ReportParameter("MST_KhachHang", "")
                };
                reportViewer1.LocalReport.SetParameters(param);
                reportViewer1.SetDisplayMode(DisplayMode.PrintLayout);
                reportViewer1.ZoomMode = ZoomMode.Percent;
                reportViewer1.ZoomPercent = 100;
                reportViewer1.RefreshReport();
            }
        }
    }
}
