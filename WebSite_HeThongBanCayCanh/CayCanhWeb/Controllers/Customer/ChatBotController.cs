using CayCanhWeb.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace CayCanhWeb.Controllers.Customer
{
    [Area("Customer")]
    public class ChatBotController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ChatBotController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> Ask(string question)
        {
            if (string.IsNullOrWhiteSpace(question))
                return Json(new { reply = "🌱 Bạn muốn hỏi về cây gì nè?" });

            question = question.ToLower();

            // ================= 1. HỎI DANH SÁCH SẢN PHẨM =================
            if (
                question.Contains("shop có bán") ||
                question.Contains("shop bán") ||
                question.Contains("có những loại cây") ||
                question.Contains("bán những cây") ||
                question.Contains("danh sách cây")
            )
            {
                var cayList = await _context.CayCanhs
                    .Select(c => c.TenCay)
                    .ToListAsync();

                if (!cayList.Any())
                    return Json(new { reply = "Hiện tại shop chưa có sản phẩm nào 🌿" });

                return Json(new
                {
                    reply = "Hiện shop đang bán các loại cây:\n- " +
                            string.Join("\n- ", cayList)
                });
            }

            // ================= 2. TÌM CÂY TRONG CÂU HỎI =================
            var dsCay = await _context.CayCanhs
                .Include(c => c.TonKho)
                .ToListAsync();

            var cayTimDuoc = dsCay
                .FirstOrDefault(c => question.Contains(c.TenCay!.ToLower()));

            // ================= 3. HỎI CÓ BÁN CÂY KHÔNG =================
            if (
                question.Contains("có bán") ||
                question.Contains("có không")
            )
            {
                if (cayTimDuoc == null)
                    return Json(new { reply = "❓ Shop chưa bán loại cây này bạn nhé." });

                return Json(new
                {
                    reply = $"Shop hiện có bán cây {cayTimDuoc.TenCay} 🌱"
                });
            }

            // ================= 4. HỎI GIÁ =================
            if (question.Contains("giá") || question.Contains("bao nhiêu"))
            {
                if (cayTimDuoc == null)
                    return Json(new { reply = "Bạn cho mình biết rõ tên cây nhé 🌼" });

                return Json(new
                {
                    reply = $"Giá cây {cayTimDuoc.TenCay} là {cayTimDuoc.Gia:#,0} đ"
                });
            }

            // ================= 5. HỎI TỒN KHO =================
            if (
                question.Contains("còn hàng") ||
                question.Contains("hết hàng") ||
                question.Contains("còn không")
            )
            {
                if (cayTimDuoc == null)
                    return Json(new { reply = "Mình chưa tìm thấy cây này trong shop 🌱" });

                if (cayTimDuoc.TonKho != null && cayTimDuoc.TonKho.SoLuongTon > 0)
                {
                    return Json(new
                    {
                        reply = $" Cây {cayTimDuoc.TenCay} hiện còn {cayTimDuoc.TonKho.SoLuongTon} sản phẩm"
                    });
                }

                return Json(new
                {
                    reply = $" Cây {cayTimDuoc.TenCay} hiện đã hết hàng"
                });
            }

            // ================= MẶC ĐỊNH =================
            return Json(new
            {
                reply = "🤖 Mình có thể giúp bạn:\n" +
                        "- Hỏi shop bán cây gì\n" +
                        "- Hỏi giá cây\n" +
                        "- Kiểm tra còn hàng hay không"
            });
        }
    }
}
