using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebQLBH.Data;
using WebQLBH.Filters;
using WebQLBH.Models;

namespace WebQLBH.Controllers
{
    [RoleAuthorize("Admin")]
    public class DonMHsController : Controller
    {
        private readonly AppDbContext _context;
        public DonMHsController(AppDbContext context) => _context = context;

        public IActionResult Index() => View(_context.DonMH_DS());

        public IActionResult Details(byte id)
        {
            var dmh = _context.DonMH_CT(id);
            if (dmh == null) return NotFound();
            ViewBag.MaSP = new SelectList(_context.SanPham_DS(), "MaSP", "TenSP");
            return View(dmh);
        }

        public IActionResult Create()
        {
            ViewBag.MaNV = new SelectList(_context.NhanVien_DS(), "MaNV", "TenNV");
            ViewBag.MaNCC = new SelectList(_context.NhaCC_DS(), "MaNCC", "TenNCC");
            return View(new DonMH { NgayDat = DateTime.Now });
        }

        [HttpPost]
        public IActionResult Create(DonMH dmh)
        {
            if (ModelState.IsValid)
            {
                var maMoi = _context.DonMH_Them(dmh);
                return RedirectToAction(nameof(Details), new { id = maMoi });
            }
            ViewBag.MaNV = new SelectList(_context.NhanVien_DS(), "MaNV", "TenNV", dmh.MaNV);
            ViewBag.MaNCC = new SelectList(_context.NhaCC_DS(), "MaNCC", "TenNCC", dmh.MaNCC);
            return View(dmh);
        }

        public IActionResult Update(byte id)
        {
            var dmh = _context.DonMH_CT(id);
            if (dmh == null) return NotFound();
            ViewBag.MaNV = new SelectList(_context.NhanVien_DS(), "MaNV", "TenNV", dmh.MaNV);
            ViewBag.MaNCC = new SelectList(_context.NhaCC_DS(), "MaNCC", "TenNCC", dmh.MaNCC);
            return View(dmh);
        }

        [HttpPost]
        public IActionResult Update(DonMH dmh)
        {
            if (ModelState.IsValid)
            {
                _context.DonMH_Sua(dmh);
                return RedirectToAction(nameof(Index));
            }
            ViewBag.MaNV = new SelectList(_context.NhanVien_DS(), "MaNV", "TenNV", dmh.MaNV);
            ViewBag.MaNCC = new SelectList(_context.NhaCC_DS(), "MaNCC", "TenNCC", dmh.MaNCC);
            return View(dmh);
        }

        public IActionResult Delete(byte id)
        {
            var dmh = _context.DonMH_CT(id);
            return dmh == null ? NotFound() : View(dmh);
        }

        [HttpPost]
        public IActionResult DeleteConfirms(byte maDMH)
        {
            _context.DonMH_Xoa(maDMH);
            return RedirectToAction(nameof(Index));
        }
    }
}