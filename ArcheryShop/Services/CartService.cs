using ArcheryShop.Data;
using ArcheryShop.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace ArcheryShop.Services
{
    public interface ICartService
    {
        CartViewModel GetCart();
        Task AddToCartAsync(int productId, int quantity);
        void UpdateQuantity(int productId, int quantity);
        void RemoveFromCart(int productId);
        void ClearCart();
    }

    public class CartService : ICartService
    {
        private const string CartSessionKey = "ArcheryShop_Cart";
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ApplicationDbContext _context;

        public CartService(IHttpContextAccessor httpContextAccessor, ApplicationDbContext context)
        {
            _httpContextAccessor = httpContextAccessor;
            _context = context;
        }

        private ISession Session => _httpContextAccessor.HttpContext!.Session;

        public CartViewModel GetCart()
        {
            var lines = Session.GetObject<List<CartLine>>(CartSessionKey) ?? new List<CartLine>();
            return new CartViewModel { Lines = lines };
        }

        private void SaveCart(List<CartLine> lines)
        {
            Session.SetObject(CartSessionKey, lines);
        }

        public async Task AddToCartAsync(int productId, int quantity)
        {
            if (quantity < 1) quantity = 1;

            var product = await _context.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == productId);
            if (product == null) return;

            var lines = Session.GetObject<List<CartLine>>(CartSessionKey) ?? new List<CartLine>();
            var existing = lines.FirstOrDefault(l => l.ProductId == productId);

            var maxQty = Math.Max(product.Stock, 0);

            if (existing != null)
            {
                existing.Quantity = Math.Min(existing.Quantity + quantity, maxQty == 0 ? existing.Quantity + quantity : maxQty);
            }
            else
            {
                lines.Add(new CartLine
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    UnitPrice = product.Price,
                    Quantity = Math.Min(quantity, maxQty == 0 ? quantity : maxQty),
                    ImageUrl = product.ImageUrlOrPlaceholder,
                    StockAvailable = product.Stock
                });
            }

            SaveCart(lines);
        }

        public void UpdateQuantity(int productId, int quantity)
        {
            var lines = Session.GetObject<List<CartLine>>(CartSessionKey) ?? new List<CartLine>();
            var existing = lines.FirstOrDefault(l => l.ProductId == productId);
            if (existing == null) return;

            if (quantity <= 0)
            {
                lines.Remove(existing);
            }
            else
            {
                existing.Quantity = quantity;
            }

            SaveCart(lines);
        }

        public void RemoveFromCart(int productId)
        {
            var lines = Session.GetObject<List<CartLine>>(CartSessionKey) ?? new List<CartLine>();
            lines.RemoveAll(l => l.ProductId == productId);
            SaveCart(lines);
        }

        public void ClearCart()
        {
            Session.Remove(CartSessionKey);
        }
    }
}
