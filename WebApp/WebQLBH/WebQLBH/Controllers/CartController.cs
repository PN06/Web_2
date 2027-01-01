using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Text.Json;
using WebQLBH.Data;
using WebQLBH.Helpers;
using WebQLBH.Models;

namespace WebQLBH.Controllers
{
    public class CartController : Controller
    {
        private readonly AppDbContext _context;
        private const string CART_KEY = "SHOPPING_CART";

        public CartController(AppDbContext context) => _context = context;

        private IActionResult? ChanNhanVienVaAdmin()
        {
            if (RoleHelper.IsStaffOrAdmin(HttpContext))
            {
                TempData["ErrorMessage"] = "Tài khoản Nhân viên / Admin chỉ sử dụng Khu vực Quản trị, không thực hiện đặt mua hàng!";
                return RedirectToAction("Index", "Admin");
            }
            return null;
        }

        private List<CartItem> GetCart()
        {
            var json = HttpContext.Session.GetString(CART_KEY);
            return string.IsNullOrEmpty(json)
                ? new List<CartItem>()
                : (JsonSerializer.Deserialize<List<CartItem>>(json) ?? new List<CartItem>());
        }

        private void SaveCart(List<CartItem> cart)
        {
            HttpContext.Session.SetString(CART_KEY, JsonSerializer.Serialize(cart));
        }

        // Xem giỏ hàng (Chỉ dành cho Khách vãng lai & Khách hàng)
        public IActionResult Index()
        {
            var chan = ChanNhanVienVaAdmin();
            if (chan != null) return chan;

            var cart = GetCart();
            ViewBag.TongTien = cart.Sum(x => x.ThanhTien);
            return View(cart);
        }

        // Thêm vào giỏ hàng
        public IActionResult Add(byte id, int soLuong = 1)
        {
            var chan = ChanNhanVienVaAdmin();
            if (chan != null) return chan;

            var sp = _context.SanPham_CT(id);
            if (sp == null) return NotFound();

            var cart = GetCart();
            var item = cart.FirstOrDefault(x => x.MaSP == id);
            if (item != null)
            {
                item.SoLuong += Math.Max(1, soLuong);
            }
            else
            {
                cart.Add(new CartItem
                {
                    MaSP = sp.MaSP,
                    TenSP = sp.TenSP,
                    AnhDD = sp.AnhDD,
                    DonGia = sp.DonGia,
                    SoLuong = Math.Max(1, soLuong)
                });
            }

            SaveCart(cart);
            TempData["SuccessMessage"] = $"Đã thêm \"{sp.TenSP}\" vào giỏ hàng!";

            var referer = Request.Headers["Referer"].ToString();
            return !string.IsNullOrEmpty(referer) ? Redirect(referer) : RedirectToAction(nameof(Index));
        }

        // Đặt mua trực tiếp -> Thêm vào giỏ & mở thẳng Checkout
        public IActionResult BuyNow(byte id, int soLuong = 1)
        {
            var chan = ChanNhanVienVaAdmin();
            if (chan != null) return chan;

            var sp = _context.SanPham_CT(id);
            if (sp == null) return NotFound();

            var cart = GetCart();
            var item = cart.FirstOrDefault(x => x.MaSP == id);
            if (item != null)
                item.SoLuong += Math.Max(1, soLuong);
            else
                cart.Add(new CartItem
                {
                    MaSP = sp.MaSP,
                    TenSP = sp.TenSP,
                    AnhDD = sp.AnhDD,
                    DonGia = sp.DonGia,
                    SoLuong = Math.Max(1, soLuong)
                });

            SaveCart(cart);
            return RedirectToAction(nameof(Checkout));
        }

        [HttpPost]
        public IActionResult Update(byte id, int soLuong)
        {
            var chan = ChanNhanVienVaAdmin();
            if (chan != null) return chan;

            var cart = GetCart();
            var item = cart.FirstOrDefault(x => x.MaSP == id);
            if (item != null)
            {
                if (soLuong <= 0) cart.Remove(item);
                else item.SoLuong = soLuong;
                SaveCart(cart);
            }
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Remove(byte id)
        {
            var chan = ChanNhanVienVaAdmin();
            if (chan != null) return chan;

            var cart = GetCart();
            var item = cart.FirstOrDefault(x => x.MaSP == id);
            if (item != null)
            {
                cart.Remove(item);
                SaveCart(cart);
            }
            return RedirectToAction(nameof(Index));
        }

        // Bấm Mua Hàng -> Cả Khách vãng lai (Guest) và Khách có tài khoản (Customer) đều đặt được
        [HttpGet]
        public IActionResult Checkout()
        {
            var chan = ChanNhanVienVaAdmin();
            if (chan != null) return chan;

            var cart = GetCart();
            if (!cart.Any())
            {
                TempData["ErrorMessage"] = "Giỏ hàng của bạn đang trống!";
                return RedirectToAction(nameof(Index));
            }

            var role = HttpContext.Session.GetString("UserRole");
            var maKH = HttpContext.Session.GetInt32("MaKH");
            KhachHang? kh = null;

            if (role == "Customer" && maKH != null)
            {
                kh = _context.KhachHang_CT((byte)maKH.Value);
            }

            ViewBag.IsGuest = (role != "Customer" || maKH == null);
            ViewBag.KhachHang = kh;
            ViewBag.MaTinh = new SelectList(_context.Tinh_DS(), "MaTinh", "TenTinh", kh?.XaPhuong?.MaTinh);
            ViewBag.TenXP = kh?.XaPhuong?.TenXP ?? "";
            ViewBag.TongTien = cart.Sum(x => x.ThanhTien);
            return View(cart);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Checkout(string hoTen, string dienThoai, string email, string dcgh, byte maTinh, string tenXP, string? ghiChu)
        {
            var chan = ChanNhanVienVaAdmin();
            if (chan != null) return chan;

            var cart = GetCart();
            if (!cart.Any()) return RedirectToAction(nameof(Index));

            var role = HttpContext.Session.GetString("UserRole");
            var maKHSession = HttpContext.Session.GetInt32("MaKH");
            bool isGuest = (role != "Customer" || maKHSession == null);

            // Ràng buộc chung: bắt buộc Email xác thực & Xã/Phường
            if (string.IsNullOrWhiteSpace(email) || !email.Contains("@"))
            {
                TempData["ErrorMessage"] = "Vui lòng nhập Email hợp lệ để xác thực thông tin đơn hàng!";
                return RedirectToAction(nameof(Checkout));
            }

            if (string.IsNullOrWhiteSpace(tenXP) || string.IsNullOrWhiteSpace(dcgh))
            {
                TempData["ErrorMessage"] = "Vui lòng nhập đầy đủ Xã / Phường và địa chỉ giao hàng chi tiết!";
                return RedirectToAction(nameof(Checkout));
            }

            // Ràng buộc riêng cho Khách không tài khoản: bắt buộc đủ Họ tên & SĐT
            if (isGuest && (string.IsNullOrWhiteSpace(hoTen) || string.IsNullOrWhiteSpace(dienThoai)))
            {
                TempData["ErrorMessage"] = "Khách mua không tài khoản vui lòng nhập đầy đủ Họ tên và Số điện thoại!";
                return RedirectToAction(nameof(Checkout));
            }

            byte maXP = _context.XaPhuong_TimHoacThem(tenXP.Trim(), maTinh);
            byte maKHDatHang;

            if (!isGuest)
            {
                maKHDatHang = (byte)maKHSession!.Value;
            }
            else
            {
                // Tách họ & tên cho khách vãng lai
                var parts = hoTen.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                string ten = parts.Length > 0 ? parts[^1] : hoTen.Trim();
                string ho = parts.Length > 1 ? string.Join(" ", parts[..^1]) : "";
                if (ho.Length > 30) ho = ho[..30];
                if (ten.Length > 20) ten = ten[..20];

                // Tìm hoặc tạo bản ghi Khách hàng vãng lai để giữ khóa ngoại DonBH.MaKH
                var khTonTai = _context.KhachHang_DS()
                    .FirstOrDefault(x => x.Email == email.Trim() && x.TenDN.StartsWith("guest_"));

                if (khTonTai != null)
                {
                    maKHDatHang = khTonTai.MaKH;
                }
                else
                {
                    var guest = new KhachHang
                    {
                        HoKH = ho,
                        TenKH = ten,
                        DienThoai = dienThoai.Trim(),
                        Email = email.Trim(),
                        DiaChi = dcgh.Trim(),
                        MaXP = maXP,
                        TenDN = "guest_" + DateTime.Now.Ticks.ToString()[^8..],
                        MatKhau = "GUEST"
                    };
                    _context.KhachHang_Them(guest);
                    maKHDatHang = _context.KhachHang_DS()
                        .OrderByDescending(x => x.MaKH)
                        .First().MaKH;
                }
            }

            // Gộp ghi chú (nếu có) vào chuỗi địa chỉ giao hàng để không phải đổi cấu trúc bảng DonBH
            string dcghLuu = string.IsNullOrWhiteSpace(ghiChu)
                ? dcgh.Trim()
                : $"{dcgh.Trim()} (Ghi chú: {ghiChu.Trim()})";
            if (dcghLuu.Length > 150) dcghLuu = dcghLuu[..150];

            var nvMacDinh = _context.NhanVien_DS().OrderBy(x => x.MaNV).FirstOrDefault()?.MaNV ?? 1;

            var donBH = new DonBH
            {
                NgayDat = DateTime.Now,
                NgayGiao = DateTime.Now.AddDays(3),
                DCGH = dcghLuu,
                MaXP = maXP,
                MaNV = nvMacDinh,
                MaKH = maKHDatHang
            };

            byte maDBHMoi = _context.DonBH_Them(donBH);
            foreach (var item in cart)
            {
                _context.CTBH_Them(new CTBH
                {
                    MaDBH = maDBHMoi,
                    MaSP = item.MaSP,
                    SLB = item.SoLuong,
                    DGB = item.DonGia
                });
            }

            HttpContext.Session.Remove(CART_KEY);

            if (!isGuest)
            {
                TempData["SuccessMessage"] = $"Đặt hàng thành công! Mã đơn hàng #{maDBHMoi} đang chờ xác nhận.";
                return RedirectToAction(nameof(MyOrders));
            }
            else
            {
                TempData["SuccessMessage"] = $"Đặt hàng thành công! Mã đơn #{maDBHMoi} đã được ghi nhận. Chúng tôi sẽ xác thực qua Email: {email.Trim()}.";
                return RedirectToAction(nameof(Index));
            }
        }

        // Xem danh sách đơn đã đặt & tiến độ giao hàng (chỉ dành cho Customer)
        [HttpGet]
        public IActionResult MyOrders()
        {
            var chan = ChanNhanVienVaAdmin();
            if (chan != null) return chan;

            var role = HttpContext.Session.GetString("UserRole");
            var maKH = HttpContext.Session.GetInt32("MaKH");
            if (role != "Customer" || maKH == null)
                return RedirectToAction("Login", "Account", new { returnUrl = Url.Action("MyOrders", "Cart") });

            var dsDon = _context.DonBH_DS()
                .Where(x => x.MaKH == (byte)maKH.Value)
                .OrderByDescending(x => x.MaDBH)
                .ToList();

            foreach (var d in dsDon)
                d.CTBHs = _context.CTBH_DS(d.MaDBH);

            return View(dsDon);
        }

        // Hủy đơn hàng có nêu lý do
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CancelOrder(byte id, string lyDoHuy, string? lyDoKhac)
        {
            var chan = ChanNhanVienVaAdmin();
            if (chan != null) return chan;

            var role = HttpContext.Session.GetString("UserRole");
            var maKH = HttpContext.Session.GetInt32("MaKH");
            if (role != "Customer" || maKH == null)
                return RedirectToAction("Login", "Account");

            var don = _context.DonBH_CT(id);
            if (don == null || don.MaKH != (byte)maKH.Value)
                return NotFound();

            if (don.TrangThai != "Chờ xác nhận" && don.TrangThai != "Đã xác nhận")
            {
                TempData["ErrorMessage"] = $"Không thể hủy đơn #{id} vì đơn đang ở trạng thái \"{don.TrangThai}\".";
                return RedirectToAction(nameof(MyOrders));
            }

            string lyDoChot = lyDoHuy == "Khác" && !string.IsNullOrWhiteSpace(lyDoKhac)
                ? lyDoKhac.Trim()
                : (string.IsNullOrWhiteSpace(lyDoHuy) ? "Khách hàng yêu cầu hủy đơn" : lyDoHuy.Trim());

            _context.DonBH_HuyDon(id, lyDoChot);
            TempData["SuccessMessage"] = $"Đã hủy đơn hàng #{id}. Lý do: {lyDoChot}";
            return RedirectToAction(nameof(MyOrders));
        }
    }
}
