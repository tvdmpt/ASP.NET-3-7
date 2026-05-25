using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopInventory.Data;

namespace ShopInventory.Controllers;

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
        return View();
    }
}
