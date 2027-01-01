using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebQLBH.Data;
using WebQLBH.Filters;
using WebQLBH.Models;

namespace WebQLBH.Controllers
{
    [RoleAuthorize("Admin")]
    public class PhanQuyensController : Controller
    {
        private readonly AppDbContext _context;
        public PhanQuyensController(AppDbContext context) => _context = context;

        private void LoadDropdowns(byte? selectedQuyen = null, byte? selectedNV = null)
        {
            var dsNhanVien = _context.NhanVien_DS()
                .Select(nv => new
                {
                    nv.MaNV,
                    HoTen = $"{nv.HoNV} {nv.TenNV} ({nv.TenDN})"
                }).ToList();

            ViewBag.MaQuyen = new SelectList(_context.Quyen_DS(), "MaQuyen", "TenQuyen", selectedQuyen);
            ViewBag.MaNV = new SelectList(dsNhanVien, "MaNV", "HoTen", selectedNV);
        }

        public IActionResult Index() => View(_context.PhanQuyen_DS());

        public IActionResult Create()
        {
            LoadDropdowns();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(PhanQuyen pq)
        {
            var dsHienTai = _context.PhanQuyen_DS();

            // 1. Chặn gán thêm quyền Admin (MaQuyen == 1) nếu hệ thống đã có Admin
            if (pq.MaQuyen == 1 && dsHienTai.Any(x => x.MaQuyen == 1))
            {
                TempData["ErrorMessage"] = "Hệ thống chỉ cho phép duy nhất 1 Quản trị viên (Admin)! Không thể gán thêm quyền này.";
                LoadDropdowns(pq.MaQuyen, pq.MaNV);
                return View(pq);
            }

            // 2. Kiểm tra trùng cặp (MaQuyen, MaNV)
            if (dsHienTai.Any(x => x.MaQuyen == pq.MaQuyen && x.MaNV == pq.MaNV))
            {
                TempData["ErrorMessage"] = "Nhân viên này đã được gán quyền này trước đó!";
                LoadDropdowns(pq.MaQuyen, pq.MaNV);
                return View(pq);
            }

            _context.PhanQuyen_Them(pq.MaQuyen, pq.MaNV);
            TempData["SuccessMessage"] = "Phân quyền nhân viên thành công!";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(byte maQuyen, byte maNV)
        {
            var pq = _context.PhanQuyen_DS().FirstOrDefault(x => x.MaQuyen == maQuyen && x.MaNV == maNV);
            return pq == null ? NotFound() : View(pq);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirms(byte maQuyen, byte maNV)
        {
            // Bảo vệ tài khoản Admin duy nhất khỏi việc bị gỡ quyền dẫn đến mất quyền quản trị hệ thống
            if (maQuyen == 1)
            {
                TempData["ErrorMessage"] = "Không thể xóa quyền của Quản trị viên (Admin) duy nhất của hệ thống!";
                return RedirectToAction(nameof(Index));
            }

            _context.PhanQuyen_Xoa(maQuyen, maNV);
            TempData["SuccessMessage"] = "Đã thu hồi quyền của nhân viên!";
            return RedirectToAction(nameof(Index));
        }
    }
}