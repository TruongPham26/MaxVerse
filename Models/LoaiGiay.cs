using System.ComponentModel.DataAnnotations;

namespace MaxVerse.Models
{
    public class LoaiGiay
    {
        [Key]
        public int MaLoai { get; set; }

        [Required]
        [StringLength(100)]
        public string TenLoai { get; set; }
        public ICollection<SanPham> SanPhams { get; set; }

    }
}
