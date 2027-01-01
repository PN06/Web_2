using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebQLBH.Data;
using WebQLBH.Filters;
using WebQLBH.Models;

namespace WebQLBH.Controllers
{
    [RoleAuthorize("Admin")]
    public class XaPhuongsController : Controller
    {
        private readonly AppDbContext _context;
        public XaPhuongsController(AppDbContext context) => _context = context;

        public IActionResult Index() => View(_context.XaPhuong_DS());

        public IActionResult Details(byte id)
        {
            var xp = _context.XaPhuong_CT(id);
            return xp == null ? NotFound() : View(xp);
        }

        public IActionResult Create()
        {
            ViewBag.MaTinh = new SelectList(_context.Tinh_DS(), "MaTinh", "TenTinh");
            return View();
        }

        [HttpPost]
        public IActionResult Create(XaPhuong xp)
        {
            if (ModelState.IsValid)
            {
                _context.XaPhuong_Them(xp);
                return RedirectToAction(nameof(Index));
            }
            ViewBag.MaTinh = new SelectList(_context.Tinh_DS(), "MaTinh", "TenTinh", xp.MaTinh);
            return View(xp);
        }

        public IActionResult Update(byte id)
        {
            var xp = _context.XaPhuong_CT(id);
            if (xp == null) return NotFound();
            ViewBag.MaTinh = new SelectList(_context.Tinh_DS(), "MaTinh", "TenTinh", xp.MaTinh);
            return View(xp);
        }

        [HttpPost]
        public IActionResult Update(XaPhuong xp)
        {
            if (ModelState.IsValid)
            {
                _context.XaPhuong_Sua(xp);
                return RedirectToAction(nameof(Index));
            }
            ViewBag.MaTinh = new SelectList(_context.Tinh_DS(), "MaTinh", "TenTinh", xp.MaTinh);
            return View(xp);
        }

        public IActionResult Delete(byte id)
        {
            var xp = _context.XaPhuong_CT(id);
            return xp == null ? NotFound() : View(xp);
        }

        [HttpPost]
        public IActionResult DeleteConfirms(byte maXP)
        {
            _context.XaPhuong_Xoa(maXP);
            return RedirectToAction(nameof(Index));
        }
    }
}