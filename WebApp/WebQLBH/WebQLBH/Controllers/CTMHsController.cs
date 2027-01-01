using Microsoft.AspNetCore.Mvc;
using WebQLBH.Data;
using WebQLBH.Filters;
using WebQLBH.Models;

namespace WebQLBH.Controllers
{
    [RoleAuthorize("Admin")]
    public class CTMHsController : Controller
    {
        private readonly AppDbContext _context;
        public CTMHsController(AppDbContext context) => _context = context;

        public IActionResult Index(byte? maDMH)
        {
            if (maDMH.HasValue)
            {
                ViewBag.MaDMH = maDMH.Value;
                return View(_context.CTMH_DS(maDMH.Value));
            }
            var all = new List<CTMH>();
            foreach (var d in _context.DonMH_DS()) all.AddRange(_context.CTMH_DS(d.MaDMH));
            return View(all);
        }

        [HttpPost]
        public IActionResult Create(CTMH ct)
        {
            _context.CTMH_Them(ct);
            return RedirectToAction("Details", "DonMHs", new { id = ct.MaDMH });
        }

        [HttpPost]
        public IActionResult Update(CTMH ct)
        {
            _context.CTMH_Sua(ct);
            return RedirectToAction("Details", "DonMHs", new { id = ct.MaDMH });
        }

        [HttpPost]
        public IActionResult DeleteConfirms(byte maDMH, byte maSP)
        {
            _context.CTMH_Xoa(maDMH, maSP);
            return RedirectToAction("Details", "DonMHs", new { id = maDMH });
        }
    }
}