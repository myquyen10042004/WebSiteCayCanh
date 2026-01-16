using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CayCanhWeb.Data;
using CayCanhWeb.Models;

namespace CayCanhWeb.Controllers.Customer
{
    [Area("Customer")]
    public class GioHangController : Controller
    {
        private readonly ApplicationDbContext _context;

        public GioHangController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ================= HIỂN THỊ GIỎ HÀNG =================
        public async Task<IActionResult> DonHang()
        {
            int? taiKhoanID = HttpContext.Session.GetInt32("TaiKhoanID");

            if (taiKhoanID == null)
            {
                ViewBag.TongTien = 0;
                ViewBag.TongSoLuong = 0;
                return View("~/Views/Customer/GioHang/DonHang.cshtml",
                    new List<GioHangChiTiet>());
            }

            var gioHang = await _context.GioHangs
                .Include(g => g.GioHangChiTiets!)
                .ThenInclude(ghct => ghct.CayCanh)
                .FirstOrDefaultAsync(g => g.TaiKhoanID == taiKhoanID.Value);

            if (gioHang == null)
            {
                ViewBag.TongTien = 0;
                ViewBag.TongSoLuong = 0;
                return View("~/Views/Customer/GioHang/DonHang.cshtml",
                    new List<GioHangChiTiet>());
            }

            ViewBag.TongTien = gioHang.GioHangChiTiets!.Sum(x => x.SoLuong * x.DonGia);
            ViewBag.TongSoLuong = gioHang.GioHangChiTiets!.Sum(x => x.SoLuong);

            return View("~/Views/Customer/GioHang/DonHang.cshtml",
                gioHang.GioHangChiTiets!.ToList());
        }


        // ================= THÊM VÀO GIỎ HÀNG =================
        [HttpPost]
        public async Task<IActionResult> ThemVaoGio(int cayCanhID)
        {
            int? taiKhoanID = HttpContext.Session.GetInt32("TaiKhoanID");

            if (taiKhoanID == null)
            {
                return Unauthorized(new { success = false, message = "Bạn cần đăng nhập để thêm sản phẩm." });
            }

            int tkID = taiKhoanID.Value;

            // 1. Lấy thông tin cây
            var cay = await _context.CayCanhs.FindAsync(cayCanhID);
            if (cay == null)
                return NotFound(new { success = false, message = "Không tìm thấy cây cảnh." });

            // 2. Lấy giỏ hàng theo user
            var gioHang = await _context.GioHangs
                .Include(g => g.GioHangChiTiets)
                .FirstOrDefaultAsync(g => g.TaiKhoanID == tkID);

            // 3. Nếu chưa có giỏ => tạo mới
            if (gioHang == null)
            {
                gioHang = new GioHang
                {
                    TaiKhoanID = tkID,
                    NgayCapNhat = DateTime.Now,
                    GioHangChiTiets = new List<GioHangChiTiet>()
                };

                _context.GioHangs.Add(gioHang);
                await _context.SaveChangesAsync(); // cần save để có GioHangID
            }

            // 4. Kiểm tra sản phẩm đã tồn tại chưa
            var item = gioHang.GioHangChiTiets!
                .FirstOrDefault(i => i.CayCanhID == cayCanhID);

            if (item == null)
            {
                // thêm mới
                var newItem = new GioHangChiTiet
                {
                    GioHangID = gioHang.GioHangID,
                    CayCanhID = cayCanhID,
                    SoLuong = 1,
                    DonGia = cay.Gia
                };

                _context.GioHangChiTiets.Add(newItem);
            }
            else
            {
                // sản phẩm đã tồn tại → tăng số lượng
                item.SoLuong += 1;
                _context.GioHangChiTiets.Update(item);
            }

            // cập nhật thời gian
            gioHang.NgayCapNhat = DateTime.Now;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                success = true,
                message = "Thêm vào giỏ hàng thành công!"
            });
        }


        // ================= TĂNG / GIẢM SỐ LƯỢNG =================
        [HttpPost]
        public async Task<IActionResult> UpdateQty(int id, int change)
        {
            var item = await _context.GioHangChiTiets.FindAsync(id);
            if (item == null)
                return NotFound();

            item.SoLuong += change;

            if (item.SoLuong <= 0)
            {
                _context.GioHangChiTiets.Remove(item);
            }
            else
            {
                _context.GioHangChiTiets.Update(item);
            }

            await _context.SaveChangesAsync();
            return Ok(new { success = true });
        }

        // ================= XÓA SẢN PHẨM =================
        [HttpPost]
        public async Task<IActionResult> DeleteItem(int id)
        {
            var item = await _context.GioHangChiTiets.FindAsync(id);
            if (item != null)
            {
                _context.GioHangChiTiets.Remove(item);
                await _context.SaveChangesAsync();
            }

            return Ok(new { success = true });
        }
    }
}
