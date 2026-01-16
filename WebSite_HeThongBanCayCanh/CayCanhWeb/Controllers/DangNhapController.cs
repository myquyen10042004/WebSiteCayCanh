using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CayCanhWeb.Data;
using CayCanhWeb.Models;
using System.Text.RegularExpressions;
namespace CayCanhWeb.Controllers.Customer
{
   
    public class DangNhapController : Controller
    {
        private readonly ILogger<DangNhapController> _logger;
        private readonly ApplicationDbContext _context;

        public DangNhapController(ILogger<DangNhapController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        // HIỂN THỊ TRANG ĐĂNG NHẬP
        public IActionResult DangNhap()
        {
            _logger.LogInformation("Đang truy cập trang đăng nhập...");
            return View("~/Views/DangNhap/DangNhap.cshtml");
        }

        // XỬ LÝ ĐĂNG NHẬP
        [HttpPost]
        public async Task<IActionResult> DangNhap(string tenDangNhap, string matKhau)
        {
          
            var tk = await _context.TaiKhoans
                .Include(v => v.VaiTro)
                .FirstOrDefaultAsync(x =>
                    x.TenDangNhap == tenDangNhap || x.Email == tenDangNhap
                );

            if (tk == null)
            {
                ViewBag.Loi = "Sai tài khoản hoặc mật khẩu!";
                return View();
            }
            bool checkPass = BCrypt.Net.BCrypt.Verify(matKhau, tk.MatKhau);

            if (!checkPass)
            {
                ViewBag.Loi = "Sai tài khoản hoặc mật khẩu!";
                return View();
            }

     
            HttpContext.Session.SetInt32("TaiKhoanID", tk.TaiKhoanID!.Value);
            HttpContext.Session.SetString("TenDangNhap", tk.TenDangNhap!);
            HttpContext.Session.SetInt32("VaiTroID", tk.VaiTroID);

          
            if (tk.VaiTroID == 1)
                return RedirectToAction("Index", "QuanLyCayCanh", new { area = "Admin" });

            return RedirectToAction("Index", "Home");
        }


        // XỬ LÝ ĐĂNG XUẤT
        [HttpGet]
        public IActionResult DangXuat()
        {
        
            HttpContext.Session.Clear();
            return RedirectToAction("DangNhap", "DangNhap");
        }

        [HttpPost]
        public async Task<IActionResult> DangKy(
            string? HoTen,
            string GioiTinh,
            DateTime? NgaySinh,
            string DiaChi,
            string? Email,
            string? DienThoai,
            string? TenDangNhap,
            string? MatKhau)
        {
            HoTen = HoTen?.Trim();
            Email = Email?.Trim();
            DienThoai = DienThoai?.Trim();
            TenDangNhap = TenDangNhap?.Trim();
            MatKhau = MatKhau?.Trim();

            if (string.IsNullOrWhiteSpace(HoTen))
                return Json(new { success = false, field = "HoTen", message = "Họ tên không được để trống!" });

            if (string.IsNullOrWhiteSpace(GioiTinh))
                return Json(new { success = false, field = "GioiTinh", message = "Vui lòng chọn giới tính!" });

            var regexEmail = new Regex(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$");
            if (!regexEmail.IsMatch(Email ?? ""))
                return Json(new { success = false, field = "Email", message = "Email không hợp lệ!" });

            if (!Regex.IsMatch(DienThoai ?? "", @"^\d{10}$"))
                return Json(new { success = false, field = "DienThoai", message = "Số điện thoại phải gồm 10 số!" });

            if (!NgaySinh.HasValue)
                return Json(new { success = false, field = "NgaySinh", message = "Vui lòng chọn ngày sinh!" });

            int tuoi = DateTime.Now.Year - NgaySinh.Value.Year;
            if (NgaySinh.Value > DateTime.Now.AddYears(-tuoi)) tuoi--;
            if (tuoi < 16)
                return Json(new { success = false, field = "NgaySinh", message = "Bạn phải đủ 16 tuổi!" });

            if (string.IsNullOrWhiteSpace(TenDangNhap))
                return Json(new { success = false, field = "User", message = "Tên đăng nhập không được để trống!" });

            if (string.IsNullOrWhiteSpace(MatKhau))
                return Json(new { success = false, field = "Pass", message = "Mật khẩu không được bỏ trống!" });

            if (await _context.TaiKhoans.AnyAsync(t => t.TenDangNhap!.ToLower() == TenDangNhap.ToLower()))
                return Json(new { success = false, field = "User", message = "Tên đăng nhập đã tồn tại!" });

            if (await _context.TaiKhoans.AnyAsync(t => t.Email!.ToLower() == Email!.ToLower()))
                return Json(new { success = false, field = "Email", message = "Email đã tồn tại!" });

            if (await _context.TaiKhoans.AnyAsync(t => t.DienThoai == DienThoai))
                return Json(new { success = false, field = "DienThoai", message = "Số điện thoại đã tồn tại!" });


        
            TaiKhoan tk = new TaiKhoan
            {
                TenDangNhap = TenDangNhap,
                MatKhau = BCrypt.Net.BCrypt.HashPassword(MatKhau),
                Email = Email,
                DienThoai = DienThoai,
                VaiTroID = 2,
                TrangThai = "Hoạt động",
                NgayTao = DateTime.Now
            };

            _context.TaiKhoans.Add(tk);
            await _context.SaveChangesAsync();


            // TẠO KHÁCH HÀNG 
            KhachHang kh = new KhachHang
            {
                TaiKhoanID = tk.TaiKhoanID,
                HoTen = HoTen,
                GioiTinh = GioiTinh,
                NgaySinh = NgaySinh,
                DiaChi = DiaChi
            };

            _context.KhachHangs.Add(kh);
            await _context.SaveChangesAsync();

            HttpContext.Session.SetInt32("TaiKhoanID", tk.TaiKhoanID!.Value);
            HttpContext.Session.SetString("TenDangNhap", tk.TenDangNhap!);
            HttpContext.Session.SetInt32("VaiTroID", tk.VaiTroID);

            return Json(new { success = true, redirect = Url.Action("Index", "Home") });

        }

        [HttpPost]
        public async Task<IActionResult> GuiMaQuenMatKhau(string Email)
        {
            if (string.IsNullOrWhiteSpace(Email))
                return Json(new { success = false, message = "Vui lòng nhập email!" });

            var tk = await _context.TaiKhoans.FirstOrDefaultAsync(x => x.Email == Email);

            if (tk == null)
                return Json(new { success = false, message = "Email không tồn tại trong hệ thống!" });

            // tạo mã OTP
            string otp = new Random().Next(100000, 999999).ToString();

            // lưu tạm vào session
            HttpContext.Session.SetString("OTP", otp);
            HttpContext.Session.SetString("EmailOTP", Email);

            // GỬI EMAIL
            await EmailHelper.SendEmailAsync(Email, "Mã xác nhận quên mật khẩu", $"Mã OTP của bạn là: {otp}");

            return Json(new { success = true, email = Email });
        }

        [HttpPost]
        public async Task<IActionResult> XacNhanOTP(string Email, string Otp, string MatKhauMoi)
        {
            string? otpSession = HttpContext.Session.GetString("OTP");
            string? emailSession = HttpContext.Session.GetString("EmailOTP");

            if (otpSession == null || emailSession == null)
                return Json(new { success = false, message = "OTP đã hết hạn!" });

            if (Email != emailSession)
                return Json(new { success = false, message = "Email không hợp lệ!" });

            if (Otp != otpSession)
                return Json(new { success = false, field = "Otp", message = "Mã OTP không đúng!" });

            if (string.IsNullOrWhiteSpace(MatKhauMoi))
                return Json(new { success = false, field = "NewPass", message = "Mật khẩu mới không được trống!" });

            var tk = await _context.TaiKhoans.FirstOrDefaultAsync(x => x.Email == Email);
            if (tk == null)
                return Json(new { success = false, message = "Tài khoản không tồn tại!" });

            tk.MatKhau = BCrypt.Net.BCrypt.HashPassword(MatKhauMoi);
            await _context.SaveChangesAsync();

            HttpContext.Session.Remove("OTP");
            HttpContext.Session.Remove("EmailOTP");

            return Json(new { success = true });
        }

    }
}
