using System.ComponentModel.DataAnnotations;

namespace MaxVerse.Models
{
    public class KhachHang
    {
        [Key]
        public int MaKH { get; set; }

        [Required]
        public string HoTen { get; set; }

        [Required]
        public string Email { get; set; }

        [Required]
        public string MatKhau { get; set; }

        public string DiaChi { get; set; }

        public string SoDienThoai { get; set; }

        public ICollection<DonHang> DonHangs { get; set; }
    }
}
