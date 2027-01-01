using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebQLBH.Data;
using WebQLBH.Filters;
using WebQLBH.Models;

namespace WebQLBH.Controllers
{
    [RoleAuthorize("Admin")]
    public class NhaCCsController : Controller
    {
        private readonly AppDbContext _context;
        public NhaCCsController(AppDbContext context) => _context = context;

        public IActionResult Index() => View(_context.NhaCC_DS());

        public IActionResult Details(byte id)
        {
            var ncc = _context.NhaCC_CT(id);
            return ncc == null ? NotFound() : View(ncc);
        }

        public IActionResult Create()
        {
            ViewBag.MaXP = new SelectList(_context.XaPhuong_DS(), "MaXP", "TenXP");
            return View();
        }

        [HttpPost]
        public IActionResult Create(NhaCC ncc)
        {
            if (ModelState.IsValid)
            {
                _context.NhaCC_Them(ncc);
                return RedirectToAction(nameof(Index));
            }
            ViewBag.MaXP = new SelectList(_context.XaPhuong_DS(), "MaXP", "TenXP", ncc.MaXP);
            return View(ncc);
        }

        public IActionResult Update(byte id)
        {
            var ncc = _context.NhaCC_CT(id);
            if (ncc == null) return NotFound();
            ViewBag.MaXP = new SelectList(_context.XaPhuong_DS(), "MaXP", "TenXP", ncc.MaXP);
            return View(ncc);
        }

        [HttpPost]
        public IActionResult Update(NhaCC ncc)
        {
            if (ModelState.IsValid)
            {
                _context.NhaCC_Sua(ncc);
                return RedirectToAction(nameof(Index));
            }
            ViewBag.MaXP = new SelectList(_context.XaPhuong_DS(), "MaXP", "TenXP", ncc.MaXP);
            return View(ncc);
        }

        public IActionResult Delete(byte id)
        {
            var ncc = _context.NhaCC_CT(id);
            return ncc == null ? NotFound() : View(ncc);
        }

        [HttpPost]
        public IActionResult DeleteConfirms(byte maNCC)
        {
            _context.NhaCC_Xoa(maNCC);
            return RedirectToAction(nameof(Index));
        }
    }
}