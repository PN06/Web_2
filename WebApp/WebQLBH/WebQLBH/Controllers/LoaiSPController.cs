using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebQLBH.Models;
using WebQLBH.Data;
using WebQLBH.Filters;

namespace WebQLBH.Controllers
{
    [RequireAdminOrStaff]
    public class LoaiSPController : Controller
    {
        private readonly AppDbContext _context;

        public LoaiSPController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View(_context.LoaiSP_DS());
        }

        public IActionResult Details(byte id)
        {
            if (id == 0) return NotFound();
            var item = _context.LoaiSP_CT(id);
            if (item == null) return NotFound();
            return View(item);
        }

        public IActionResult Create()
        {
            ViewBag.MaNSP = new SelectList(_context.NhomSP_DS(), "MaNSP", "TenNSP");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(LoaiSP model)
        {
            if (ModelState.IsValid)
            {
                _context.LoaiSP_Them(model);
                return RedirectToAction(nameof(Index));
            }
            ViewBag.MaNSP = new SelectList(_context.NhomSP_DS(), "MaNSP", "TenNSP", model.MaNSP);
            return View(model);
        }

        public IActionResult Update(byte id)
        {
            if (id == 0) return NotFound();
            var item = _context.LoaiSP_CT(id);
            if (item == null) return NotFound();
            ViewBag.MaNSP = new SelectList(_context.NhomSP_DS(), "MaNSP", "TenNSP", item.MaNSP);
            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Update(LoaiSP model)
        {
            if (ModelState.IsValid)
            {
                _context.LoaiSP_Sua(model);
                return RedirectToAction(nameof(Index));
            }
            ViewBag.MaNSP = new SelectList(_context.NhomSP_DS(), "MaNSP", "TenNSP", model.MaNSP);
            return View(model);
        }

        public IActionResult Delete(byte id)
        {
            if (id == 0) return NotFound();
            var item = _context.LoaiSP_CT(id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost, ActionName("DeleteConfirms")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirms(byte MaLSP)
        {
            _context.LoaiSP_Xoa(MaLSP);
            return RedirectToAction(nameof(Index));
        }
    }
}
