using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebQLBH.Data;
using WebQLBH.Filters;
using WebQLBH.Models;

namespace WebQLBH.Controllers
{
    [RequireAdminOrStaff]
    public class KhachHangsController : Controller
    {
        private readonly AppDbContext _context;
        public KhachHangsController(AppDbContext context) => _context = context;

        public IActionResult Index() => View(_context.KhachHang_DS());

        public IActionResult Details(byte id)
        {
            var kh = _context.KhachHang_CT(id);
            return kh == null ? NotFound() : View(kh);
        }

        public IActionResult Create()
        {
            ViewBag.MaXP = new SelectList(_context.XaPhuong_DS(), "MaXP", "TenXP");
            return View();
        }

        [HttpPost]
        public IActionResult Create(KhachHang kh)
        {
            if (ModelState.IsValid)
            {
                _context.KhachHang_Them(kh);
                return RedirectToAction(nameof(Index));
            }
            ViewBag.MaXP = new SelectList(_context.XaPhuong_DS(), "MaXP", "TenXP", kh.MaXP);
            return View(kh);
        }

        public IActionResult Update(byte id)
        {
            var kh = _context.KhachHang_CT(id);
            if (kh == null) return NotFound();
            ViewBag.MaXP = new SelectList(_context.XaPhuong_DS(), "MaXP", "TenXP", kh.MaXP);
            return View(kh);
        }

        [HttpPost]
        public IActionResult Update(KhachHang kh)
        {
            ModelState.Remove("MatKhau"); // bỏ trống = giữ mật khẩu cũ
            if (ModelState.IsValid)
            {
                _context.KhachHang_Sua(kh);
                return RedirectToAction(nameof(Index));
            }
            ViewBag.MaXP = new SelectList(_context.XaPhuong_DS(), "MaXP", "TenXP", kh.MaXP);
            return View(kh);
        }

        public IActionResult Delete(byte id)
        {
            var kh = _context.KhachHang_CT(id);
            return kh == null ? NotFound() : View(kh);
        }

        [HttpPost]
        public IActionResult DeleteConfirms(byte maKH)
        {
            _context.KhachHang_Xoa(maKH);
            return RedirectToAction(nameof(Index));
        }
    }
}