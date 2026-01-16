using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CayCanhWeb.Models
{
    [Table("DonHang")]
    public class DonHang
    {
        [Key]
        public int DonHangID { get; set; }

        public int? KhachHangID { get; set; }
        public KhachHang? KhachHang { get; set; }

        public DateTime? NgayDat { get; set; } = DateTime.Now;

        [Column(TypeName = "decimal(18,2)")]
        public decimal? TongTien { get; set; }

        [StringLength(50)]
        public string? TrangThai { get; set; } = "Chờ xác nhận";

        public DateTime? NgayDuyet { get; set; }

        public int? NguoiDuyet { get; set; }

        [ForeignKey("NguoiDuyet")]
        public NhanVien? NhanVienDuyet { get; set; }

        public DateTime? NgayHuy { get; set; }

        [StringLength(100)]
        public string? TenNguoiNhan { get; set; }

        [StringLength(20)]
        public string? SDTNguoiNhan { get; set; }

        [StringLength(255)]
        public string? DiaChiGiaoHang { get; set; }

        [StringLength(255)]
        public string? GhiChu { get; set; }

        [StringLength(50)]
        public string? PhuongThucThanhToan { get; set; }
        public DateTime? NgayGiaoHang { get; set; }
        public DateTime? NgayHoanThanh { get; set; }
    
        public ICollection<CT_DonHang>? CT_DonHangs { get; set; }
    }
}
