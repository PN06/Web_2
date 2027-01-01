using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebQLBH.Data;
using WebQLBH.Filters;
using WebQLBH.Helpers;
using WebQLBH.Models;

namespace WebQLBH.Controllers
{
    [RequireAdminOrStaff]
    public class VoucherController : Controller
    {
        private readonly AppDbContext _context;

        public VoucherController(AppDbContext context)
        {
            _context = context;
        }

        private void LoadSanPhamDropdown(byte? maSP = null)
        {
            ViewBag.MaSP = new SelectList(_context.SanPham_DS(), "MaSP", "TenSP", maSP);
        }

        public IActionResult Index()
        {
            var ds = _context.Vouchers
                .Include(v => v.SanPham)
                .OrderByDescending(v => v.MaVoucher)
                .ToList();
            return View(ds);
        }

        public IActionResult Create()
        {
            if (!RoleHelper.IsAdmin(HttpContext))
            {
                TempData["ErrorMessage"] = "Chỉ Admin mới có quyền tạo voucher!";
                return RedirectToAction(nameof(Index));
            }
            LoadSanPhamDropdown();
            return View(new Voucher());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Voucher model)
        {
            if (!RoleHelper.IsAdmin(HttpContext))
            {
                TempData["ErrorMessage"] = "Chỉ Admin mới có quyền tạo voucher!";
                return RedirectToAction(nameof(Index));
            }

            if (model.NgayKetThuc < model.NgayBatDau)
                ModelState.AddModelError("NgayKetThuc", "Ngày kết thúc phải sau hoặc bằng ngày bắt đầu.");

            model.MaCode = (model.MaCode ?? "").Trim().ToUpper();
            if (_context.Vouchers.Any(v => v.MaCode == model.MaCode))
                ModelState.AddModelError("MaCode", "Mã voucher này đã tồn tại.");

            if (ModelState.IsValid)
            {
                _context.Vouchers.Add(model);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            LoadSanPhamDropdown(model.MaSP);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Toggle(int id)
        {
            if (!RoleHelper.IsAdmin(HttpContext))
            {
                TempData["ErrorMessage"] = "Chỉ Admin mới có quyền bật/tắt voucher!";
                return RedirectToAction(nameof(Index));
            }

            var v = _context.Vouchers.Find(id);
            if (v == null) return NotFound();

            v.TrangThai = !v.TrangThai;
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }
}
