using Microsoft.AspNetCore.Mvc;
using WebQLBH.Models;
using WebQLBH.Data;
using WebQLBH.Filters;

namespace WebQLBH.Controllers
{
    [RequireAdminOrStaff] // Ràng buộc cho toàn bộ controller
    public class DonViTinhController : Controller
    {
        private readonly AppDbContext _context;

        public DonViTinhController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View(_context.DonViTinh_DS());
        }

        public IActionResult Details(byte id)
        {
            if (id == 0) return NotFound();
            var item = _context.DonViTinh_CT(id);
            if (item == null) return NotFound();
            return View(item);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(DonViTinh model)
        {
            if (ModelState.IsValid)
            {
                _context.DonViTinh_Them(model);
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        public IActionResult Update(byte id)
        {
            if (id == 0) return NotFound();
            var item = _context.DonViTinh_CT(id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Update(DonViTinh model)
        {
            if (ModelState.IsValid)
            {
                _context.DonViTinh_Sua(model);
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        public IActionResult Delete(byte id)
        {
            if (id == 0) return NotFound();
            var item = _context.DonViTinh_CT(id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost, ActionName("DeleteConfirms")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirms(byte maDV)
        {
            _context.DonViTinh_Xoa(maDV);
            return RedirectToAction(nameof(Index));
        }
    }
}
