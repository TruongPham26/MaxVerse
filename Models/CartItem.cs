namespace MaxVerse.Models
{
    public class CartItem
    {
        public int MaSP { get; set; }
        public string TenSP { get; set; }
        public string HinhAnh { get; set; }
        public decimal Gia { get; set; }
        public int SoLuong { get; set; }

        // Tự động tính thành tiền = Giá x Số lượng
        public decimal ThanhTien => Gia * SoLuong;
    }
}