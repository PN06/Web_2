namespace WebQLBH.Models
{
    public class CartItem
    {
        public byte MaSP { get; set; }
        public string TenSP { get; set; } = string.Empty;
        public string? AnhDD { get; set; }
        public decimal DonGia { get; set; }
        public int SoLuong { get; set; }
        public decimal ThanhTien => DonGia * SoLuong;
    }
}