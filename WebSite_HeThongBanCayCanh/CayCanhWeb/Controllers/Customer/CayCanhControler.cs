using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CayCanhWeb.Data;
using CayCanhWeb.Models;

namespace CayCanhWeb.Controllers.Customer
{
    [Area("Customer")]
    public class CayCanhController : Controller
    {
        private readonly ILogger<CayCanhController> _logger;
        private readonly ApplicationDbContext _context;

        public CayCanhController(ILogger<CayCanhController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

       public async Task<IActionResult> Index(int? loai, string keyword)
        {
            ViewBag.LoaiCays = await _context.LoaiCays.ToListAsync();

            ViewBag.TonKho = await _context.TonKhos
                .ToDictionaryAsync(t => t.CayCanhID, t => t.SoLuongTon);

            ViewBag.Keyword = keyword ?? "";
            ViewBag.LoaiDangChon = loai;


            var query = _context.CayCanhs
                .Include(c => c.LoaiCay)
                .AsQueryable();

            if (loai.HasValue && loai > 0)
                query = query.Where(c => c.LoaiCayID == loai.Value);

            if (!string.IsNullOrEmpty(keyword))
            {
                var kw = keyword.ToLower().Trim();
                query = query.Where(c =>
                    c.TenCay!.ToLower().Contains(kw) ||
                    c.LoaiCay!.TenLoai!.ToLower().Contains(kw));
            }

            return View("~/Views/Customer/CayCanh/Index.cshtml",
                await query.ToListAsync());
        }


        public async Task<IActionResult> ChiTiet(int id)
        {
            var cay = await _context.CayCanhs
                 .Include(c => c.BinhLuans)
                    .ThenInclude(b => b.TaiKhoan)
                .Include(c => c.LoaiCay)
                .Include(c => c.TonKho)
                .Include(c => c.DacDiemNoiBats)
                .Include(c => c.MoTaChiTiet)
                .Include(c => c.CachChamSocs)
                .Include(c => c.ThongTinKhoaHoc)
                .FirstOrDefaultAsync(c => c.CayCanhID == id);

            if (cay == null)
                return NotFound();

            return View("~/Views/Customer/CayCanh/ChiTietCayCanh.cshtml", cay);
        }


    }
}
