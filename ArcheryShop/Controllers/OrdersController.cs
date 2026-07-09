using ArcheryShop.Data;
using ArcheryShop.Models;
using ArcheryShop.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ArcheryShop.Controllers
{
    [Authorize]
    public class OrdersController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ICartService _cartService;
        private readonly UserManager<IdentityUser> _userManager;

        public OrdersController(ApplicationDbContext context, ICartService cartService, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _cartService = cartService;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            var orders = await _context.Orders
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            return View(orders);
        }

        public async Task<IActionResult> Details(int id)
        {
            var userId = _userManager.GetUserId(User);
            var isAdmin = User.IsInRole("Admin");

            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(o => o.Id == id && (isAdmin || o.UserId == userId));

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        [HttpGet]
        public IActionResult Checkout()
        {
            var cart = _cartService.GetCart();
            if (!cart.Lines.Any())
            {
                TempData["Error"] = "Cosul tau este gol.";
                return RedirectToAction("Index", "Cart");
            }

            var order = new Order
            {
                Email = User.Identity?.Name ?? string.Empty
            };

            ViewBag.Cart = cart;
            return View(order);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(Order order)
        {
            var cart = _cartService.GetCart();
            if (!cart.Lines.Any())
            {
                TempData["Error"] = "Cosul tau este gol.";
                return RedirectToAction("Index", "Cart");
            }

            // Curatam campurile care nu trebuie validate din formular
            ModelState.Remove(nameof(Order.UserId));
            ModelState.Remove(nameof(Order.OrderItems));

            if (!ModelState.IsValid)
            {
                ViewBag.Cart = cart;
                return View(order);
            }

            var userId = _userManager.GetUserId(User);

            order.UserId = userId;
            order.OrderDate = DateTime.Now;
            order.Status = OrderStatus.Noua;
            order.TotalAmount = cart.Total;
            order.OrderItems = cart.Lines.Select(l => new OrderItem
            {
                ProductId = l.ProductId,
                ProductName = l.ProductName,
                UnitPrice = l.UnitPrice,
                Quantity = l.Quantity
            }).ToList();

            _context.Orders.Add(order);

            // Actualizam stocul produselor
            foreach (var line in cart.Lines)
            {
                var product = await _context.Products.FindAsync(line.ProductId);
                if (product != null)
                {
                    product.Stock = Math.Max(0, product.Stock - line.Quantity);
                }
            }

            await _context.SaveChangesAsync();
            _cartService.ClearCart();

            TempData["Success"] = "Comanda a fost plasata cu succes!";
            return RedirectToAction(nameof(Confirmation), new { id = order.Id });
        }

        public async Task<IActionResult> Confirmation(int id)
        {
            var userId = _userManager.GetUserId(User);
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(o => o.Id == id && o.UserId == userId);

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }
    }
}
