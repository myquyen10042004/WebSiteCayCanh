using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CayCanhWeb.Data;
using CayCanhWeb.Models;

namespace CayCanhWeb.Controllers.Admin
{
    public class QuanLyDonHangController : Controller
    {
        private readonly ApplicationDbContext _context;

        public QuanLyDonHangController(ApplicationDbContext context)
        {
            _context = context;
        }


        public async Task<IActionResult> Index(string trangThai = "all")
        {
            // Tổng đơn hoàn thành
            ViewBag.TongDon = await _context.DonHangs
                .CountAsync(d => d.TrangThai == "Đã nhận hàng");

            // Tổng doanh thu hoàn thành
            ViewBag.TongDoanhThu = await _context.DonHangs
                .Where(d => d.TrangThai == "Đã nhận hàng")
                .SumAsync(d => (decimal?)d.TongTien) ?? 0;

            // Lấy danh sách đơn
            IQueryable<DonHang> query = _context.DonHangs
                .Include(x => x.KhachHang)
                .OrderByDescending(x => x.NgayDat);

            if (trangThai != "all")
                query = query.Where(x => x.TrangThai == trangThai);

            var danhSach = await query.ToListAsync();

            return View("~/Views/Admin/QuanLyDonHang/DonHang.cshtml", danhSach);
        }

        private string GetStatusColor(string trangThai)
        {
            return trangThai switch
            {
                "Chờ xác nhận" => "yellow",
                "Đã xác nhận" => "orange",
                "Đang giao hàng" => "purple",
                "Đã nhận hàng" => "green",
                "Đã hủy" => "red",
                _ => "gray"
            };
        }
    
        public async Task<IActionResult> LocDonHang(string trangThai)
        {
            IQueryable<DonHang> query = _context.DonHangs
                .OrderByDescending(x => x.NgayDat);

            if (trangThai != "all")
                query = query.Where(x => x.TrangThai == trangThai);

            var list = await query.ToListAsync();

           
            string html = "";

            foreach (var item in list)
            {
                html += $@"
                <tr>
                    <td>{item.DonHangID}</td>
                    <td>{item.TenNguoiNhan}</td>
                    <td>{item.SDTNguoiNhan}</td>
                    <td>{item.DiaChiGiaoHang}</td>
                    <td>{item.NgayDat?.ToString("dd/MM/yyyy HH:mm")}</td>
                    <td>{item.TongTien?.ToString("#,0")} đ</td>
                    <td>
                        <span class='badge badge-{GetStatusColor(item.TrangThai ?? string.Empty)}'>
                            {item.TrangThai}
                        </span>
                    </td>
                    <td>{item.PhuongThucThanhToan}</td>

                    <td>
                        <button class='btn btn-info btn-sm btn-detail' data-id='{item.DonHangID}'>
                            Xem chi tiết
                        </button>
                    </td>
                </tr>";

            }

            return Content(html, "text/html");
        }

        public async Task<IActionResult> ChiTietDonHang(int id)
        {
            var don = await _context.DonHangs
                .Include(d => d.CT_DonHangs)!              // include chi tiết
                .ThenInclude(ct => ct.CayCanh)            // include sản phẩm
                .FirstOrDefaultAsync(d => d.DonHangID == id);

            if (don == null)
                return Content("<p class='text-danger text-center'>Không tìm thấy đơn hàng!</p>");

            return PartialView("~/Views/Admin/QuanLyDonHang/ChiTietDonHang.cshtml", don);
        }

        [HttpPost]
        public async Task<IActionResult> CapNhatTrangThai(int id, string action)
        {
            var don = await _context.DonHangs
                .Include(d => d.CT_DonHangs)!
                    .ThenInclude(ct => ct.CayCanh)
                .FirstOrDefaultAsync(d => d.DonHangID == id);

            if (don == null)
                return Json(new { success = false, message = "Không tìm thấy đơn!" });

            switch (action)
            {
                case "xac-nhan":
                    don.TrangThai = "Đã xác nhận";
                    don.NgayDuyet = DateTime.Now;           
                    break;

                case "giao-hang":
                    don.TrangThai = "Đang giao hàng";
                    don.NgayGiaoHang = DateTime.Now;      
                    break;

                case "hoan-thanh":
                    don.TrangThai = "Đã nhận hàng";
                    don.NgayHoanThanh = DateTime.Now;       
                    break;

                case "huy":
                    don.TrangThai = "Đã hủy";
                    don.NgayHuy = DateTime.Now;            
                    break;

                default:
                    return Json(new { success = false, message = "Thao tác không hợp lệ!" });
            }

            await _context.SaveChangesAsync();

            return Json(new { success = true, message = "Cập nhật trạng thái thành công!" });
        }



    }
}
