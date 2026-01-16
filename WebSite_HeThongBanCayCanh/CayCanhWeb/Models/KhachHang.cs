using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CayCanhWeb.Models
{
    [Table("KhachHang")]
    public class KhachHang
    {
        [Key]
        public int? KhachHangID { get; set; }

        public int? TaiKhoanID { get; set; }
        public TaiKhoan? TaiKhoan { get; set; }

        [StringLength(100)]
        public string? HoTen { get; set; }

        [StringLength(10)]
        public string? GioiTinh { get; set; }

        public DateTime? NgaySinh { get; set; }

        [StringLength(255)]
        public string? DiaChi { get; set; }

        // Quan hệ 1 - N với DonHang
        public ICollection<DonHang>? DonHangs { get; set; }
    }
}
