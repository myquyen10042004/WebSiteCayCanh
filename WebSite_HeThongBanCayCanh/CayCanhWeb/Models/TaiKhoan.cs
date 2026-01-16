using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CayCanhWeb.Models
{
    [Table("TaiKhoan")]
    public class TaiKhoan
    {
        [Key]
        public int? TaiKhoanID { get; set; }

        [Required, StringLength(50)]
        public string? TenDangNhap { get; set; }

        [Required, StringLength(255)]
        public string? MatKhau { get; set; }

        [StringLength(100)]
        public string? Email { get; set; }

        [StringLength(20)]
        public string? DienThoai { get; set; }

        [Required]
        public int VaiTroID { get; set; }
        public VaiTro? VaiTro { get; set; }

        [StringLength(30)]
        public string? TrangThai { get; set; } = "Hoạt động";

        public DateTime NgayTao { get; set; } = DateTime.Now;

        // Quan hệ 1-1 với KhachHang
        public KhachHang? KhachHang { get; set; }
    }
}
