using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CayCanhWeb.Models
{
    [Table("DacDiemNoiBat")]
    public class DacDiemNoiBat
    {
        [Key]
        public int ID { get; set; }

        public int CayCanhID { get; set; }

        [ForeignKey("CayCanhID")]
        public CayCanh? CayCanh { get; set; }

        [StringLength(300)]
        public string? NoiDung { get; set; }
    }
}
