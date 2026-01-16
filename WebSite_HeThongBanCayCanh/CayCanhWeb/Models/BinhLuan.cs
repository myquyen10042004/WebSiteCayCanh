using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CayCanhWeb.Models
{
    [Table("BinhLuan")] 
    public class BinhLuan
    {
        [Key]
        public int BinhLuanID { get; set; }


        [Required]
        public int CayCanhID { get; set; }

        [ForeignKey("CayCanhID")]
        public CayCanh? CayCanh { get; set; }

        [Required]
        public int TaiKhoanID { get; set; }

        [ForeignKey("TaiKhoanID")]
        public TaiKhoan? TaiKhoan { get; set; }

        [ForeignKey("DonHangID")]
         public int DonHangID { get; set; }

        [Required]
        [StringLength(1000)]
        public string NoiDung { get; set; } = string.Empty;

        [Range(1, 5)]
        public int SoSao { get; set; }

        [StringLength(255)]
        public string? HinhAnh { get; set; } 


        public DateTime NgayBinhLuan { get; set; } = DateTime.Now;

    }
}
