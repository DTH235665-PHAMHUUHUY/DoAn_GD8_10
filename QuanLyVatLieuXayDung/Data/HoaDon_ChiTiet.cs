    using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyVatLieuXayDung.Data
{
    public class HoaDon_ChiTiet
    {
        public int ID { get; set; }
        public int HoaDonID { get; set; }
        public int VatLieuID { get; set; }
        public short SoLuongBan { get; set; }
        public int DonGiaBan { get; set; }
        public virtual HoaDon HoaDon { get; set; } = null!;
        public virtual VatLieu VatLieu { get; set; } = null!;
    }

    public class DanhSachHoaDon_ChiTiet
    {
        public int ID { get; set; }
        public int HoaDonID { get; set; }
        public int VatLieuID { get; set; }
        public string TenVatLieu { get; set; }
        public short SoLuongBan { get; set; }
        public string DonViTinh { get; set; }
        public int DonGiaBan { get; set; }
        public int ThanhTien { get; set; }
    }
}
