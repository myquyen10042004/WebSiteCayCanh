using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CayCanhWeb.Models
{
    [Table("CayCanh")]
    public class CayCanh
    {
        [Key]
        public int CayCanhID { get; set; }

        [Required, StringLength(100)]
        public string? TenCay { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Gia { get; set; }

        [StringLength(500)]
        public string? MoTa { get; set; }

        [StringLength(255)]
        public string? HinhAnh { get; set; }

        // Khóa ngoại
        public int? LoaiCayID { get; set; }
        public LoaiCay? LoaiCay { get; set; }

        public TonKho? TonKho { get; set; } 

        // Quan hệ 1 - N với CT_DonHang
        public ICollection<CT_DonHang>? CT_DonHangs { get; set; }
        public ICollection<DacDiemNoiBat>? DacDiemNoiBats { get; set; }
        public MoTaChiTiet? MoTaChiTiet { get; set; }
        public ICollection<CachChamSoc>? CachChamSocs { get; set; }
        public ThongTinKhoaHoc? ThongTinKhoaHoc { get; set; }
        public ICollection<BinhLuan> BinhLuans { get; set; } = new List<BinhLuan>();

    }
}
