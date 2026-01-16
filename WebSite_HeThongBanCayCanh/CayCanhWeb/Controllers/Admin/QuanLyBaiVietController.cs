using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CayCanhWeb.Data;
using CayCanhWeb.Models;

namespace CayCanhWeb.Controllers.Admin
{
    public class QuanLyBaiVietController : Controller
    {
        private readonly ApplicationDbContext _context;

        public QuanLyBaiVietController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> BaiViet(int cayCanhID)
        {
            var cay = await _context.CayCanhs.FindAsync(cayCanhID);

            if (cay == null)
                return NotFound("Không tìm thấy cây cảnh.");

            var vm = new BaiVietTongHop
            {
                CayCanhID = cayCanhID,
                TenCay = cay.TenCay,

                ThongTinKhoaHoc = await _context.ThongTinKhoaHocs
                    .FirstOrDefaultAsync(x => x.CayCanhID == cayCanhID),

                MoTaChiTiet = await _context.MoTaChiTiets
                    .Where(x => x.CayCanhID == cayCanhID).ToListAsync(),

                DacDiemNoiBat = await _context.DacDiemNoiBats
                    .Where(x => x.CayCanhID == cayCanhID).ToListAsync(),

                CachChamSoc = await _context.CachChamSocs
                    .Where(x => x.CayCanhID == cayCanhID).ToListAsync()
            };

            return View("~/Views/Admin/QuanLyBaiViet/BaiViet.cshtml", vm);
        }



        [HttpPost]
        public async Task<IActionResult> CreateThongTinKhoaHoc(ThongTinKhoaHoc model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Dữ liệu không hợp lệ!";
                return RedirectToAction("BaiViet", new { cayCanhID = model.CayCanhID });
            }

            // Vì CayCanhID là PK nên phải kiểm tra trùng
            var exists = await _context.ThongTinKhoaHocs
                .AnyAsync(x => x.CayCanhID == model.CayCanhID);

            if (exists)
            {
                TempData["Error"] = "Cây này đã có thông tin khoa học. Không thể thêm mới.";
                return RedirectToAction("BaiViet", new { cayCanhID = model.CayCanhID });
            }

            _context.ThongTinKhoaHocs.Add(model);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Thêm thông tin khoa học thành công!";
            return RedirectToAction("BaiViet", new { cayCanhID = model.CayCanhID });
        }



 
        [HttpPost]
        public async Task<IActionResult> EditThongTinKhoaHoc(ThongTinKhoaHoc model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Dữ liệu không hợp lệ!";
                return RedirectToAction("BaiViet", new { cayCanhID = model.CayCanhID });
            }

            var data = await _context.ThongTinKhoaHocs
                .FirstOrDefaultAsync(x => x.CayCanhID == model.CayCanhID);

            if (data == null)
            {
                TempData["Error"] = "Không tìm thấy thông tin khoa học để cập nhật!";
                return RedirectToAction("BaiViet", new { cayCanhID = model.CayCanhID });
            }

            // Cập nhật
            data.TenKhoaHoc = model.TenKhoaHoc;
            data.HoThucVat = model.HoThucVat;
            data.NguonGoc = model.NguonGoc;
            data.TenGoiKhac = model.TenGoiKhac;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Cập nhật thành công!";
            return RedirectToAction("BaiViet", new { cayCanhID = model.CayCanhID });
        }

        [HttpPost]
        public async Task<IActionResult> CreateMoTaChiTiet(MoTaChiTiet model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Dữ liệu không hợp lệ!";
                return RedirectToAction("BaiViet", new { cayCanhID = model.CayCanhID });
            }

            // Vì CayCanhID là khóa chính, phải kiểm tra xem đã có hay chưa
            var exists = await _context.MoTaChiTiets
                .AnyAsync(x => x.CayCanhID == model.CayCanhID);

            if (exists)
            {
                TempData["Error"] = "Cây này đã có mô tả chi tiết. Không thể thêm mới!";
                return RedirectToAction("BaiViet", new { cayCanhID = model.CayCanhID });
            }

            _context.MoTaChiTiets.Add(model);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Thêm mô tả chi tiết thành công!";
            return RedirectToAction("BaiViet", new { cayCanhID = model.CayCanhID });
        }



        [HttpPost]
        public async Task<IActionResult> EditMoTaChiTiet(MoTaChiTiet model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Dữ liệu không hợp lệ!";
                return RedirectToAction("BaiViet", new { cayCanhID = model.CayCanhID });
            }

            var data = await _context.MoTaChiTiets
                .FirstOrDefaultAsync(x => x.CayCanhID == model.CayCanhID);

            if (data == null)
            {
                TempData["Error"] = "Không tìm thấy mô tả chi tiết để cập nhật!";
                return RedirectToAction("BaiViet", new { cayCanhID = model.CayCanhID });
            }

            // Cập nhật dữ liệu
            data.TieuDe = model.TieuDe;
            data.NoiDung = model.NoiDung;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Cập nhật mô tả chi tiết thành công!";
            return RedirectToAction("BaiViet", new { cayCanhID = model.CayCanhID });
        }

        [HttpPost]
        public async Task<IActionResult> CreateDacDiem(int cayCanhID, List<string> NoiDung)
        {
            foreach (var item in NoiDung)
            {
                if (!string.IsNullOrWhiteSpace(item))
                {
                    _context.DacDiemNoiBats.Add(new DacDiemNoiBat
                    {
                        CayCanhID = cayCanhID,
                        NoiDung = item
                    });
                }
            }

            await _context.SaveChangesAsync();
            TempData["Success"] = "Thêm đặc điểm nổi bật thành công!";

            return RedirectToAction("BaiViet", new { cayCanhID });
        }

        [HttpPost]
        public async Task<IActionResult> EditDacDiem(int cayCanhID, List<string> NoiDung)
        {
            var oldData = _context.DacDiemNoiBats.Where(x => x.CayCanhID == cayCanhID);
            _context.DacDiemNoiBats.RemoveRange(oldData);

            foreach (var item in NoiDung)
            {
                if (!string.IsNullOrWhiteSpace(item))
                {
                    _context.DacDiemNoiBats.Add(new DacDiemNoiBat
                    {
                        CayCanhID = cayCanhID,
                        NoiDung = item
                    });
                }
            }

            await _context.SaveChangesAsync();
            TempData["Success"] = "Cập nhật đặc điểm nổi bật thành công!";

            return RedirectToAction("BaiViet", new { cayCanhID });
        }


        [HttpPost]
        public async Task<IActionResult> SaveCachChamSoc(
            int CayCanhID,
            string NoiDung1,
            string NoiDung2,
            string NoiDung3,
            string NoiDung4,
            string NoiDung5)
        {
            string[] tieude = { "Ánh sáng", "Tưới nước", "Đất trồng", "Nhiệt độ", "Bón phân" };
            string[] noidung = { NoiDung1, NoiDung2, NoiDung3, NoiDung4, NoiDung5 };

            // Lấy danh sách hiện có
            var existing = await _context.CachChamSocs
                .Where(x => x.CayCanhID == CayCanhID)
                .ToListAsync();

            // Nếu chưa có → THÊM 5 bản ghi mới
            if (existing.Count == 0)
            {
                for (int i = 0; i < 5; i++)
                {
                    _context.CachChamSocs.Add(new CachChamSoc
                    {
                        CayCanhID = CayCanhID,
                        TieuDe = tieude[i],
                        NoiDung = noidung[i] ?? "" 
                    });
                }
            }
            else
            {
              
                for (int i = 0; i < 5; i++)
                {
                    var item = existing.FirstOrDefault(x => x.TieuDe == tieude[i]);

                    if (item != null)
                    {
                        item.NoiDung = noidung[i] ?? "";
                    }
                    else
                    {
                    
                        _context.CachChamSocs.Add(new CachChamSoc
                        {
                            CayCanhID = CayCanhID,
                            TieuDe = tieude[i],
                            NoiDung = noidung[i] ?? ""
                        });
                    }
                }
            }

            await _context.SaveChangesAsync();

            TempData["Success"] = "Cập nhật cách chăm sóc thành công!";
            return RedirectToAction("BaiViet", new { cayCanhID = CayCanhID });
        }



    }
}
