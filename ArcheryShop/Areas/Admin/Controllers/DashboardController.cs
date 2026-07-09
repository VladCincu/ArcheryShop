using ArcheryShop.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ArcheryShop.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.TotalProducts = await _context.Products.CountAsync();
            ViewBag.TotalCategories = await _context.Categories.CountAsync();
            ViewBag.TotalOrders = await _context.Orders.CountAsync();
            var amounts = await _context.Orders.Select(o => o.TotalAmount).ToListAsync();
            ViewBag.TotalRevenue = amounts.Sum();
            ViewBag.LowStockProducts = await _context.Products.Where(p => p.Stock <= 5).OrderBy(p => p.Stock).Take(5).ToListAsync();
            ViewBag.RecentOrders = await _context.Orders.OrderByDescending(o => o.OrderDate).Take(5).ToListAsync();

            return View();
        }
    }
}
