using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CayCanhWeb.Models
{
    [Table("VaiTro")]
    public class VaiTro
    {
        [Key]
        public int VaiTroID { get; set; }

        [StringLength(50)]
        public string? TenVaiTro { get; set; }

        [StringLength(200)]
        public string? MoTa { get; set; }

        // Quan hệ 1 - N với TaiKhoan
        public ICollection<TaiKhoan>? TaiKhoans { get; set; }
    }
}
