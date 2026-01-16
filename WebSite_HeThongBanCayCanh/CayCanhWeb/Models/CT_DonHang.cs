using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CayCanhWeb.Models
{
    [Table("CT_DonHang")]
    public class CT_DonHang
    {
        [Key]
        public int CTDonHangID { get; set; }
        public int? DonHangID { get; set; }
        public DonHang? DonHang { get; set; }

        public int? CayCanhID { get; set; }
        public CayCanh? CayCanh { get; set; }

        public int? SoLuong { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? DonGia { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ThanhTien { get; set; }
    }
}
