namespace WebQLBH.Helpers
{
    public static class PricingHelper
    {
        // Danh sách 6 mã Sản Phẩm Mới (không giảm giá)
        public static readonly byte[] MaSPMoi = { 6, 8, 9, 11, 15, 21 };

        // Danh sách mã Sản Phẩm Nổi Bật (đồng giảm 6% — đang để 4 mã đầu ngoài nhóm Mới)
        // Nếu muốn đổi mã nào giảm 6%, chỉ cần sửa ở đây là cả Web tự cập nhật
        public static readonly byte[] MaSPNoiBat = { 1, 2, 3, 4 };

        public const decimal PhanTramGiamNoiBat = 0.06m; // 6%

        public static bool LaSanPhamNoiBat(byte maSP)
        {
            return MaSPNoiBat.Contains(maSP);
        }

        public static decimal TinhGiaSauGiam(byte maSP, decimal donGiaGoc)
        {
            if (LaSanPhamNoiBat(maSP))
            {
                return Math.Round(donGiaGoc * (1 - PhanTramGiamNoiBat), 0);
            }
            return donGiaGoc;
        }

        // Tính phí ship theo tổng đơn giá khi mua
        public static decimal TinhPhiShip(decimal tongTienHang)
        {
            if (tongTienHang <= 0) return 0;
            if (tongTienHang <= 600_000m) return 30_000m;
            if (tongTienHang <= 1_000_000m) return 20_000m;
            if (tongTienHang <= 1_500_000m) return 10_000m;
            return 0m; // Từ 1.500.001đ trở lên: Free ship
        }

        public static string LayThongBaoShip(decimal tongTienHang)
        {
            if (tongTienHang <= 0) return "Chưa có sản phẩm trong giỏ hàng";
            if (tongTienHang <= 600_000m)
                return $"Mua thêm {(600_001m - tongTienHang):N0} đ để giảm phí ship còn 20.000 đ";
            if (tongTienHang <= 1_000_000m)
                return $"Mua thêm {(1_000_001m - tongTienHang):N0} đ để giảm phí ship còn 10.000 đ";
            if (tongTienHang <= 1_500_000m)
                return $"Mua thêm {(1_500_001m - tongTienHang):N0} đ để được MIỄN PHÍ VẬN CHUYỂN";
            return "Chúc mừng! Đơn hàng của bạn được MIỄN PHÍ VẬN CHUYỂN";
        }
    }
}
