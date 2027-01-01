using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebQLBH.Data;
using WebQLBH.Helpers;
using WebQLBH.Models;
using WebQLBH.Filters;

namespace WebQLBH.Controllers
{
    [RequireAdminOrStaff] // Ràng buộc cho toàn bộ controller
    public class SanPhamController : Controller
    {
        private readonly AppDbContext _context;

        public SanPhamController(AppDbContext context)
        {
            _context = context;
        }

        private void LoadDropdowns(byte? maNSP = null, byte? maLSP = null, byte? maDV = null, int? maVoucher = null)
        {
            ViewBag.MaNSP = new SelectList(_context.NhomSP_DS(), "MaNSP", "TenNSP", maNSP);
            ViewBag.MaLSP = new SelectList(_context.LoaiSP_DS(), "MaLSP", "TenLSP", maLSP);
            ViewBag.MaDV = new SelectList(_context.DonViTinh_DS(), "MaDV", "TenDVT", maDV);

            var dsVoucher = _context.Vouchers
                .Where(v => v.TrangThai && v.MaSP != null) // voucher toàn shop tự áp dụng, không cần chọn
                .Select(v => new
                {
                    v.MaVoucher,
                    HienThi = $"{v.MaCode} (-{v.PhanTramGiam}%) - đang gắn SP #{v.MaSP}"
                })
                .ToList();
            ViewBag.Vouchers = new SelectList(dsVoucher, "MaVoucher", "HienThi", maVoucher);
        }

        private void XuLyDanhMucMoi(SanPham model, string? tenNSPMoi, string? tenLSPMoi, string? tenDVTMoi)
        {
            if (!string.IsNullOrWhiteSpace(tenNSPMoi))
            {
                var ten = tenNSPMoi.Trim();
                var nspCu = _context.NhomSP_DS()
                                    .FirstOrDefault(x => x.TenNSP.Equals(ten, StringComparison.OrdinalIgnoreCase));
                if (nspCu != null)
                {
                    model.MaNSP = nspCu.MaNSP;
                }
                else
                {
                    // Mã do database tự cấp nên phải đọc lại theo tên vừa thêm
                    _context.NhomSP_Them(new NhomSP { TenNSP = ten });
                    model.MaNSP = _context.NhomSP_DS()
                        .First(x => x.TenNSP.Equals(ten, StringComparison.OrdinalIgnoreCase)).MaNSP;
                }
                ModelState.Remove("MaNSP");
            }

            if (!string.IsNullOrWhiteSpace(tenLSPMoi))
            {
                var ten = tenLSPMoi.Trim();
                var lspCu = _context.LoaiSP_DS()
                                    .FirstOrDefault(x => x.TenLSP.Equals(ten, StringComparison.OrdinalIgnoreCase));
                if (lspCu != null)
                {
                    model.MaLSP = lspCu.MaLSP;
                }
                else
                {
                    // Mã do database tự cấp nên phải đọc lại theo tên vừa thêm
                    _context.LoaiSP_Them(new LoaiSP { TenLSP = ten, MaNSP = model.MaNSP });
                    model.MaLSP = _context.LoaiSP_DS()
                        .First(x => x.TenLSP.Equals(ten, StringComparison.OrdinalIgnoreCase)).MaLSP;
                }
                ModelState.Remove("MaLSP");
            }

            if (!string.IsNullOrWhiteSpace(tenDVTMoi))
            {
                var ten = tenDVTMoi.Trim();
                var dvCu = _context.DonViTinh_DS()
                                   .FirstOrDefault(x => x.TenDVT.Equals(ten, StringComparison.OrdinalIgnoreCase));
                if (dvCu != null)
                {
                    model.MaDV = dvCu.MaDV;
                }
                else
                {
                    // Mã do database tự cấp nên phải đọc lại theo tên vừa thêm
                    _context.DonViTinh_Them(new DonViTinh { TenDVT = ten });
                    model.MaDV = _context.DonViTinh_DS()
                        .First(x => x.TenDVT.Equals(ten, StringComparison.OrdinalIgnoreCase)).MaDV;
                }
                ModelState.Remove("MaDV");
            }
        }

        // Voucher riêng đang gắn với sản phẩm (cũng là giá trị hiện sẵn trên form sửa)
        private Voucher? VoucherRieng(byte maSP) =>
            _context.Vouchers.Where(v => v.MaSP == maSP && v.TrangThai)
                .OrderBy(v => v.MaVoucher)
                .FirstOrDefault();

        private void CapNhatVoucherSanPham(byte maSP, int? maVoucher)
        {
            var hienTai = VoucherRieng(maSP);
            if (hienTai?.MaVoucher == maVoucher) return;

            // MaSP = NULL nghĩa là giảm giá TOÀN SHOP, nên gỡ voucher riêng bằng cách tắt nó đi
            if (hienTai != null) hienTai.TrangThai = false;

            // Voucher toàn shop (MaSP == null) vốn đã áp dụng cho sản phẩm này, không cần gắn
            var voucherMoi = maVoucher.HasValue ? _context.Vouchers.Find(maVoucher.Value) : null;
            if (voucherMoi != null && voucherMoi.MaSP != null)
                voucherMoi.MaSP = maSP;

            _context.SaveChanges();
        }

        // Lưu vào wwwroot/images/sanpham, đúng nơi các trang khách hàng đọc ảnh. Trả về null nếu không phải ảnh.
        private static string? LuuAnh(IFormFile fAnh)
        {
            var duoi = Path.GetExtension(fAnh.FileName).ToLowerInvariant();
            if (duoi is not (".jpg" or ".jpeg" or ".png" or ".webp" or ".gif")) return null;

            var thuMuc = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "sanpham");
            Directory.CreateDirectory(thuMuc);
            var tenFile = Guid.NewGuid().ToString("N") + duoi;
            using var stream = new FileStream(Path.Combine(thuMuc, tenFile), FileMode.Create);
            fAnh.CopyTo(stream);
            return tenFile;
        }

        public IActionResult Index()
        {
            if (!RoleHelper.IsStaffOrAdmin(HttpContext))
            {
                TempData["ErrorMessage"] = "Vui lòng đăng nhập tài khoản Nhân viên hoặc Admin để truy cập kho sản phẩm!";
                return RedirectToAction("Login", "Account");
            }

            return View(_context.SanPham_DS());
        }

        public IActionResult Details(byte id)
        {
            if (!RoleHelper.IsStaffOrAdmin(HttpContext))
            {
                TempData["ErrorMessage"] = "Vui lòng đăng nhập tài khoản Nhân viên hoặc Admin để xem chi tiết sản phẩm!";
                return RedirectToAction("Login", "Account");
            }

            if (id == 0) return NotFound();
            var item = _context.SanPham_CT(id);
            if (item == null) return NotFound();
            return View(item);
        }

        public IActionResult Create()
        {
            if (!RoleHelper.IsAdmin(HttpContext))
            {
                TempData["ErrorMessage"] = "Chỉ Admin mới có quyền thêm sản phẩm!";
                return RedirectToAction(nameof(Index));
            }

            LoadDropdowns();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(SanPham model, IFormFile? fAnh, string? TenNSPMoi, string? TenLSPMoi, string? TenDVTMoi, int? MaVoucher)
        {
            if (!RoleHelper.IsAdmin(HttpContext))
            {
                TempData["ErrorMessage"] = "Chỉ Admin mới có quyền thêm sản phẩm!";
                return RedirectToAction(nameof(Index));
            }

            XuLyDanhMucMoi(model, TenNSPMoi, TenLSPMoi, TenDVTMoi);

            if (fAnh != null && fAnh.Length > 0)
            {
                var tenFile = LuuAnh(fAnh);
                if (tenFile == null)
                    ModelState.AddModelError("AnhDD", "Chỉ nhận ảnh .jpg, .jpeg, .png, .webp hoặc .gif.");
                else
                    model.AnhDD = tenFile;
            }

            if (ModelState.IsValid)
            {
                byte maSP = _context.SanPham_Them(model);
                CapNhatVoucherSanPham(maSP, MaVoucher);
                return RedirectToAction(nameof(Index));
            }

            LoadDropdowns(model.MaNSP, model.MaLSP, model.MaDV, MaVoucher);
            return View(model);
        }

        public IActionResult Update(byte id)
        {
            if (!RoleHelper.IsAdmin(HttpContext))
            {
                TempData["ErrorMessage"] = "Chỉ Admin mới có quyền sửa sản phẩm!";
                return RedirectToAction(nameof(Index));
            }

            if (id == 0) return NotFound();
            var item = _context.SanPham_CT(id);
            if (item == null) return NotFound();

            var voucherHienTai = VoucherRieng(id)?.MaVoucher;

            LoadDropdowns(item.MaNSP, item.MaLSP, item.MaDV, voucherHienTai);
            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Update(SanPham model, IFormFile? fAnh, string? TenNSPMoi, string? TenLSPMoi, string? TenDVTMoi, int? MaVoucher)
        {
            if (!RoleHelper.IsAdmin(HttpContext))
            {
                TempData["ErrorMessage"] = "Chỉ Admin mới có quyền sửa sản phẩm!";
                return RedirectToAction(nameof(Index));
            }

            XuLyDanhMucMoi(model, TenNSPMoi, TenLSPMoi, TenDVTMoi);

            if (fAnh != null && fAnh.Length > 0)
            {
                var tenFile = LuuAnh(fAnh);
                if (tenFile == null)
                    ModelState.AddModelError("AnhDD", "Chỉ nhận ảnh .jpg, .jpeg, .png, .webp hoặc .gif.");
                else
                    model.AnhDD = tenFile;
            }

            if (ModelState.IsValid)
            {
                _context.SanPham_Sua(model);
                CapNhatVoucherSanPham(model.MaSP, MaVoucher);
                return RedirectToAction(nameof(Index));
            }

            LoadDropdowns(model.MaNSP, model.MaLSP, model.MaDV, MaVoucher);
            return View(model);
        }

        // Bật/tắt trạng thái ẩn/hiện sản phẩm
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ToggleTrangThai(byte id)
        {
            var sp = _context.SanPham.FirstOrDefault(x => x.MaSP == id);
            if (sp == null) return NotFound();

            sp.TrangThai = !sp.TrangThai;
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        // Trang xác nhận xóa thủ công
        public IActionResult Delete(byte id)
        {
            if (!RoleHelper.IsAdmin(HttpContext))
            {
                TempData["ErrorMessage"] = "Chỉ Admin mới có quyền xóa sản phẩm!";
                return RedirectToAction(nameof(Index));
            }

            if (id == 0) return NotFound();
            var item = _context.SanPham_CT(id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost, ActionName("DeleteConfirms")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirms(byte maSP)
        {
            if (!RoleHelper.IsAdmin(HttpContext))
            {
                TempData["ErrorMessage"] = "Chỉ Admin mới có quyền xóa sản phẩm!";
                return RedirectToAction(nameof(Index));
            }

            _context.SanPham_Xoa(maSP);
            return RedirectToAction(nameof(Index));
        }
    }
}
