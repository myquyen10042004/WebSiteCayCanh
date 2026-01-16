using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CayCanhWeb.Models
{
    [Table("MoTaChiTiet")]
    public class MoTaChiTiet
    {
        [Key]
        [ForeignKey("CayCanh")]
        public int CayCanhID { get; set; }

        [StringLength(200)]
        public string? TieuDe { get; set; }

        public string? NoiDung { get; set; }   

        public CayCanh? CayCanh { get; set; }
    }
}
