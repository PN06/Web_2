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
                .Where(v => v.TrangThai)
                .Select(v => new
                {
                    v.MaVoucher,
                    HienThi = $"{v.MaCode} (-{v.PhanTramGiam}%)"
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
                    byte maMoi = (byte)(_context.NhomSP_DS().Select(x => x.MaNSP).DefaultIfEmpty((byte)0).Max() + 1);
                    _context.NhomSP_Them(new NhomSP { MaNSP = maMoi, TenNSP = ten });
                    model.MaNSP = maMoi;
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
                    byte maMoi = (byte)(_context.LoaiSP_DS().Select(x => x.MaLSP).DefaultIfEmpty((byte)0).Max() + 1);
                    _context.LoaiSP_Them(new LoaiSP { MaLSP = maMoi, TenLSP = ten, MaNSP = model.MaNSP });
                    model.MaLSP = maMoi;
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
                    byte maMoi = (byte)(_context.DonViTinh_DS().Select(x => x.MaDV).DefaultIfEmpty((byte)0).Max() + 1);
                    _context.DonViTinh_Them(new DonViTinh { MaDV = maMoi, TenDVT = ten });
                    model.MaDV = maMoi;
                }
                ModelState.Remove("MaDV");
            }
        }

        private void CapNhatVoucherSanPham(byte maSP, int? maVoucher)
        {
            // Gỡ sản phẩm này khỏi các voucher riêng cũ (nếu có)
            var voucherCu = _context.Vouchers.Where(v => v.MaSP == maSP).ToList();
            foreach (var v in voucherCu)
            {
                v.MaSP = null;
            }

            // Nếu người dùng chọn voucher mới thì gắn cho sản phẩm này
            if (maVoucher.HasValue)
            {
                var voucherMoi = _context.Vouchers.Find(maVoucher.Value);
                if (voucherMoi != null)
                {
                    voucherMoi.MaSP = maSP;
                }
            }

            _context.SaveChanges();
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

            if (ModelState.IsValid)
            {
                if (fAnh != null && fAnh.Length > 0)
                {
                    var fileName = Path.GetFileName(fAnh.FileName);
                    var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images", fileName);
                    using (var stream = new FileStream(path, FileMode.Create))
                    {
                        fAnh.CopyTo(stream);
                    }
                    model.AnhDD = fileName;
                }

                _context.SanPham_Them(model);
                CapNhatVoucherSanPham(model.MaSP, MaVoucher);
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

            var voucherHienTai = _context.Vouchers
                .FirstOrDefault(v => v.MaSP == id && v.TrangThai)?.MaVoucher;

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

            if (ModelState.IsValid)
            {
                if (fAnh != null && fAnh.Length > 0)
                {
                    var fileName = Path.GetFileName(fAnh.FileName);
                    var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images", fileName);
                    using (var stream = new FileStream(path, FileMode.Create))
                    {
                        fAnh.CopyTo(stream);
                    }
                    model.AnhDD = fileName;
                }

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
