using Microsoft.AspNetCore.Mvc;
using WebQLBH.Data;
using WebQLBH.Filters;

namespace WebQLBH.Controllers
{
    [RequireAdminOrStaff] // Ràng buộc cho toàn bộ controller
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;
        public AdminController(AppDbContext context) => _context = context;

        // Chuyển hướng về cổng đăng nhập thống nhất (Admin / Nhân viên / Khách hàng)
        [HttpGet]
        public IActionResult Login()
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role == "Admin" || role == "Staff")
                return RedirectToAction(nameof(Index));

            return RedirectToAction("Login", "Account");
        }

        // Chuyển hướng về đăng xuất thống nhất
        public IActionResult Logout()
        {
            return RedirectToAction("Logout", "Account");
        }

        // --- TRANG DASHBOARD TỔNG QUAN (Chỉ dành cho Admin & Nhân viên) ---
        public IActionResult Index()
        {
            var dsSanPham = _context.SanPham_DS();
            var dsDonBH = _context.DonBH_DS();
            var dsDonMH = _context.DonMH_DS();
            var dsKhachHang = _context.KhachHang_DS();
            var dsNhanVien = _context.NhanVien_DS();

            decimal tongDoanhThu = 0;
            var tongTienTungDon = new Dictionary<byte, decimal>();

            foreach (var don in dsDonBH)
            {
                var chiTiet = _context.CTBH_DS(don.MaDBH);
                decimal tienDon = chiTiet.Sum(ct => ct.SLB * ct.DGB);
                tongTienTungDon[don.MaDBH] = tienDon;

                // Chỉ đơn đã giao thành công mới tính vào doanh thu
                if (don.TrangThai == "Đã giao thành công") tongDoanhThu += tienDon;
            }

            ViewBag.TongSanPham = dsSanPham.Count;
            ViewBag.TongDonBan = dsDonBH.Count;
            ViewBag.TongDonMua = dsDonMH.Count;
            ViewBag.TongKhachHang = dsKhachHang.Count;
            ViewBag.TongNhanVien = dsNhanVien.Count;
            ViewBag.TongDoanhThu = tongDoanhThu;
            ViewBag.TongTienTungDon = tongTienTungDon;

            ViewBag.DonBanMoiNhat = dsDonBH.OrderByDescending(x => x.NgayDat).Take(6).ToList();
            ViewBag.SanPhamMoiNhat = dsSanPham.OrderByDescending(x => x.MaSP).Take(5).ToList();

            return View();
        }
    }
}
