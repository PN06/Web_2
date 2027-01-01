using Microsoft.AspNetCore.Mvc;
using WebQLBH.Models;
using WebQLBH.Data;
using WebQLBH.Filters;

namespace WebQLBH.Controllers
{
    [RequireAdminOrStaff] // Ràng buộc cho toàn bộ controller
    public class NhomSPController : Controller
    {
        private readonly AppDbContext _context;

        public NhomSPController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View(_context.NhomSP_DS());
        }

        public IActionResult Details(byte id)
        {
            if (id == 0) return NotFound();
            var item = _context.NhomSP_CT(id);
            if (item == null) return NotFound();
            return View(item);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(NhomSP model)
        {
            if (ModelState.IsValid)
            {
                _context.NhomSP_Them(model);
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        public IActionResult Update(byte id)
        {
            if (id == 0) return NotFound();
            var item = _context.NhomSP_CT(id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Update(NhomSP model)
        {
            if (ModelState.IsValid)
            {
                _context.NhomSP_Sua(model);
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        public IActionResult Delete(byte id)
        {
            if (id == 0) return NotFound();
            var item = _context.NhomSP_CT(id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost, ActionName("DeleteConfirms")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirms(byte maNSP)
        {
            _context.NhomSP_Xoa(maNSP);
            return RedirectToAction(nameof(Index));
        }
    }
}
