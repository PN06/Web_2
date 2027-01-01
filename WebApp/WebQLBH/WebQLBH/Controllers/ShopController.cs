using Microsoft.AspNetCore.Mvc;
using WebQLBH.Data;
using WebQLBH.Helpers;

namespace WebQLBH.Controllers
{
    public class ShopController : Controller
    {
        private readonly AppDbContext _context;
        public ShopController(AppDbContext context) => _context = context;

        // Danh sách sản phẩm + Lọc theo nhóm + Tìm kiếm (Chỉ hiển thị SP đang hiện cho Khách hàng)
        public IActionResult Index(byte? nhom, byte? loai, string? keyword)
        {
            var ds = _context.SanPham_DS()
                             .Where(x => x.TrangThai)
                             .ToList();

            if (nhom.HasValue)
            {
                ds = ds.Where(x => x.MaNSP == nhom.Value).ToList();
                var nsp = _context.NhomSP_CT(nhom.Value);
                ViewBag.TieuDe = nsp != null ? nsp.TenNSP : "Danh Mục Sản Phẩm";
            }
            else if (loai.HasValue)
            {
                ds = ds.Where(x => x.MaLSP == loai.Value).ToList();
                var lsp = _context.LoaiSP_CT(loai.Value);
                ViewBag.TieuDe = lsp != null ? lsp.TenLSP : "Loại Sản Phẩm";
            }
            else if (!string.IsNullOrWhiteSpace(keyword))
            {
                ds = ds.Where(x => !string.IsNullOrEmpty(x.TenSP) &&
                                   x.TenSP.Contains(keyword.Trim(), StringComparison.OrdinalIgnoreCase))
                       .ToList();
                ViewBag.TieuDe = $"Kết quả tìm kiếm: \"{keyword}\"";
            }
            else
            {
                ViewBag.TieuDe = "Tất Cả Sản Phẩm Cầu Lông";
            }

            ViewBag.DanhSachNhom = _context.NhomSP_DS();
            ViewBag.NhomDangChon = nhom;
            return View(ds);
        }

        // GET: /Shop/Suggest?keyword=... (Chỉ gợi ý SP đang hiện)
        [HttpGet]
        public IActionResult Suggest(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return Json(new List<object>());
            }

            var key = keyword.Trim().ToLower();
            var vouchers = PricingHelper.VoucherHieuLuc(_context);
            var ketQua = _context.SanPham_DS()
                .Where(x => x.TrangThai &&
                            !string.IsNullOrEmpty(x.TenSP) &&
                            x.TenSP.ToLower().Contains(key))
                .Take(6)
                .Select(x => new
                {
                    maSP = x.MaSP,
                    tenSP = x.TenSP,
                    anhDD = x.AnhDD,
                    gia = PricingHelper.TinhGiaBan(vouchers, x.MaSP, x.DonGia),
                    phanTramGiam = PricingHelper.PhanTramGiam(vouchers, x.MaSP)
                })
                .ToList();

            return Json(ketQua);
        }

        // Chi tiết sản phẩm cho Khách hàng (Chặn xem nếu SP đang bị ẩn)
        public IActionResult Details(byte id)
        {
            var sp = _context.SanPham_CT(id);
            if (sp == null || !sp.TrangThai) return NotFound();
            return View(sp);
        }
    }
}
