namespace ShopApp.Models;

public class CartViewModel
{
    public List<CartItem> Items { get; set; } = new();
    public decimal TotalPrice => Items.Sum(i => i.Quantity * (i.Product?.Price ?? 0));
}
