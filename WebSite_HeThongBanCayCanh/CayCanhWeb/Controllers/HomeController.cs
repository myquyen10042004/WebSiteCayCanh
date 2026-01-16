using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CayCanhWeb.Models;
using CayCanhWeb.Data;

namespace CayCanhWeb.Controllers;


public class HomeController : Controller
{
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

    public async Task<IActionResult> Index()
    {
        ViewBag.LoaiCays = await _context.LoaiCays.ToListAsync();

        ViewBag.NoiBat = await _context.CayCanhs
            .OrderByDescending(x => x.CayCanhID)
            .Take(4).ToListAsync();

        ViewBag.MoiNhat = await _context.CayCanhs
            .OrderByDescending(x => x.CayCanhID)
            .Take(4).ToListAsync();

        return View();
    }

}
