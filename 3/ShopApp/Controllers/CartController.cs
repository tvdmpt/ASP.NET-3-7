using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopApp.Data;
using ShopApp.Models;

namespace ShopApp.Controllers;

public class CartController : Controller
{
    private readonly AppDbContext _db;

    public CartController(AppDbContext db)
    {
        _db = db;
    }

    private string GetSessionId()
    {
        if (HttpContext.Session.GetString("CartId") == null)
            HttpContext.Session.SetString("CartId", Guid.NewGuid().ToString());
        return HttpContext.Session.GetString("CartId")!;
    }

    public async Task<IActionResult> Index()
    {
        var items = await _db.CartItems
            .Include(c => c.Product!)
            .ThenInclude(p => p.Category)
            .Where(c => c.SessionId == GetSessionId())
            .ToListAsync();

        var viewModel = new CartViewModel { Items = items };
        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(int productId)
    {
        var sessionId = GetSessionId();
        var existing = await _db.CartItems
            .FirstOrDefaultAsync(c => c.SessionId == sessionId && c.ProductId == productId);

        if (existing != null)
        {
            existing.Quantity++;
        }
        else
        {
            _db.CartItems.Add(new CartItem
            {
                ProductId = productId,
                Quantity = 1,
                SessionId = sessionId
            });
        }

        await _db.SaveChangesAsync();
        return RedirectToAction("Index");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateQuantity(int id, int quantity)
    {
        var item = await _db.CartItems.FindAsync(id);
        if (item != null)
        {
            if (quantity <= 0)
                _db.CartItems.Remove(item);
            else
                item.Quantity = quantity;
            await _db.SaveChangesAsync();
        }
        return RedirectToAction("Index");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Remove(int id)
    {
        var item = await _db.CartItems.FindAsync(id);
        if (item != null)
        {
            _db.CartItems.Remove(item);
            await _db.SaveChangesAsync();
        }
        return RedirectToAction("Index");
    }
}
