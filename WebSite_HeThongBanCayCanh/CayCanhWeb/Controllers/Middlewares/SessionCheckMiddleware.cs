// using Microsoft.AspNetCore.Http;
// using System.Threading.Tasks;

// public class SessionCheckMiddleware
// {
//     private readonly RequestDelegate _next;

//     public SessionCheckMiddleware(RequestDelegate next)
//     {
//         _next = next;
//     }

//     public async Task InvokeAsync(HttpContext context)
//     {
//         var path = context.Request.Path.Value?.ToLower();

//         // Các trang cho phép vào không cần đăng nhập
//         if (path!.Contains("/DangNhap") || path.Contains("/CayCanh/Index"))
//         {
//             await _next(context);
//             return;
//         }

//         // Nếu chưa đăng nhập → chặn lại
//         if (context.Session.GetInt32("TaiKhoanID") == null)
//         {
//             context.Response.Redirect("/DangNhap/DangNhap");
//             return;
//         }

//         await _next(context);
//     }
// }
