using CayCanhWeb.Data;
using CayCanhWeb.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CayCanhWeb.Controllers.Customer
{
    [Area("Customer")]
    public class BinhLuanController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BinhLuanController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ================= GỬI / SỬA ĐÁNH GIÁ =================
        [HttpPost]
        public async Task<IActionResult> Them(
            int CayCanhID,
            int DonHangID,           
            int SoSao,
            string? NoiDung,
            IFormFile? HinhAnh)
        {
            int? taiKhoanID = HttpContext.Session.GetInt32("TaiKhoanID");
            if (taiKhoanID == null)
                return Json(new { success = false, message = "Chưa đăng nhập" });

            // 🔒 Kiểm tra đơn hàng có thuộc user không
            bool hopLe = await _context.DonHangs.AnyAsync(d =>
                d.DonHangID == DonHangID &&
                d.KhachHang!.TaiKhoanID == taiKhoanID
            );

            if (!hopLe)
                return Json(new { success = false, message = "Đơn hàng không hợp lệ" });

            // 🔍 Kiểm tra đã đánh giá SP này trong đơn này chưa
            var bl = await _context.BinhLuans.FirstOrDefaultAsync(b =>
                b.CayCanhID == CayCanhID &&
                b.DonHangID == DonHangID &&
                b.TaiKhoanID == taiKhoanID
            );

            // 🖼 Upload ảnh (nếu có)
            string? fileName = bl?.HinhAnh;
            if (HinhAnh != null)
            {
                string uploadPath = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot/images/binhluan");

                if (!Directory.Exists(uploadPath))
                    Directory.CreateDirectory(uploadPath);

                fileName = Guid.NewGuid() + Path.GetExtension(HinhAnh.FileName);
                using var stream = new FileStream(
                    Path.Combine(uploadPath, fileName),
                    FileMode.Create);

                await HinhAnh.CopyToAsync(stream);
            }

            // ================== CHƯA CÓ → THÊM MỚI ==================
            if (bl == null)
            {
                bl = new BinhLuan
                {
                    CayCanhID = CayCanhID,
                    DonHangID = DonHangID,
                    TaiKhoanID = taiKhoanID.Value,
                    SoSao = SoSao,
                    NoiDung = NoiDung!,
                    HinhAnh = fileName,
                    NgayBinhLuan = DateTime.Now
                };

                _context.BinhLuans.Add(bl);
            }
            // ================== ĐÃ CÓ → KHÔNG CHO TẠO TRÙNG ==================
            else
            {
                return Json(new
                {
                    success = false,
                    message = "Sản phẩm trong đơn này đã được đánh giá"
                });
            }

            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }
    }
}
