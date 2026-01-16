using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CayCanhWeb.Models
{
    [Table("CachChamSoc")]
    public class CachChamSoc
    {
        [Key]
        public int ID { get; set; }

        public int CayCanhID { get; set; }

        [ForeignKey("CayCanhID")]
        public CayCanh? CayCanh { get; set; }

        [StringLength(200)]
        public string? TieuDe { get; set; }

        public string? NoiDung { get; set; }
    }
}
