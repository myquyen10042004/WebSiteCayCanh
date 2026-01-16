using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CayCanhWeb.Models
{
    [Table("ThongTinKhoaHoc")]
    public class ThongTinKhoaHoc
    {
        [Key]
        [ForeignKey("CayCanh")]
        public int CayCanhID { get; set; }

        [StringLength(200)]
        public string? TenKhoaHoc { get; set; }

        [StringLength(200)]
        public string? HoThucVat { get; set; }

        [StringLength(300)]
        public string? NguonGoc { get; set; }

        [StringLength(300)]
        public string? TenGoiKhac { get; set; }

        public CayCanh? CayCanh { get; set; }
    }
}
