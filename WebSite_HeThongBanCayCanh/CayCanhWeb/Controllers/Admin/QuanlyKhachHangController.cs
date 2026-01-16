using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CayCanhWeb.Data;
using CayCanhWeb.Models;

namespace CayCanhWeb.Controllers.Admin
{
    public class QuanLyKhachHangController : Controller
    {
        private readonly ApplicationDbContext _context;

        public QuanLyKhachHangController(ApplicationDbContext context)
        {
            _context = context;
        }

        // DANH SÁCH KHÁCH HÀNG
        public async Task<IActionResult> Index()
        {
            var khachHangs = await _context.KhachHangs
                .Include(k => k.TaiKhoan)
                .ThenInclude(t => t!.VaiTro)
                .ToListAsync();

            return View("~/Views/Admin/QuanLyKhachHang/Index.cshtml", khachHangs);
        }

        // THÊM KHÁCH HÀNG
        [HttpPost]
        public async Task<IActionResult> Create(KhachHang model)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest("Dữ liệu không hợp lệ");

                _context.KhachHangs.Add(model);
                await _context.SaveChangesAsync();

                return Ok(new { id = model.KhachHangID });
            }
            catch (Exception ex)
            {
                var inner = ex.InnerException?.Message ?? ex.Message;
                return BadRequest("Lỗi khi thêm khách hàng: " + inner);
            }
        }


        // SỬA KHÁCH HÀNG
        [HttpPost]
        public async Task<IActionResult> Edit(KhachHang model)
        {
            try
            {
                var existing = await _context.KhachHangs.FindAsync(model.KhachHangID);
                if (existing == null)
                    return NotFound("Không tìm thấy khách hàng.");

                existing.HoTen = model.HoTen;
                existing.GioiTinh = model.GioiTinh;
                existing.NgaySinh = model.NgaySinh;
                existing.DiaChi = model.DiaChi;

                await _context.SaveChangesAsync();
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        // XOÁ KHÁCH HÀNG
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var khach = await _context.KhachHangs.FindAsync(id);
            if (khach == null)
                return NotFound();

            _context.KhachHangs.Remove(khach);
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpGet]
        public async Task<IActionResult> ThemTaiKhoan(int id)
        {
            var khach = await _context.KhachHangs.FindAsync(id);
            if (khach == null)
                return NotFound();

            ViewBag.VaiTro = await _context.VaiTros.ToListAsync();
            return View("~/Views/Admin/QuanLyKhachHang/ThemTaiKhoan.cshtml", khach);
        }

        [HttpPost]
        public async Task<IActionResult> ThemTaiKhoan(int id, TaiKhoan tk)
        {
            var khach = await _context.KhachHangs.FindAsync(id);
            if (khach == null)
                return NotFound();

            _context.TaiKhoans.Add(tk);
            await _context.SaveChangesAsync();
            khach.TaiKhoanID = tk.TaiKhoanID;
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }


        public async Task<IActionResult> TaiKhoanChiTiet(int id)
        {
            var tk = await _context.TaiKhoans
                .Include(t => t.VaiTro)
                .Include(t => t.KhachHang)
                .FirstOrDefaultAsync(t => t.TaiKhoanID == id);

            if (tk == null) return NotFound();

              return PartialView("~/Views/Admin/QuanLyKhachHang/TaiKhoanChiTiet.cshtml", tk);
        }

  
        [HttpPost]
        public async Task<IActionResult> XoaTaiKhoan(int id)
        {
            try
            {
                var tk = await _context.TaiKhoans.FindAsync(id);
                if (tk == null) return NotFound();

                // Nếu có liên kết khách hàng, bỏ liên kết trước (nếu cần)
                var kh = await _context.KhachHangs.FirstOrDefaultAsync(k => k.TaiKhoanID == id);
                if (kh != null)
                    kh.TaiKhoanID = null;

                _context.TaiKhoans.Remove(tk);
                await _context.SaveChangesAsync();
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        public async Task<IActionResult> CapNhatTaiKhoan(int id)
        {
            var tk = await _context.TaiKhoans.FindAsync(id);
            if (tk == null)
                return NotFound();

            ViewBag.VaiTros = await _context.VaiTros.ToListAsync();
            return View("~/Views/Admin/QuanLyKhachHang/CapNhatTaiKhoan.cshtml", tk);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CapNhatTaiKhoan(TaiKhoan model)
        {
            try
                {
                ModelState.Remove("MatKhau");
                if (!ModelState.IsValid)
                {
                    TempData["Error"] = "Dữ liệu không hợp lệ. Vui lòng kiểm tra lại!";
                    ViewBag.VaiTros = await _context.VaiTros.ToListAsync();
                    return View("~/Views/Admin/QuanLyKhachHang/CapNhatTaiKhoan.cshtml", model);
                }
                var tk = await _context.TaiKhoans.FindAsync(model.TaiKhoanID);
                if (tk == null)
                {
                    TempData["Error"] = "Không tìm thấy tài khoản cần cập nhật!";
                    return RedirectToAction("Index");
                }

                tk.Email = model.Email?.Trim();
                tk.DienThoai = model.DienThoai?.Trim();
                tk.VaiTroID = model.VaiTroID;
                tk.TrangThai = model.TrangThai;

                await _context.SaveChangesAsync();

                TempData["Success"] = "Cập nhật tài khoản thành công!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {

                TempData["Error"] = "Đã xảy ra lỗi khi cập nhật: " + ex.Message;
                ViewBag.VaiTros = await _context.VaiTros.ToListAsync();
                return View("~/Views/Admin/QuanLyKhachHang/CapNhatTaiKhoan.cshtml", model);
            }
        }


        [HttpPost]
        public async Task<IActionResult> KhoaMoTaiKhoan(int id, bool khoa)
        {
            try
            {
                var tk = await _context.TaiKhoans.FirstOrDefaultAsync(t => t.TaiKhoanID == id);
                if (tk == null)
                    return NotFound("Không tìm thấy tài khoản.");

                tk.TrangThai = khoa ? "Bị khóa" : "Hoạt động"; 
                _context.Entry(tk).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                return Ok(new { message = khoa ? "Đã khóa tài khoản!" : "Đã mở khóa tài khoản!" });
            }
            catch (Exception ex)
            {
                return BadRequest("Lỗi khi cập nhật trạng thái: " + (ex.InnerException?.Message ?? ex.Message));
            }
        }

        [HttpGet]
        public IActionResult DoiMatKhau(int id)
        {
            var taiKhoan = _context.TaiKhoans.FirstOrDefault(t => t.TaiKhoanID == id);
            if (taiKhoan == null) return NotFound();
            return View("~/Views/Admin/QuanLyKhachHang/DoiMatKhau.cshtml", taiKhoan);

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DoiMatKhau(int TaiKhoanID, string MatKhauMoi, string XacNhanMatKhau)
        {
            if (MatKhauMoi != XacNhanMatKhau)
            {
                TempData["Error"] = "Mật khẩu xác nhận không khớp.";
                return RedirectToAction("DoiMatKhau", new { id = TaiKhoanID });
            }

            var taiKhoan = await _context.TaiKhoans.FindAsync(TaiKhoanID);
            if (taiKhoan == null)
            {
                TempData["Error"] = "Không tìm thấy tài khoản.";
                return RedirectToAction("Index");
            }
            taiKhoan.MatKhau = MatKhauMoi;
            await _context.SaveChangesAsync();

            TempData["Success"] = "Đổi mật khẩu thành công!";
            return RedirectToAction("Index");
        }



    }
}
