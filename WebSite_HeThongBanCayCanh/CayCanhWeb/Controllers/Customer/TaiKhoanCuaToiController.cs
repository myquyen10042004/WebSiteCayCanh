using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CayCanhWeb.Data;
using CayCanhWeb.Models;
using System.Text.RegularExpressions;

namespace CayCanhWeb.Controllers.Customer
{
    [Area("Customer")]
    public class TaiKhoanCuaToiController : Controller
    {
        private readonly ILogger<TaiKhoanCuaToiController> _logger;
        private readonly ApplicationDbContext _context;

        public TaiKhoanCuaToiController(
            ILogger<TaiKhoanCuaToiController> logger,
            ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        // ========================= HIỂN THỊ TRANG TÀI KHOẢN =========================
        public async Task<IActionResult> ThongTin()
        {
            int? taiKhoanID = HttpContext.Session.GetInt32("TaiKhoanID");

            if (taiKhoanID == null)
                return RedirectToAction("DangNhap", "DangNhap");

            var kh = await _context.KhachHangs
                .Include(x => x.TaiKhoan)
                .FirstOrDefaultAsync(x => x.TaiKhoanID == taiKhoanID);

            if (kh == null)
                return RedirectToAction("DangNhap", "DangNhap");

            return View("~/Views/DangNhap/TaiKhoanCuaToi.cshtml", kh);
        }

        // ========================= HÀM KIỂM TRA EMAIL =========================
        private bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            return Regex.IsMatch(email,
                @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$");
        }

        // ========================= API CẬP NHẬT =========================
        [HttpPost]
        public async Task<IActionResult> CapNhatThongTin(
            int KhachHangID,
            string HoTen,
            string GioiTinh,
            DateTime? NgaySinh,
            string DiaChi,
            string Email,
            string DienThoai)
        {
            // ===== HỌ TÊN =====
            if (string.IsNullOrWhiteSpace(HoTen))
                return Json(new { success = false, field = "HoTen", message = "Họ tên không được để trống!" });

            // ===== EMAIL =====
            if (!IsValidEmail(Email))
                return Json(new { success = false, field = "Email", message = "Email không hợp lệ! (VD: ten@gmail.com)" });

            // ===== SỐ ĐIỆN THOẠI =====
            if (!Regex.IsMatch(DienThoai ?? "", @"^\d{10}$"))
                return Json(new { success = false, field = "DienThoai", message = "Số điện thoại phải gồm 10 số!" });

            // ===== NGÀY SINH & TUỔI >= 16 =====
            if (!NgaySinh.HasValue)
                return Json(new { success = false, field = "NgaySinh", message = "Vui lòng chọn ngày sinh!" });

            int tuoi = DateTime.Now.Year - NgaySinh.Value.Year;
            if (NgaySinh.Value > DateTime.Now.AddYears(-tuoi)) tuoi--;

            if (tuoi < 16)
                return Json(new { success = false, field = "NgaySinh", message = "Bạn phải đủ 16 tuổi!" });


            // ===== LẤY KHÁCH HÀNG =====
            var kh = await _context.KhachHangs
                .Include(k => k.TaiKhoan)
                .FirstOrDefaultAsync(k => k.KhachHangID == KhachHangID);

            if (kh == null)
                return Json(new { success = false, field = "HoTen", message = "Không tìm thấy khách hàng!" });


            // ===== KIỂM TRA TRÙNG EMAIL =====
            bool emailTrung = await _context.TaiKhoans
                .AnyAsync(t => t.Email == Email && t.TaiKhoanID != kh.TaiKhoanID);

            if (emailTrung)
                return Json(new { success = false, field = "Email", message = "Email này đã được sử dụng!" });


            // ===== KIỂM TRA TRÙNG SĐT =====
            bool sdtTrung = await _context.TaiKhoans
                .AnyAsync(t => t.DienThoai == DienThoai && t.TaiKhoanID != kh.TaiKhoanID);

            if (sdtTrung)
                return Json(new { success = false, field = "DienThoai", message = "Số điện thoại đã tồn tại!" });


            // ===== CẬP NHẬT =====
            kh.HoTen = HoTen;
            kh.GioiTinh = GioiTinh;
            kh.NgaySinh = NgaySinh;
            kh.DiaChi = DiaChi;

            kh.TaiKhoan!.Email = Email;
            kh.TaiKhoan.DienThoai = DienThoai;

            await _context.SaveChangesAsync();

            return Json(new { success = true });
        }

            // ========================= API THAY ĐỔI MẬT KHẨU =========================
        [HttpPost]
        public async Task<IActionResult> ThayDoiMatKhau(
            string MatKhauCu,
            string MatKhauMoi,
            string NhapLaiMatKhau)
        {
            int? taiKhoanID = HttpContext.Session.GetInt32("TaiKhoanID");

            if (taiKhoanID == null)
                return Json(new { success = false, field = "MatKhauCu", message = "Bạn chưa đăng nhập!" });

            var tk = await _context.TaiKhoans.FindAsync(taiKhoanID);

            if (tk == null)
                return Json(new { success = false, field = "MatKhauCu", message = "Không tìm thấy tài khoản!" });


            // ===== KIỂM TRA MẬT KHẨU CŨ =====
            if (tk.MatKhau != MatKhauCu)
                return Json(new { success = false, field = "MatKhauCu", message = "Mật khẩu cũ không chính xác!" });


            // ===== KIỂM TRA MẬT KHẨU MỚI =====
            if (string.IsNullOrWhiteSpace(MatKhauMoi) || MatKhauMoi.Length < 6)
                return Json(new { success = false, field = "MatKhauMoi", message = "Mật khẩu mới phải ≥ 6 ký tự!" });


            // ===== KIỂM TRA NHẬP LẠI =====
            if (MatKhauMoi != NhapLaiMatKhau)
                return Json(new { success = false, field = "NhapLaiMatKhau", message = "Mật khẩu nhập lại không trùng khớp!" });


            // ===== CẬP NHẬT =====
            tk.MatKhau = MatKhauMoi;

            await _context.SaveChangesAsync();

            return Json(new { success = true });
        }
    }
}
