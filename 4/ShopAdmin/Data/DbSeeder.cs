using Microsoft.EntityFrameworkCore;
using ShopAdmin.Models;

namespace ShopAdmin.Data;

public static class DbSeeder
{
    public static void Seed(AppDbContext db)
    {
        if (db.Categories.Any()) return;

        var categories = new List<Category>
        {
            new() { Name = "Электроника", Description = "Смартфоны, ноутбуки и аксессуары", CreatedAt = DateTime.Now },
            new() { Name = "Одежда", Description = "Мужская, женская и детская одежда", CreatedAt = DateTime.Now },
            new() { Name = "Книги", Description = "Художественная и учебная литература", CreatedAt = DateTime.Now },
            new() { Name = "Спорт", Description = "Спортивный инвентарь и экипировка", CreatedAt = DateTime.Now }
        };
        db.Categories.AddRange(categories);
        db.SaveChanges();

        var products = new List<Product>
        {
            new() { Name = "Смартфон XYZ Pro", Description = "Флагманский смартфон с отличной камерой", Price = 59999.99m, StockQuantity = 15, CategoryId = categories[0].Id, CreatedAt = DateTime.Now },
            new() { Name = "Ноутбук WorkBook 15", Description = "Ноутбук для работы и учёбы", Price = 84999.99m, StockQuantity = 8, CategoryId = categories[0].Id, CreatedAt = DateTime.Now },
            new() { Name = "Наушники AirSound", Description = "Беспроводные наушники с шумоподавлением", Price = 8999.99m, StockQuantity = 30, CategoryId = categories[0].Id, CreatedAt = DateTime.Now },
            new() { Name = "Футболка Classic", Description = "Хлопковая футболка белого цвета", Price = 1499.99m, StockQuantity = 50, CategoryId = categories[1].Id, CreatedAt = DateTime.Now },
            new() { Name = "Джинсы Slim Fit", Description = "Узкие джинсы синего цвета", Price = 3999.99m, StockQuantity = 25, CategoryId = categories[1].Id, CreatedAt = DateTime.Now },
            new() { Name = "Куртка Winter Pro", Description = "Тёплая зимняя куртка", Price = 12999.99m, StockQuantity = 10, CategoryId = categories[1].Id, CreatedAt = DateTime.Now },
            new() { Name = "Война и мир", Description = "Роман Л.Н. Толстого", Price = 599.99m, StockQuantity = 40, CategoryId = categories[2].Id, CreatedAt = DateTime.Now },
            new() { Name = "Преступление и наказание", Description = "Роман Ф.М. Достоевского", Price = 449.99m, StockQuantity = 35, CategoryId = categories[2].Id, CreatedAt = DateTime.Now },
            new() { Name = "Изучаем C#", Description = "Учебник по программированию на C#", Price = 2499.99m, StockQuantity = 20, CategoryId = categories[2].Id, CreatedAt = DateTime.Now },
            new() { Name = "Гантели 5 кг", Description = "Пара гантелей по 5 кг", Price = 2999.99m, StockQuantity = 12, CategoryId = categories[3].Id, CreatedAt = DateTime.Now },
            new() { Name = "Коврик для йоги", Description = "Противоскользящий коврик", Price = 1999.99m, StockQuantity = 18, CategoryId = categories[3].Id, CreatedAt = DateTime.Now },
            new() { Name = "Скакалка Speed", Description = "Профессиональная скакалка", Price = 799.99m, StockQuantity = 45, CategoryId = categories[3].Id, CreatedAt = DateTime.Now }
        };
        db.Products.AddRange(products);
        db.SaveChanges();

        var customers = new List<Customer>
        {
            new() { FirstName = "Иван", LastName = "Петров", Email = "ivan@mail.ru", Phone = "+7-912-345-67-89", Address = "г. Москва, ул. Ленина, д. 1", CreatedAt = DateTime.Now },
            new() { FirstName = "Мария", LastName = "Сидорова", Email = "maria@mail.ru", Phone = "+7-923-456-78-90", Address = "г. Санкт-Петербург, пр. Невский, д. 10", CreatedAt = DateTime.Now },
            new() { FirstName = "Алексей", LastName = "Иванов", Email = "alex@mail.ru", Phone = "+7-934-567-89-01", Address = "г. Новосибирск, ул. Советская, д. 5", CreatedAt = DateTime.Now }
        };
        db.Customers.AddRange(customers);
        db.SaveChanges();

        var orders = new List<Order>
        {
            new()
            {
                CustomerId = customers[0].Id,
                OrderDate = DateTime.Now.AddDays(-2),
                Status = "Новый",
                TotalAmount = products[0].Price * 1 + products[2].Price * 2
            },
            new()
            {
                CustomerId = customers[1].Id,
                OrderDate = DateTime.Now.AddDays(-5),
                Status = "Выполнен",
                TotalAmount = products[3].Price * 3 + products[4].Price * 1
            },
            new()
            {
                CustomerId = customers[2].Id,
                OrderDate = DateTime.Now.AddDays(-1),
                Status = "В обработке",
                TotalAmount = products[8].Price * 1 + products[9].Price * 1
            }
        };
        db.Orders.AddRange(orders);
        db.SaveChanges();

        var orderItems = new List<OrderItem>
        {
            new() { OrderId = orders[0].Id, ProductId = products[0].Id, Quantity = 1, UnitPrice = products[0].Price },
            new() { OrderId = orders[0].Id, ProductId = products[2].Id, Quantity = 2, UnitPrice = products[2].Price },
            new() { OrderId = orders[1].Id, ProductId = products[3].Id, Quantity = 3, UnitPrice = products[3].Price },
            new() { OrderId = orders[1].Id, ProductId = products[4].Id, Quantity = 1, UnitPrice = products[4].Price },
            new() { OrderId = orders[2].Id, ProductId = products[8].Id, Quantity = 1, UnitPrice = products[8].Price },
            new() { OrderId = orders[2].Id, ProductId = products[9].Id, Quantity = 1, UnitPrice = products[9].Price }
        };
        db.OrderItems.AddRange(orderItems);
        db.SaveChanges();
    }
}
