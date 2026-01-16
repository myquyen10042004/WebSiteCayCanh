using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CayCanhWeb.Data;
using CayCanhWeb.Models;

namespace CayCanhWeb.Controllers.Customer
{
    [Area("Customer")]
    public class DatHangController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DatHangController(ApplicationDbContext context)
        {
            _context = context;
        }

        // HIỂN THỊ TRANG THANH TOÁN
        [HttpGet]
        public async Task<IActionResult> ThanhToan(string ids)
        {
            int? taiKhoanID = HttpContext.Session.GetInt32("TaiKhoanID");
            if (taiKhoanID == null)
                return RedirectToAction("DangNhap", "DangNhap");

            if (string.IsNullOrEmpty(ids))
                return RedirectToAction("DonHang", "GioHang");

            int[] idArr = ids.Split(',', StringSplitOptions.RemoveEmptyEntries)
                             .Select(int.Parse).ToArray();

            var items = await _context.GioHangChiTiets
                .Include(x => x.CayCanh)
                .Where(x => idArr.Contains(x.GHCTID))
                .ToListAsync();

            ViewBag.TongTien = items.Sum(x => x.SoLuong * x.DonGia);
            ViewBag.TongSoLuong = items.Sum(x => x.SoLuong);

            return View("~/Views/Customer/GioHang/ThanhToan.cshtml", items);
        }

        // LƯU ĐƠN HÀNG
        [HttpPost]
        public async Task<IActionResult> LuuDonHang(
            string ids,
            decimal tongTien,
            string tenKH,
            string sdtKH,
            string soNha,
            string xa,
            string huyen,
            string tinh,
            string phuongThuc)
        {
            // Lấy TaiKhoanID từ session
            int? taiKhoanID = HttpContext.Session.GetInt32("TaiKhoanID");
            if (taiKhoanID == null)
                return Json(new { success = false, message = "Bạn chưa đăng nhập!" });


            var khach = await _context.KhachHangs
                .FirstOrDefaultAsync(x => x.TaiKhoanID == taiKhoanID);

            if (khach == null)
            {
                return Json(new { success = false, message = "Không tìm thấy thông tin khách hàng!" });
            }

            int khachHangID = (int)khach.KhachHangID!;  


            if (string.IsNullOrEmpty(ids))
                return Json(new { success = false, message = "Không có sản phẩm để đặt hàng!" });

            if (string.IsNullOrEmpty(tenKH) || string.IsNullOrEmpty(sdtKH) ||
                string.IsNullOrEmpty(soNha) || string.IsNullOrEmpty(xa) ||
                string.IsNullOrEmpty(huyen) || string.IsNullOrEmpty(tinh))
            {
                return Json(new { success = false, message = "Thiếu thông tin giao hàng!" });
            }

            string fullAddress = $"{soNha}, {xa}, {huyen}, {tinh}";

            int[] idArr = ids.Split(',').Select(int.Parse).ToArray();

            var cartItems = await _context.GioHangChiTiets
                .Include(x => x.CayCanh)
                .Where(x => idArr.Contains(x.GHCTID))
                .ToListAsync();

            if (cartItems.Count == 0)
                return Json(new { success = false, message = "Không tìm thấy sản phẩm!" });

            // TẠO ĐƠN HÀNG

            var donHang = new DonHang
            {
                KhachHangID = khachHangID,   
                NgayDat = DateTime.Now,
                TongTien = tongTien,
                TrangThai = "Chờ xác nhận",
                TenNguoiNhan = tenKH,
                SDTNguoiNhan = sdtKH,
                DiaChiGiaoHang = fullAddress,
                PhuongThucThanhToan = phuongThuc
            };

            _context.DonHangs.Add(donHang);
            await _context.SaveChangesAsync();

            // CT ĐƠN HÀNG
            foreach (var item in cartItems)
            {
                _context.CT_DonHangs.Add(new CT_DonHang
                {
                    DonHangID = donHang.DonHangID,
                    CayCanhID = item.CayCanhID,
                    SoLuong = item.SoLuong,
                    DonGia = item.DonGia,
                    ThanhTien = item.SoLuong * item.DonGia
                });

                _context.GioHangChiTiets.Remove(item);
            }

            await _context.SaveChangesAsync();

            return Json(new { success = true });
        }

           
        // DANH SÁCH ĐƠN HÀNG CỦA TÔI
        public async Task<IActionResult> CuaToi()
        {
            int? taiKhoanID = HttpContext.Session.GetInt32("TaiKhoanID");

            if (taiKhoanID == null)
                return RedirectToAction("DangNhap", "DangNhap");

            // Lấy KhachHangID từ bảng KhachHang
            var khachHang = await _context.KhachHangs
                .FirstOrDefaultAsync(x => x.TaiKhoanID == taiKhoanID);

            if (khachHang == null)
                return RedirectToAction("DangNhap", "DangNhap");

            int khachHangID = khachHang.KhachHangID ?? 0;

            // Lấy danh sách đơn hàng của khách
            var donHangs = await _context.DonHangs
                .Where(d => d.KhachHangID == khachHangID)
                .OrderByDescending(d => d.NgayDat)
                .ToListAsync();

            return View("~/Views/Customer/GioHang/DonHangCuaToi.cshtml", donHangs);
        }


        public async Task<IActionResult> ChiTiet(int id)
        {
            int? taiKhoanID = HttpContext.Session.GetInt32("TaiKhoanID");
            if (taiKhoanID == null)
                return RedirectToAction("DangNhap", "DangNhap");

            var khID = await _context.KhachHangs
                .Where(k => k.TaiKhoanID == taiKhoanID)
                .Select(k => k.KhachHangID)
                .FirstOrDefaultAsync();

            var don = await _context.DonHangs
                .Include(d => d.CT_DonHangs)!
                .ThenInclude(ct => ct.CayCanh)
                  .ThenInclude(c => c!.BinhLuans) 
                .FirstOrDefaultAsync(d => d.DonHangID == id && d.KhachHangID == khID);

            if (don == null)
                return NotFound();

            return View("~/Views/Customer/GioHang/ChiTiet.cshtml", don);
        }

        [HttpPost]
        public async Task<IActionResult> HuyDon(int id, string lyDo)
        {
            var don = await _context.DonHangs.FindAsync(id);

            if (don == null)
                return Json(new { success = false, message = "Không tìm thấy đơn hàng!" });

            if (don.TrangThai == "Đang giao hàng" || don.TrangThai == "Đã nhận hàng")
                return Json(new { success = false, message = "Đơn đang giao hoặc đã nhận, không thể hủy!" });

            don.TrangThai = "Đã hủy";
            don.GhiChu = $"Lý do hủy: {lyDo}";
            don.NgayHuy = DateTime.Now;

            await _context.SaveChangesAsync();

            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> DaNhanHang(int id)
        {
            var don = await _context.DonHangs.FindAsync(id);

            if (don == null)
                return Json(new { success = false, message = "Không tìm thấy đơn!" });

            if (don.TrangThai != "Đang giao hàng")
                return Json(new { success = false, message = "Chỉ đơn đang giao mới xác nhận đã nhận hàng!" });

            don.TrangThai = "Đã nhận hàng";
            don.NgayHoanThanh = DateTime.Now;

            await _context.SaveChangesAsync();

            return Json(new { success = true });
        }

    }
}
