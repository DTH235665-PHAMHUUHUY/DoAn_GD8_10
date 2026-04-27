using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;


namespace QuanLyVatLieuXayDung.Data
{
    public class QLVLDbContext : DbContext
    {
        public DbSet<LoaiVatLieu> LoaiVatLieu { get; set; }
        public DbSet<NhaCungCap> NhaCungCap { get; set; }
        public DbSet<VatLieu> VatLieu { get; set; }
        public DbSet<NhanVien> NhanVien { get; set; }
        public DbSet<KhachHang> KhachHang { get; set; }
        public DbSet<HoaDon> HoaDon { get; set; }
        public DbSet<HoaDon_ChiTiet> HoaDon_ChiTiet { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    ConfigurationManager.ConnectionStrings["QLVLConnection"].ConnectionString
                );
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Cấu hình định dạng decimal cho tiền tệ (18 chữ số, 2 số lẻ)
            foreach (var property in modelBuilder.Model.GetEntityTypes()
                .SelectMany(t => t.GetProperties())
                .Where(p => p.ClrType == typeof(decimal) || p.ClrType == typeof(decimal?)))
            {
                property.SetPrecision(18);
                property.SetScale(2);
            }

            // Cấu hình quan hệ và các ràng buộc bổ sung nếu cần tại đây
            base.OnModelCreating(modelBuilder);
        }
    }
}
