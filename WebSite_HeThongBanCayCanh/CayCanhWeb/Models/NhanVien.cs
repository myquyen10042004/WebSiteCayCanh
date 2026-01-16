using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CayCanhWeb.Models
{
    public class NhanVien
    {
        [Key]
        public int NhanVienID { get; set; }

        public int? TaiKhoanID { get; set; }    
        public TaiKhoan? TaiKhoan { get; set; } 

        [StringLength(100)]
        public string? HoTen { get; set; }

        [StringLength(10)]
        public string? GioiTinh { get; set; }

        public DateTime? NgaySinh { get; set; }

        [StringLength(255)]
        public string? DiaChi { get; set; }

        [StringLength(20)]
        public string? DienThoai { get; set; }

        [StringLength(100)]
        public string? Email { get; set; }

        public int ChucVuID { get; set; }  // Không null trong SQL

        [ForeignKey("ChucVuID")]
        public ChucVu? ChucVu { get; set; } // Navigation property
    }
}
