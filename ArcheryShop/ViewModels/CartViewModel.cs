namespace ArcheryShop.ViewModels
{
    public class CartViewModel
    {
        public List<CartLine> Lines { get; set; } = new();
        public decimal Total => Lines.Sum(l => l.LineTotal);
        public int TotalItems => Lines.Sum(l => l.Quantity);
    }
}
