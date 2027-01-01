using Microsoft.AspNetCore.Mvc;
using WebQLBH.Data;
using WebQLBH.Filters;
using WebQLBH.Models;

namespace WebQLBH.Controllers
{
    [RoleAuthorize("Admin")]
    public class PhongBansController : Controller
    {
        private readonly AppDbContext _context;
        public PhongBansController(AppDbContext context) => _context = context;

        public IActionResult Index() => View(_context.PhongBan_DS());

        public IActionResult Details(byte id)
        {
            var pb = _context.PhongBan_CT(id);
            return pb == null ? NotFound() : View(pb);
        }

        public IActionResult Create() => View();

        [HttpPost]
        public IActionResult Create(PhongBan pb)
        {
            if (ModelState.IsValid)
            {
                _context.PhongBan_Them(pb);
                return RedirectToAction(nameof(Index));
            }
            return View(pb);
        }

        public IActionResult Update(byte id)
        {
            var pb = _context.PhongBan_CT(id);
            return pb == null ? NotFound() : View(pb);
        }

        [HttpPost]
        public IActionResult Update(PhongBan pb)
        {
            if (ModelState.IsValid)
            {
                _context.PhongBan_Sua(pb);
                return RedirectToAction(nameof(Index));
            }
            return View(pb);
        }

        public IActionResult Delete(byte id)
        {
            var pb = _context.PhongBan_CT(id);
            return pb == null ? NotFound() : View(pb);
        }

        [HttpPost]
        public IActionResult DeleteConfirms(byte maPB)
        {
            _context.PhongBan_Xoa(maPB);
            return RedirectToAction(nameof(Index));
        }
    }
}