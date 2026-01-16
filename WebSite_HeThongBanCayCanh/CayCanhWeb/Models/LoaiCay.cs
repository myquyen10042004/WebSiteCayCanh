using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CayCanhWeb.Models
{
    [Table("LoaiCay")] 
    public class LoaiCay
    {
        [Key]
        public int LoaiCayID { get; set; }

        [Required, StringLength(100)]
        public string? TenLoai { get; set; }

        [StringLength(255)]
        public string? MoTa { get; set; }

        // Quan hệ 1 - N: LoaiCay có nhiều CayCanh
        public ICollection<CayCanh>? CayCanhs { get; set; }
    }
}
