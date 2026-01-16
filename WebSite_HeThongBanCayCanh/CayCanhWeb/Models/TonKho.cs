using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CayCanhWeb.Models
{
    [Table("TonKho")]
    public class TonKho
    {
        [Key]
        public int TonKhoID { get; set; }

        public int CayCanhID { get; set; }

        [ForeignKey("CayCanhID")]
        public CayCanh? CayCanh { get; set; }

        public int SoLuongTon { get; set; }

        public DateTime NgayCapNhat { get; set; } = DateTime.Now;
    }
}
