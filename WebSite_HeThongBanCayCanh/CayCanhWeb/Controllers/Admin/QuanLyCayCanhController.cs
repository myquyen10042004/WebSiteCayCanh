using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CayCanhWeb.Data;
using CayCanhWeb.Models;

namespace CayCanhWeb.Controllers.Admin
{
    public class QuanLyCayCanhController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public QuanLyCayCanhController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // Hiển thị danh sách
        public async Task<IActionResult> Index()
        {
            ViewBag.LoaiCay = await _context.LoaiCays.ToListAsync();
            var cayCanhs = await _context.CayCanhs.Include(c => c.LoaiCay).ToListAsync();
            return View("~/Views/Admin/QuanLyCayCanh/Index.cshtml", cayCanhs);
        }

       
        [HttpPost]
        public async Task<IActionResult> Create(CayCanh model, IFormFile? HinhAnhFile)
        {
            if (ModelState.IsValid)
            {
                // Lưu hình ảnh nếu có
                if (HinhAnhFile != null)
                {
                    string uploadPath = Path.Combine(_env.WebRootPath, "images");
                    if (!Directory.Exists(uploadPath))
                        Directory.CreateDirectory(uploadPath);

                    string fileName = Guid.NewGuid() + Path.GetExtension(HinhAnhFile.FileName);
                    string filePath = Path.Combine(uploadPath, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await HinhAnhFile.CopyToAsync(stream);
                    }

                    model.HinhAnh = fileName;
                }

                _context.CayCanhs.Add(model);
                await _context.SaveChangesAsync();
                return Ok();
            }

            return BadRequest("Dữ liệu không hợp lệ");
        }

       
        [HttpPost]
        public async Task<IActionResult> Edit(CayCanh model, IFormFile? HinhAnhFile)
        {
            var cay = await _context.CayCanhs.FindAsync(model.CayCanhID);
            if (cay == null)
                return NotFound();

            // Cập nhật dữ liệu
            cay.TenCay = model.TenCay;
            cay.Gia = model.Gia;
            cay.LoaiCayID = model.LoaiCayID;
            cay.MoTa = model.MoTa;

            // Nếu có hình mới => lưu lại
            if (HinhAnhFile != null && HinhAnhFile.Length > 0)
            {
                string uploadPath = Path.Combine(_env.WebRootPath, "images");
                if (!Directory.Exists(uploadPath))
                    Directory.CreateDirectory(uploadPath);

                string fileName = Guid.NewGuid() + Path.GetExtension(HinhAnhFile.FileName);
                string filePath = Path.Combine(uploadPath, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await HinhAnhFile.CopyToAsync(stream);
                }

                cay.HinhAnh = fileName;
            }

            _context.Update(cay);
            await _context.SaveChangesAsync();
            return Ok();
        }

   
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var cay = await _context.CayCanhs.FindAsync(id);
            if (cay == null)
                return NotFound();

            // Xóa hình ảnh vật lý nếu có
            if (!string.IsNullOrEmpty(cay.HinhAnh))
            {
                string imagePath = Path.Combine(_env.WebRootPath, "images", cay.HinhAnh);
                if (System.IO.File.Exists(imagePath))
                {
                    System.IO.File.Delete(imagePath);
                }
            }

            _context.CayCanhs.Remove(cay);
            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}
