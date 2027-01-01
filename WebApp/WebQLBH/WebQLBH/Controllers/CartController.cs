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
        private const int SO_LUONG_TOI_DA = 99;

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

        // Đọc giỏ hàng và luôn lấy lại giá + voucher mới nhất từ database
        private List<CartItem> GetCart()
        {
            var json = HttpContext.Session.GetString(CART_KEY);
            var cart = string.IsNullOrEmpty(json)
                ? new List<CartItem>()
                : (JsonSerializer.Deserialize<List<CartItem>>(json) ?? new List<CartItem>());
            if (cart.Count == 0) return cart;

            var vouchers = PricingHelper.VoucherHieuLuc(_context);
            var hopLe = new List<CartItem>();
            foreach (var item in cart)
            {
                var sp = _context.SanPham_CT(item.MaSP);
                if (sp == null || !sp.TrangThai) continue; // sản phẩm đã xóa hoặc đang ẩn

                item.TenSP = sp.TenSP;
                item.AnhDD = sp.AnhDD;
                item.DonGia = sp.DonGia;
                item.PhanTramGiam = PricingHelper.PhanTramGiam(vouchers, sp.MaSP);
                hopLe.Add(item);
            }
            if (hopLe.Count != cart.Count) SaveCart(hopLe);
            return hopLe;
        }

        // Chỉ lấy các sản phẩm được tích chọn, chon = "1,5,9" (bỏ trống = tất cả)
        private static List<CartItem> LocTheoChon(List<CartItem> cart, string? chon)
        {
            if (string.IsNullOrWhiteSpace(chon)) return cart;
            var ids = chon.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            return cart.Where(x => ids.Contains(x.MaSP.ToString())).ToList();
        }

        private void ThemVaoGio(SanPham sp, int soLuong)
        {
            soLuong = Math.Clamp(soLuong, 1, SO_LUONG_TOI_DA);
            var cart = GetCart();
            var item = cart.FirstOrDefault(x => x.MaSP == sp.MaSP);
            if (item != null)
                item.SoLuong = Math.Min(item.SoLuong + soLuong, SO_LUONG_TOI_DA);
            else
                cart.Add(new CartItem
                {
                    MaSP = sp.MaSP,
                    TenSP = sp.TenSP,
                    AnhDD = sp.AnhDD,
                    DonGia = sp.DonGia,
                    SoLuong = soLuong
                });
            SaveCart(cart);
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
            if (sp == null || !sp.TrangThai) return NotFound();

            ThemVaoGio(sp, soLuong);

            // Gọi bằng AJAX từ thẻ sản phẩm -> chỉ trả về số lượng mới trên biểu tượng giỏ hàng
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                return Json(new { tongSoLuong = GetCart().Sum(x => x.SoLuong) });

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
            if (sp == null || !sp.TrangThai) return NotFound();

            ThemVaoGio(sp, soLuong);
            return RedirectToAction(nameof(Checkout), new { chon = id.ToString() });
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
                else item.SoLuong = Math.Min(soLuong, SO_LUONG_TOI_DA);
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
        public IActionResult Checkout(string? chon = null)
        {
            var chan = ChanNhanVienVaAdmin();
            if (chan != null) return chan;

            var cart = LocTheoChon(GetCart(), chon);
            if (!cart.Any())
            {
                TempData["ErrorMessage"] = "Bạn chưa chọn sản phẩm nào để đặt mua!";
                return RedirectToAction(nameof(Index));
            }

            var role = HttpContext.Session.GetString("UserRole");
            var maKH = HttpContext.Session.GetInt32("MaKH");
            KhachHang? kh = null;

            if (role == "Customer" && maKH != null)
            {
                kh = _context.KhachHang_CT(maKH.Value);
            }

            ViewBag.IsGuest = (role != "Customer" || maKH == null);
            ViewBag.KhachHang = kh;
            ViewBag.MaTinh = new SelectList(_context.Tinh_DS(), "MaTinh", "TenTinh", kh?.XaPhuong?.MaTinh);
            ViewBag.TenXP = kh?.XaPhuong?.TenXP ?? "";
            ViewBag.TongTien = cart.Sum(x => x.ThanhTien);
            ViewBag.PhiShip = PricingHelper.TinhPhiShip(cart.Sum(x => x.ThanhTien));
            ViewBag.Chon = chon;
            return View(cart);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Checkout(string? hoTen, string? dienThoai, string email, string dcgh, byte maTinh, string tenXP, string? ghiChu, string? chon)
        {
            var chan = ChanNhanVienVaAdmin();
            if (chan != null) return chan;

            var cart = LocTheoChon(GetCart(), chon);
            if (!cart.Any()) return RedirectToAction(nameof(Index));

            var role = HttpContext.Session.GetString("UserRole");
            var maKHSession = HttpContext.Session.GetInt32("MaKH");
            bool isGuest = (role != "Customer" || maKHSession == null);

            // Ràng buộc chung: bắt buộc Email xác thực & Xã/Phường
            if (string.IsNullOrWhiteSpace(email) || !email.Contains("@"))
            {
                TempData["ErrorMessage"] = "Vui lòng nhập Email hợp lệ!";
                return RedirectToAction(nameof(Checkout), new { chon });
            }

            if (maTinh == 0 || string.IsNullOrWhiteSpace(tenXP) || string.IsNullOrWhiteSpace(dcgh))
            {
                TempData["ErrorMessage"] = "Vui lòng chọn Tỉnh / Thành phố, nhập Xã / Phường và địa chỉ giao hàng chi tiết!";
                return RedirectToAction(nameof(Checkout), new { chon });
            }

            // Ràng buộc riêng cho Khách không tài khoản: bắt buộc đủ Họ tên & SĐT
            if (isGuest && (string.IsNullOrWhiteSpace(hoTen) || string.IsNullOrWhiteSpace(dienThoai)))
            {
                TempData["ErrorMessage"] = "Khách mua không tài khoản vui lòng nhập đầy đủ Họ tên và Số điện thoại!";
                return RedirectToAction(nameof(Checkout), new { chon });
            }

            // Lỗi giữa chừng thì hủy toàn bộ, không để lại đơn thiếu sản phẩm
            using var giaoDich = _context.Database.BeginTransaction();

            int maXP = _context.XaPhuong_TimHoacThem(tenXP.Trim(), maTinh);
            int maKHDatHang;
            string tenNguoiNhan = hoTen?.Trim() ?? "";
            string sdtNguoiNhan = dienThoai?.Trim() ?? "";

            if (!isGuest)
            {
                maKHDatHang = maKHSession!.Value;

                // Bỏ trống thì lấy theo thông tin tài khoản
                var kh = _context.KhachHang_CT(maKHDatHang);
                if (tenNguoiNhan == "") tenNguoiNhan = $"{kh?.HoKH} {kh?.TenKH}".Trim();
                if (sdtNguoiNhan == "") sdtNguoiNhan = kh?.DienThoai ?? "";
            }
            else
            {
                // Tách họ & tên cho khách vãng lai
                var parts = tenNguoiNhan.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                string ten = parts.Length > 0 ? parts[^1] : tenNguoiNhan;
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
                        DienThoai = sdtNguoiNhan,
                        Email = email.Trim(),
                        DiaChi = dcgh.Trim(),
                        MaXP = maXP,
                        TenDN = "guest_" + DateTime.Now.Ticks.ToString()[^8..],
                        MatKhau = Guid.NewGuid().ToString("N") // không dùng để đăng nhập
                    };
                    _context.KhachHang_Them(guest);
                    maKHDatHang = _context.KhachHang_DS()
                        .First(x => x.TenDN == guest.TenDN).MaKH;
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
                MaKH = maKHDatHang,
                TenNguoiNhan = tenNguoiNhan.Length > 60 ? tenNguoiNhan[..60] : tenNguoiNhan,
                DienThoaiNhan = sdtNguoiNhan.Length > 15 ? sdtNguoiNhan[..15] : sdtNguoiNhan,
                PhiShip = PricingHelper.TinhPhiShip(cart.Sum(x => x.ThanhTien))
            };

            int maDBHMoi = _context.DonBH_Them(donBH);
            foreach (var item in cart)
            {
                _context.CTBH_Them(new CTBH
                {
                    MaDBH = maDBHMoi,
                    MaSP = item.MaSP,
                    SLB = item.SoLuong,
                    DGB = item.GiaBan
                });
            }

            giaoDich.Commit();

            // Chỉ bỏ khỏi giỏ những sản phẩm vừa đặt
            var daDat = cart.Select(x => x.MaSP).ToHashSet();
            SaveCart(GetCart().Where(x => !daDat.Contains(x.MaSP)).ToList());

            if (!isGuest)
            {
                TempData["SuccessMessage"] = $"Đặt hàng thành công! Mã đơn hàng #{maDBHMoi} đang chờ xác nhận.";
                return RedirectToAction(nameof(MyOrders));
            }
            else
            {
                TempData["SuccessMessage"] = $"Đặt hàng thành công! Mã đơn #{maDBHMoi} đã được ghi nhận. Chúng tôi sẽ liên hệ qua số {sdtNguoiNhan} để xác nhận đơn.";
                return RedirectToAction(nameof(TraCuu));
            }
        }

        private static string ChiLaySo(string? s) => new((s ?? "").Where(char.IsDigit).ToArray());

        // Khách không có tài khoản xem đơn bằng mã đơn + số điện thoại đặt hàng
        [HttpGet]
        public IActionResult TraCuu() => View();

        [HttpPost]
        public IActionResult TraCuu(int maDon, string? dienThoai)
        {
            ViewBag.MaDon = maDon;
            ViewBag.DienThoai = dienThoai;

            var sdt = ChiLaySo(dienThoai);
            var don = _context.DonBH_CT(maDon);
            var sdtDon = ChiLaySo(string.IsNullOrWhiteSpace(don?.DienThoaiNhan) ? don?.KhachHang?.DienThoai : don.DienThoaiNhan);

            if (don == null || sdt == "" || sdt != sdtDon)
            {
                ViewBag.Error = "Không tìm thấy đơn hàng khớp với mã đơn và số điện thoại này.";
                return View();
            }
            return View(don);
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
                .Where(x => x.MaKH == maKH.Value)
                .OrderByDescending(x => x.MaDBH)
                .ToList();

            foreach (var d in dsDon)
                d.CTBHs = _context.CTBH_DS(d.MaDBH);

            return View(dsDon);
        }

        // Hủy đơn hàng có nêu lý do
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CancelOrder(int id, string lyDoHuy, string? lyDoKhac)
        {
            var chan = ChanNhanVienVaAdmin();
            if (chan != null) return chan;

            var role = HttpContext.Session.GetString("UserRole");
            var maKH = HttpContext.Session.GetInt32("MaKH");
            if (role != "Customer" || maKH == null)
                return RedirectToAction("Login", "Account");

            var don = _context.DonBH_CT(id);
            if (don == null || don.MaKH != maKH.Value)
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
