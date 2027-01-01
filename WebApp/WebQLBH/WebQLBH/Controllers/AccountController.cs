using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebQLBH.Data;
using WebQLBH.Models;

namespace WebQLBH.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;
        public AccountController(AppDbContext context) => _context = context;

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role == "Admin" || role == "Staff")
                return RedirectToAction("Index", "Admin");
            if (role == "Customer")
                return RedirectToAction("Index", "Home");

            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(string tenDN, string matKhau, string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;

            if (string.IsNullOrWhiteSpace(tenDN) || string.IsNullOrWhiteSpace(matKhau))
            {
                ViewBag.Error = "Vui lòng nhập đầy đủ Tên đăng nhập và Mật khẩu.";
                return View();
            }

            tenDN = tenDN.Trim();
            matKhau = matKhau.Trim();
            var savedCart = HttpContext.Session.GetString("SHOPPING_CART");

            // 1. Kiểm tra bảng Nhân viên (Bao gồm 1 Admin duy nhất & các Nhân viên)
            var nv = _context.NhanVien_DangNhap(tenDN, matKhau);
            if (nv != null)
            {
                var dsQuyen = _context.PhanQuyen_TheoNV(nv.MaNV);
                bool isAdmin = dsQuyen.Any(x => x.MaQuyen == 1);

                HttpContext.Session.Clear();
                if (!string.IsNullOrEmpty(savedCart))
                    HttpContext.Session.SetString("SHOPPING_CART", savedCart);

                HttpContext.Session.SetInt32("MaNV", nv.MaNV);
                HttpContext.Session.SetString("UserRole", isAdmin ? "Admin" : "Staff");
                HttpContext.Session.SetString("IsAdmin", isAdmin ? "true" : "false");
                HttpContext.Session.SetString("HoTen", $"{nv.HoNV} {nv.TenNV}");
                HttpContext.Session.SetString("HoTenNV", $"{nv.HoNV} {nv.TenNV}");
                HttpContext.Session.SetString("VaiTro", isAdmin ? "Quản trị viên (Admin)" : "Nhân viên bán hàng");

                TempData["SuccessMessage"] = $"Xin chào {nv.HoNV} {nv.TenNV}!";
                return RedirectToAction("Index", "Admin");
            }

            // 2. Kiểm tra bảng Khách hàng
            var kh = _context.KhachHang_DangNhap(tenDN, matKhau);
            if (kh != null)
            {
                HttpContext.Session.Clear();
                if (!string.IsNullOrEmpty(savedCart))
                    HttpContext.Session.SetString("SHOPPING_CART", savedCart);

                HttpContext.Session.SetInt32("MaKH", kh.MaKH);
                HttpContext.Session.SetString("UserRole", "Customer");
                HttpContext.Session.SetString("HoTen", $"{kh.HoKH} {kh.TenKH}");

                TempData["SuccessMessage"] = $"Chào mừng {kh.HoKH} {kh.TenKH} quay lại SMASHPRO!";
                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    return Redirect(returnUrl);
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "Tên đăng nhập hoặc mật khẩu không chính xác!";
            return View();
        }

        [HttpGet]
        public IActionResult Register(string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;
            ViewBag.DsXaPhuong = _context.XaPhuong_DS();
            ViewBag.MaTinh = new SelectList(_context.Tinh_DS(), "MaTinh", "TenTinh");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(KhachHang kh, string tenXP, byte maTinh, string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;
            ViewBag.TenXP = tenXP;
            ViewBag.DsXaPhuong = _context.XaPhuong_DS();
            ViewBag.MaTinh = new SelectList(_context.Tinh_DS(), "MaTinh", "TenTinh", maTinh);

            if (maTinh == 0 || string.IsNullOrWhiteSpace(tenXP))
            {
                ViewBag.Error = "Vui lòng chọn Tỉnh / Thành phố và nhập Xã / Phường!";
                return View(kh);
            }

            ModelState.Remove("MaXP"); // mã xã/phường được tìm theo tên ở bên dưới
            if (!ModelState.IsValid)
            {
                ViewBag.Error = string.Join(" ", ModelState.Values.SelectMany(x => x.Errors).Select(x => x.ErrorMessage));
                return View(kh);
            }

            kh.TenDN = kh.TenDN.Trim();
            kh.MatKhau = kh.MatKhau.Trim();

            if (kh.TenDN.StartsWith("guest_", StringComparison.OrdinalIgnoreCase))
            {
                ViewBag.Error = "Tên đăng nhập không được bắt đầu bằng \"guest_\"!";
                return View(kh);
            }

            // 1. Kiểm tra trùng tên đăng nhập với cả Nhân viên và Khách hàng
            bool trungTenDN = _context.NhanVien_DS().Any(x => x.TenDN.Equals(kh.TenDN, StringComparison.OrdinalIgnoreCase))
                           || _context.KhachHang_DS().Any(x => x.TenDN.Equals(kh.TenDN, StringComparison.OrdinalIgnoreCase));

            if (trungTenDN)
            {
                ViewBag.Error = "Tên đăng nhập này đã có người sử dụng, vui lòng chọn tên khác!";
                return View(kh);
            }

            // 2. Xử lý Xã / Phường tự nhập: tìm sẵn hoặc tự động thêm mới
            kh.MaXP = _context.XaPhuong_TimHoacThem(tenXP, maTinh);

            _context.KhachHang_Them(kh);

            // 3. Tự động đăng nhập ngay sau khi đăng ký & giữ nguyên giỏ hàng Session
            var khMoi = _context.KhachHang_DangNhap(kh.TenDN, kh.MatKhau);
            if (khMoi != null)
            {
                var savedCart = HttpContext.Session.GetString("SHOPPING_CART");
                HttpContext.Session.Clear();
                if (!string.IsNullOrEmpty(savedCart))
                    HttpContext.Session.SetString("SHOPPING_CART", savedCart);

                HttpContext.Session.SetInt32("MaKH", khMoi.MaKH);
                HttpContext.Session.SetString("UserRole", "Customer");
                HttpContext.Session.SetString("HoTen", $"{khMoi.HoKH} {khMoi.TenKH}");

                TempData["SuccessMessage"] = $"Đăng ký thành công! Chào mừng {khMoi.HoKH} {khMoi.TenKH} đến với SMASHPRO.";
                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    return Redirect(returnUrl);
                return RedirectToAction("Index", "Home");
            }

            TempData["SuccessMessage"] = "Đăng ký tài khoản thành công! Mời bạn đăng nhập để tiếp tục.";
            return RedirectToAction(nameof(Login), new { returnUrl });
        }

        public IActionResult Logout()
        {
            bool laKhach = HttpContext.Session.GetString("UserRole") == "Customer";
            HttpContext.Session.Clear();
            return laKhach ? RedirectToAction("Index", "Home") : RedirectToAction(nameof(Login));
        }
    }
}