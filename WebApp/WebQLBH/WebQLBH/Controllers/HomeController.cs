using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using WebQLBH.Data;
using WebQLBH.Models;

namespace WebQLBH.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        // Trang chủ khách hàng: chỉ lấy các sản phẩm đang hiện (TrangThai == true)
        public IActionResult Index()
        {
            var dsSanPhamHien = _context.SanPham_DS()
                                        .Where(x => x.TrangThai)
                                        .ToList();

            ViewBag.DanhSachNhom = _context.NhomSP_DS();
            return View(dsSanPhamHien);
        }

        public IActionResult HuongDanChonVot()
        {
            return View();
        }

        public IActionResult HuongDanMuaHang()
        {
            return View();
        }

        public IActionResult ChinhSachDoiTra()
        {
            return View();
        }

        public IActionResult LienHe()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
