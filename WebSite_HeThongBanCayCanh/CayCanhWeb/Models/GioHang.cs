using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CayCanhWeb.Models
{
    [Table("GioHang")]
    public class GioHang
    {
        [Key]
        [Column("GioHangID")]
        public int GioHangID { get; set; }

        [Column("TaiKhoanID")]
        public int TaiKhoanID { get; set; }

        [ForeignKey("TaiKhoanID")]
        public TaiKhoan? TaiKhoan { get; set; }

        [Column("NgayCapNhat")]
        public DateTime NgayCapNhat { get; set; } = DateTime.Now;

        // Danh sách chi tiết giỏ hàng
        public ICollection<GioHangChiTiet>? GioHangChiTiets { get; set; }
    }
}
