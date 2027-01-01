using Microsoft.EntityFrameworkCore;
using WebQLBH.Data;
using WebQLBH.Models;

namespace WebQLBH.Helpers
{
    public static class PricingHelper
    {
        // Nơi DUY NHẤT tính giá bán: thẻ sản phẩm, chi tiết, giỏ hàng, thanh toán đều gọi vào đây
        // Mỗi lần tải trang chỉ đọc voucher từ database một lần, các thẻ sản phẩm dùng chung
        public static List<Voucher> VoucherHieuLuc(AppDbContext db) =>
            db.VoucherHieuLucTam ??= DocVoucherHieuLuc(db);

        private static List<Voucher> DocVoucherHieuLuc(AppDbContext db)
        {
            var bayGio = DateTime.Now;
            var homNay = DateTime.Today; // voucher còn hiệu lực đến hết ngày kết thúc
            return db.Vouchers.AsNoTracking()
                .Where(v => v.TrangThai && v.NgayBatDau <= bayGio && v.NgayKetThuc >= homNay)
                .ToList();
        }

        // Ưu tiên voucher riêng của sản phẩm, không có thì lấy voucher toàn shop (MaSP == null)
        public static int PhanTramGiam(IEnumerable<Voucher> vouchers, byte maSP) =>
            vouchers.Where(v => v.MaSP == maSP || v.MaSP == null)
                .OrderByDescending(v => v.MaSP.HasValue)
                .ThenByDescending(v => v.PhanTramGiam)
                .Select(v => v.PhanTramGiam)
                .FirstOrDefault();

        public static decimal GiaSauGiam(decimal donGia, int phanTram) =>
            Math.Round(donGia * (100 - phanTram) / 100m, 0);

        public static decimal TinhGiaBan(IEnumerable<Voucher> vouchers, byte maSP, decimal donGia) =>
            GiaSauGiam(donGia, PhanTramGiam(vouchers, maSP));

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
