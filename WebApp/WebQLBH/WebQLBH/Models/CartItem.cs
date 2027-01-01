using WebQLBH.Helpers;

namespace WebQLBH.Models
{
    public class CartItem
    {
        public byte MaSP { get; set; }
        public string TenSP { get; set; } = string.Empty;
        public string? AnhDD { get; set; }
        public decimal DonGia { get; set; }
        public int PhanTramGiam { get; set; }
        public decimal GiaBan => PricingHelper.GiaSauGiam(DonGia, PhanTramGiam);
        public int SoLuong { get; set; }
        public decimal ThanhTien => GiaBan * SoLuong;
    }
}