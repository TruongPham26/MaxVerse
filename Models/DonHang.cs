using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MaxVerse.Models
{
    public class DonHang
    {
        [Key]
        public int MaDH { get; set; }

        public DateTime NgayDat { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TongTien { get; set; }

        public int MaKH { get; set; }

        public KhachHang KhachHang { get; set; }

        public ICollection<ChiTietDonHang> ChiTietDonHangs { get; set; }

    }
}
