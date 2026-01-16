using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CayCanhWeb.Models
{
    [Table("GioHangChiTiet")]
    public class GioHangChiTiet
    {
        [Key]
        [Column("GHCTID")]
        public int GHCTID  { get; set; }

        [Column("GioHangID")]
        public int GioHangID { get; set; }

        [ForeignKey("GioHangID")]
        public GioHang? GioHang { get; set; }

        [Column("CayCanhID")]
        public int CayCanhID { get; set; }

        [ForeignKey("CayCanhID")]
        public CayCanh? CayCanh { get; set; }

        [Column("SoLuong")]
        public int SoLuong { get; set; }

        [Column("DonGia", TypeName = "decimal(18,2)")]
        public decimal DonGia { get; set; }
    }
}
