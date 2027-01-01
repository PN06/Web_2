using Microsoft.AspNetCore.Mvc;
using WebQLBH.Data;
using WebQLBH.Filters;
using WebQLBH.Helpers;
using WebQLBH.Models;

namespace WebQLBH.Controllers
{
    [RequireAdminOrStaff]
    public class CTBHsController : Controller
    {
        private readonly AppDbContext _context;
        public CTBHsController(AppDbContext context) => _context = context;

        public IActionResult Index(byte? maDBH)
        {
            if (maDBH.HasValue)
            {
                ViewBag.MaDBH = maDBH.Value;
                return View(_context.CTBH_DS(maDBH.Value));
            }
            var all = new List<CTBH>();
            foreach (var d in _context.DonBH_DS()) all.AddRange(_context.CTBH_DS(d.MaDBH));
            return View(all);
        }

        [HttpPost]
        [RoleAuthorize("Admin")]
        public IActionResult Create(CTBH ct)
        {
            if (ct.DGB == 0)
            {
                var sp = _context.SanPham_CT(ct.MaSP);
                if (sp != null)
                    ct.DGB = PricingHelper.TinhGiaBan(PricingHelper.VoucherHieuLuc(_context), sp.MaSP, sp.DonGia);
            }
            _context.CTBH_Them(ct);
            return RedirectToAction("Details", "DonBHs", new { id = ct.MaDBH });
        }

        [HttpPost]
        [RoleAuthorize("Admin")]
        public IActionResult Update(CTBH ct)
        {
            _context.CTBH_Sua(ct);
            return RedirectToAction("Details", "DonBHs", new { id = ct.MaDBH });
        }

        [HttpPost]
        [RoleAuthorize("Admin")]
        public IActionResult DeleteConfirms(byte maDBH, byte maSP)
        {
            _context.CTBH_Xoa(maDBH, maSP);
            return RedirectToAction("Details", "DonBHs", new { id = maDBH });
        }
    }
}