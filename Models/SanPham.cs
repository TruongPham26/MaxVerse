using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MaxVerse.Models
{
    public class SanPham
    {
        [Key]
        public int MaSP { get; set; }

        [Required]
        [StringLength(200)]
        public string TenSP { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Gia { get; set; }

        public string MoTa { get; set; }

        public string HinhAnh { get; set; }

        public int SoLuong { get; set; }

        public int MaLoai { get; set; }

        public LoaiGiay LoaiGiay { get; set; }

        public ICollection<ChiTietDonHang> ChiTietDonHangs { get; set; }
    }
}
