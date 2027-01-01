using Microsoft.AspNetCore.Mvc;
using WebQLBH.Data;
using WebQLBH.Filters;
using WebQLBH.Models;

namespace WebQLBH.Controllers
{
    [RoleAuthorize("Admin")]
    public class TinhsController : Controller
    {
        private readonly AppDbContext _context;
        public TinhsController(AppDbContext context) => _context = context;

        public IActionResult Index() => View(_context.Tinh_DS());

        public IActionResult Details(byte id)
        {
            var t = _context.Tinh_CT(id);
            return t == null ? NotFound() : View(t);
        }

        public IActionResult Create() => View();

        [HttpPost]
        public IActionResult Create(Tinh t)
        {
            if (ModelState.IsValid)
            {
                _context.Tinh_Them(t);
                return RedirectToAction(nameof(Index));
            }
            return View(t);
        }

        public IActionResult Update(byte id)
        {
            var t = _context.Tinh_CT(id);
            return t == null ? NotFound() : View(t);
        }

        [HttpPost]
        public IActionResult Update(Tinh t)
        {
            if (ModelState.IsValid)
            {
                _context.Tinh_Sua(t);
                return RedirectToAction(nameof(Index));
            }
            return View(t);
        }

        public IActionResult Delete(byte id)
        {
            var t = _context.Tinh_CT(id);
            return t == null ? NotFound() : View(t);
        }

        [HttpPost]
        public IActionResult DeleteConfirms(byte maTinh)
        {
            _context.Tinh_Xoa(maTinh);
            return RedirectToAction(nameof(Index));
        }
    }
}