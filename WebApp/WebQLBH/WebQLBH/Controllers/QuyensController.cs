using Microsoft.AspNetCore.Mvc;
using WebQLBH.Data;
using WebQLBH.Filters;
using WebQLBH.Models;

namespace WebQLBH.Controllers
{
    [RoleAuthorize("Admin")]
    public class QuyensController : Controller
    {
        private readonly AppDbContext _context;
        public QuyensController(AppDbContext context) => _context = context;

        public IActionResult Index() => View(_context.Quyen_DS());

        public IActionResult Details(byte id)
        {
            var q = _context.Quyen_CT(id);
            return q == null ? NotFound() : View(q);
        }

        public IActionResult Create() => View();

        [HttpPost]
        public IActionResult Create(Quyen q)
        {
            if (ModelState.IsValid)
            {
                _context.Quyen_Them(q);
                return RedirectToAction(nameof(Index));
            }
            return View(q);
        }

        public IActionResult Update(byte id)
        {
            var q = _context.Quyen_CT(id);
            return q == null ? NotFound() : View(q);
        }

        [HttpPost]
        public IActionResult Update(Quyen q)
        {
            if (ModelState.IsValid)
            {
                _context.Quyen_Sua(q);
                return RedirectToAction(nameof(Index));
            }
            return View(q);
        }

        public IActionResult Delete(byte id)
        {
            var q = _context.Quyen_CT(id);
            return q == null ? NotFound() : View(q);
        }

        [HttpPost]
        public IActionResult DeleteConfirms(byte maQuyen)
        {
            _context.Quyen_Xoa(maQuyen);
            return RedirectToAction(nameof(Index));
        }
    }
}