using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CayCanhWeb.Models
{
    public class ChucVu
    {
        [Key]
        public int ChucVuID { get; set; }

        [Required]
        [StringLength(100)]
        public string? TenChucVu { get; set; } 

        [StringLength(255)]
        public string? MoTa { get; set; }

        public ICollection<NhanVien>? NhanViens { get; set; }
    }
}
