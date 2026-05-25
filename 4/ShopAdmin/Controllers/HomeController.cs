using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopAdmin.Data;

namespace ShopAdmin.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _db;

    public HomeController(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.CategoriesCount = await _db.Categories.CountAsync();
        ViewBag.ProductsCount = await _db.Products.CountAsync();
        ViewBag.CustomersCount = await _db.Customers.CountAsync();
        ViewBag.OrdersCount = await _db.Orders.CountAsync();
        ViewBag.RecentOrders = await _db.Orders
            .Include(o => o.Customer)
            .OrderByDescending(o => o.OrderDate)
            .Take(5)
            .ToListAsync();
        return View();
    }
}
