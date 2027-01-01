using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebQLBH.Data;
using WebQLBH.Helpers;
using WebQLBH.Models;

namespace WebQLBH.Controllers
{
    public class DonBHsController : Controller
    {
        private readonly AppDbContext _context;
        private static readonly string[] TrangThaiHopLe =
            { "Chờ xác nhận", "Đã xác nhận", "Đang giao hàng", "Đã giao thành công" };

        public DonBHsController(AppDbContext context) => _context = context;

        private SelectList DsKhachHang(int? maKH = null) =>
            new(_context.KhachHang_DS()
                .Select(x => new { x.MaKH, HoTen = $"{x.HoKH} {x.TenKH} - {x.DienThoai}" })
                .ToList(), "MaKH", "HoTen", maKH);

        // Nhân viên và Admin được xem danh sách đơn bán
        public IActionResult Index()
        {
            if (!RoleHelper.IsStaffOrAdmin(HttpContext))
            {
                TempData["ErrorMessage"] = "Vui lòng đăng nhập tài khoản Nhân viên hoặc Admin để xem danh sách đơn bán hàng!";
                return RedirectToAction("Login", "Account");
            }

            return View(_context.DonBH_DS().OrderByDescending(x => x.MaDBH));
        }

        // Nhân viên và Admin được xem chi tiết đơn bán
        public IActionResult Details(int id)
        {
            if (!RoleHelper.IsStaffOrAdmin(HttpContext))
            {
                TempData["ErrorMessage"] = "Vui lòng đăng nhập tài khoản Nhân viên hoặc Admin để xem chi tiết đơn bán hàng!";
                return RedirectToAction("Login", "Account");
            }

            var dbh = _context.DonBH_CT(id);
            if (dbh == null) return NotFound();
            ViewBag.MaSP = new SelectList(_context.SanPham_DS(), "MaSP", "TenSP");
            return View(dbh);
        }

        // Chỉ Admin mới được tạo đơn thủ công
        [HttpGet]
        public IActionResult Create()
        {
            if (!RoleHelper.IsAdmin(HttpContext))
            {
                if (RoleHelper.IsStaff(HttpContext))
                {
                    TempData["ErrorMessage"] = "Chỉ Admin mới có quyền tạo đơn bán hàng thủ công!";
                    return RedirectToAction(nameof(Index));
                }
                return RedirectToAction("Checkout", "Cart");
            }

            ViewBag.MaXP = new SelectList(_context.XaPhuong_DS(), "MaXP", "TenXP");
            ViewBag.MaTinh = new SelectList(_context.Tinh_DS(), "MaTinh", "TenTinh");
            ViewBag.MaNV = new SelectList(_context.NhanVien_DS(), "MaNV", "TenNV");
            ViewBag.MaKH = DsKhachHang();
            return View(new DonBH { NgayDat = DateTime.Now });
        }

        [HttpPost]
        public IActionResult Create(DonBH dbh, byte maTinh, string? tenXP)
        {
            if (!RoleHelper.IsAdmin(HttpContext))
            {
                if (RoleHelper.IsStaff(HttpContext))
                {
                    TempData["ErrorMessage"] = "Chỉ Admin mới có quyền tạo đơn bán hàng thủ công!";
                    return RedirectToAction(nameof(Index));
                }
                return RedirectToAction("Checkout", "Cart");
            }

            if (maTinh == 0 || string.IsNullOrWhiteSpace(tenXP))
                ModelState.AddModelError("MaXP", "Vui lòng chọn Tỉnh / Thành phố và nhập Xã / Phường.");

            if (ModelState.IsValid)
            {
                dbh.MaXP = _context.XaPhuong_TimHoacThem(tenXP!, maTinh);
                var maMoi = _context.DonBH_Them(dbh);
                return RedirectToAction(nameof(Details), new { id = maMoi });
            }
            ViewBag.MaTinh = new SelectList(_context.Tinh_DS(), "MaTinh", "TenTinh", maTinh);
            ViewBag.TenXP = tenXP;
            ViewBag.MaNV = new SelectList(_context.NhanVien_DS(), "MaNV", "TenNV", dbh.MaNV);
            ViewBag.MaKH = DsKhachHang(dbh.MaKH);
            return View(dbh);
        }

        // Chỉ Admin mới được sửa đơn bán
        public IActionResult Update(int id)
        {
            if (!RoleHelper.IsAdmin(HttpContext))
            {
                TempData["ErrorMessage"] = "Nhân viên không có quyền sửa đơn bán hàng!";
                return RedirectToAction(nameof(Index));
            }

            var dbh = _context.DonBH_CT(id);
            if (dbh == null) return NotFound();
            ViewBag.MaXP = new SelectList(_context.XaPhuong_DS(), "MaXP", "TenXP", dbh.MaXP);
            ViewBag.MaNV = new SelectList(_context.NhanVien_DS(), "MaNV", "TenNV", dbh.MaNV);
            ViewBag.MaKH = DsKhachHang(dbh.MaKH);
            return View(dbh);
        }

        [HttpPost]
        public IActionResult Update(DonBH dbh)
        {
            if (!RoleHelper.IsAdmin(HttpContext))
            {
                TempData["ErrorMessage"] = "Nhân viên không có quyền sửa đơn bán hàng!";
                return RedirectToAction(nameof(Index));
            }

            if (ModelState.IsValid)
            {
                // Form sửa không có trạng thái, lý do hủy và giờ đặt -> giữ nguyên giá trị cũ
                var cu = _context.DonBH_CT(dbh.MaDBH);
                if (cu == null) return NotFound();
                dbh.TrangThai = cu.TrangThai;
                dbh.LyDoHuy = cu.LyDoHuy;
                if (dbh.NgayDat.Date == cu.NgayDat.Date) dbh.NgayDat = cu.NgayDat;

                _context.DonBH_Sua(dbh);
                return RedirectToAction(nameof(Index));
            }
            ViewBag.MaXP = new SelectList(_context.XaPhuong_DS(), "MaXP", "TenXP", dbh.MaXP);
            ViewBag.MaNV = new SelectList(_context.NhanVien_DS(), "MaNV", "TenNV", dbh.MaNV);
            ViewBag.MaKH = DsKhachHang(dbh.MaKH);
            return View(dbh);
        }

        // Chỉ Admin mới được xóa đơn bán
        public IActionResult Delete(int id)
        {
            if (!RoleHelper.IsAdmin(HttpContext))
            {
                TempData["ErrorMessage"] = "Nhân viên không có quyền xóa đơn bán hàng!";
                return RedirectToAction(nameof(Index));
            }

            var dbh = _context.DonBH_CT(id);
            return dbh == null ? NotFound() : View(dbh);
        }

        [HttpPost]
        public IActionResult DeleteConfirms(int maDBH)
        {
            if (!RoleHelper.IsAdmin(HttpContext))
            {
                TempData["ErrorMessage"] = "Nhân viên không có quyền xóa đơn bán hàng!";
                return RedirectToAction(nameof(Index));
            }

            _context.DonBH_Xoa(maDBH);
            return RedirectToAction(nameof(Index));
        }

        // Nhân viên và Admin được duyệt đơn / cập nhật tiến độ
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CapNhatTrangThai(int id, string trangThai)
        {
            if (!RoleHelper.IsStaffOrAdmin(HttpContext))
            {
                TempData["ErrorMessage"] = "Bạn không có quyền cập nhật trạng thái đơn hàng!";
                return RedirectToAction("Login", "Account");
            }

            if (!TrangThaiHopLe.Contains(trangThai))
            {
                TempData["ErrorMessage"] = "Trạng thái đơn hàng không hợp lệ!";
                return RedirectToAction(nameof(Index));
            }

            var don = _context.DonBH_CT(id);
            if (don == null) return NotFound();

            if (don.TrangThai == "Đã hủy")
            {
                TempData["ErrorMessage"] = $"Đơn hàng #{id} đã bị khách hủy (Lý do: {don.LyDoHuy}), không thể cập nhật trạng thái!";
                return RedirectToAction(nameof(Index));
            }

            _context.DonBH_CapNhatTrangThai(id, trangThai);
            TempData["SuccessMessage"] = $"Đã cập nhật đơn #{id} sang trạng thái: {trangThai}";
            return RedirectToAction(nameof(Index));
        }
    }
}
