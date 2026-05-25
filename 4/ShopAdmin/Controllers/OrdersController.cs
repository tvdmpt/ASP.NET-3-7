using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopAdmin.Data;
using ShopAdmin.Models;

namespace ShopAdmin.Controllers;

public class OrdersController : Controller
{
    private readonly AppDbContext _db;

    public OrdersController(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var orders = await _db.Orders
            .Include(o => o.Customer)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync();
        return View(orders);
    }

    public async Task<IActionResult> Create()
    {
        ViewBag.Customers = await _db.Customers.ToListAsync();
        ViewBag.Products = await _db.Products.ToListAsync();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Order order, List<int> productIds, List<int> quantities)
    {
        order.OrderDate = DateTime.Now;
        order.TotalAmount = 0;

        if (productIds != null && quantities != null)
        {
            for (int i = 0; i < productIds.Count; i++)
            {
                var product = await _db.Products.FindAsync(productIds[i]);
                if (product != null)
                {
                    order.OrderItems.Add(new OrderItem
                    {
                        ProductId = productIds[i],
                        Quantity = quantities[i],
                        UnitPrice = product.Price
                    });
                    order.TotalAmount += product.Price * quantities[i];
                }
            }
        }

        if (ModelState.IsValid)
        {
            _db.Orders.Add(order);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Заказ успешно создан";
            return RedirectToAction(nameof(Index));
        }

        ViewBag.Customers = await _db.Customers.ToListAsync();
        ViewBag.Products = await _db.Products.ToListAsync();
        return View(order);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var order = await _db.Orders
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.Product)
            .FirstOrDefaultAsync(o => o.Id == id);
        if (order == null) return NotFound();
        ViewBag.Customers = await _db.Customers.ToListAsync();
        ViewBag.Products = await _db.Products.ToListAsync();
        return View(order);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Order order, List<int> productIds, List<int> quantities)
    {
        if (id != order.Id) return NotFound();

        order.TotalAmount = 0;
        var existingItems = await _db.OrderItems.Where(oi => oi.OrderId == id).ToListAsync();
        _db.OrderItems.RemoveRange(existingItems);

        if (productIds != null && quantities != null)
        {
            for (int i = 0; i < productIds.Count; i++)
            {
                var product = await _db.Products.FindAsync(productIds[i]);
                if (product != null)
                {
                    _db.OrderItems.Add(new OrderItem
                    {
                        OrderId = id,
                        ProductId = productIds[i],
                        Quantity = quantities[i],
                        UnitPrice = product.Price
                    });
                    order.TotalAmount += product.Price * quantities[i];
                }
            }
        }

        if (ModelState.IsValid)
        {
            _db.Orders.Update(order);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Заказ успешно обновлен";
            return RedirectToAction(nameof(Index));
        }

        ViewBag.Customers = await _db.Customers.ToListAsync();
        ViewBag.Products = await _db.Products.ToListAsync();
        return View(order);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var order = await _db.Orders
            .Include(o => o.Customer)
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.Product)
            .FirstOrDefaultAsync(o => o.Id == id);
        if (order == null) return NotFound();
        return View(order);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var order = await _db.Orders.FindAsync(id);
        if (order != null)
        {
            _db.Orders.Remove(order);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Заказ успешно удален";
        }
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var order = await _db.Orders
            .Include(o => o.Customer)
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.Product)
            .FirstOrDefaultAsync(o => o.Id == id);
        if (order == null) return NotFound();
        return View(order);
    }
}
