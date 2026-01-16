using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CayCanhWeb.Data;
using CayCanhWeb.Models;

namespace CayCanhWeb.Controllers.Admin
{
    public class QuanLyTonKhoController : Controller
    {
        private readonly ApplicationDbContext _context;

        public QuanLyTonKhoController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ====================== HIỂN THỊ TRANG ======================
        public async Task<IActionResult> Index()
        {
            var tonKhoList = await _context.TonKhos
                .Include(tk => tk.CayCanh)
                .OrderByDescending(tk => tk.NgayCapNhat)
                .ToListAsync();

            // Load cây cảnh cho dropdown
            ViewBag.CayCanh = await _context.CayCanhs
                .OrderBy(c => c.TenCay)
                .ToListAsync();

            return View("~/Views/Admin/QuanLyTonKho/TonKho.cshtml", tonKhoList);
        }

        // ====================== THÊM TỒN KHO ======================
        [HttpPost]
        public async Task<IActionResult> ThemTonKho(int CayCanhID, int SoLuongTon)
        {
            if (CayCanhID <= 0 || SoLuongTon < 0)
                return Json(new { success = false, message = "Dữ liệu không hợp lệ!" });

            var ton = await _context.TonKhos
                .FirstOrDefaultAsync(t => t.CayCanhID == CayCanhID);

            if (ton != null)
                return Json(new { success = false, message = "Cây cảnh này đã có trong tồn kho!" });

            var newTon = new TonKho
            {
                CayCanhID = CayCanhID,
                SoLuongTon = SoLuongTon,
                NgayCapNhat = DateTime.Now
            };

            _context.TonKhos.Add(newTon);
            await _context.SaveChangesAsync();

            return Json(new { success = true, message = "Thêm tồn kho thành công!" });
        }

        // ====================== CẬP NHẬT TỒN KHO ======================
        [HttpPost]
        public async Task<IActionResult> CapNhatTonKho(int TonKhoID, int SoLuongTon)
        {
            if (TonKhoID <= 0 || SoLuongTon < 0)
                return Json(new { success = false, message = "Dữ liệu không hợp lệ!" });

            var ton = await _context.TonKhos
                .FirstOrDefaultAsync(t => t.TonKhoID == TonKhoID);

            if (ton == null)
                return Json(new { success = false, message = "Không tìm thấy tồn kho!" });

            ton.SoLuongTon = SoLuongTon;
            ton.NgayCapNhat = DateTime.Now;

            await _context.SaveChangesAsync();

            return Json(new { success = true, message = "Cập nhật tồn kho thành công!" });
        }

    }
}
