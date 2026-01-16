using Microsoft.EntityFrameworkCore;
using CayCanhWeb.Models;

namespace CayCanhWeb.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<LoaiCay> LoaiCays { get; set; } = null!;
        public DbSet<CayCanh> CayCanhs { get; set; } = null!;
        public DbSet<VaiTro> VaiTros { get; set; } = null!;
        public DbSet<TaiKhoan> TaiKhoans { get; set; } = null!;
        public DbSet<KhachHang> KhachHangs { get; set; } = null!;
        public DbSet<DonHang> DonHangs { get; set; } = null!;
        public DbSet<CT_DonHang> CT_DonHangs { get; set; } = null!;
        public DbSet<GioHang> GioHangs { get; set; }= null!;
        public DbSet<GioHangChiTiet> GioHangChiTiets { get; set; }= null!;
        public DbSet<TonKho> TonKhos { get; set; } = null!;
        public DbSet<DacDiemNoiBat> DacDiemNoiBats { get; set; } = null!;
        public DbSet<MoTaChiTiet> MoTaChiTiets { get; set; } = null!;
        public DbSet<CachChamSoc> CachChamSocs { get; set; } = null!;
        public DbSet<ThongTinKhoaHoc> ThongTinKhoaHocs { get; set; } = null!;
        public object ThongTinKhoaHoc { get; internal set; }
        public DbSet<BinhLuan> BinhLuans { get; set; }= null!;

    }
}
