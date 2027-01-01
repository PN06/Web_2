using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebQLBH.Data;
using WebQLBH.Filters;
using WebQLBH.Models;

namespace WebQLBH.Controllers
{
    [RoleAuthorize("Admin")]
    public class NhanViensController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public NhanViensController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public IActionResult Index() => View(_context.NhanVien_DS());

        public IActionResult Details(byte id)
        {
            var nv = _context.NhanVien_CT(id);
            return nv == null ? NotFound() : View(nv);
        }

        public IActionResult Create()
        {
            ViewBag.MaPB = new SelectList(_context.PhongBan_DS(), "MaPB", "TenPB");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(NhanVien nv, IFormFile? fileAnh)
        {
            if (ModelState.IsValid)
            {
                if (fileAnh != null && fileAnh.Length > 0)
                {
                    var folder = Path.Combine(_env.WebRootPath, "images", "nhanvien");
                    Directory.CreateDirectory(folder);
                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(fileAnh.FileName);
                    using var stream = new FileStream(Path.Combine(folder, fileName), FileMode.Create);
                    await fileAnh.CopyToAsync(stream);
                    nv.AnhNV = fileName;
                }
                _context.NhanVien_Them(nv);
                return RedirectToAction(nameof(Index));
            }
            ViewBag.MaPB = new SelectList(_context.PhongBan_DS(), "MaPB", "TenPB", nv.MaPB);
            return View(nv);
        }

        public IActionResult Update(byte id)
        {
            var nv = _context.NhanVien_CT(id);
            if (nv == null) return NotFound();
            ViewBag.MaPB = new SelectList(_context.PhongBan_DS(), "MaPB", "TenPB", nv.MaPB);
            return View(nv);
        }

        [HttpPost]
        public async Task<IActionResult> Update(NhanVien nv, IFormFile? fileAnh)
        {
            ModelState.Remove("MatKhau"); // bỏ trống = giữ mật khẩu cũ
            if (ModelState.IsValid)
            {
                if (fileAnh != null && fileAnh.Length > 0)
                {
                    var folder = Path.Combine(_env.WebRootPath, "images", "nhanvien");
                    Directory.CreateDirectory(folder);
                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(fileAnh.FileName);
                    using var stream = new FileStream(Path.Combine(folder, fileName), FileMode.Create);
                    await fileAnh.CopyToAsync(stream);
                    nv.AnhNV = fileName;
                }
                _context.NhanVien_Sua(nv);
                return RedirectToAction(nameof(Index));
            }
            ViewBag.MaPB = new SelectList(_context.PhongBan_DS(), "MaPB", "TenPB", nv.MaPB);
            return View(nv);
        }

        public IActionResult Delete(byte id)
        {
            var nv = _context.NhanVien_CT(id);
            return nv == null ? NotFound() : View(nv);
        }

        [HttpPost]
        public IActionResult DeleteConfirms(byte maNV)
        {
            _context.NhanVien_Xoa(maNV);
            return RedirectToAction(nameof(Index));
        }
    }
}