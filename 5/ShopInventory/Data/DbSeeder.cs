using ShopInventory.Models;

namespace ShopInventory.Data;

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
            new() { Name = "Смартфон XYZ Pro", Description = "Флагманский смартфон с отличной камерой", Price = 59999.99m, StockQuantity = 15, ProductCode = "ELC-12346", ReleaseDate = new DateTime(2025, 3, 10), CategoryId = categories[0].Id, CreatedAt = DateTime.Now },
            new() { Name = "Ноутбук WorkBook 15", Description = "Ноутбук для работы и учёбы", Price = 84999.99m, StockQuantity = 8, ProductCode = "ELC-56780", ReleaseDate = new DateTime(2024, 11, 22), CategoryId = categories[0].Id, CreatedAt = DateTime.Now },
            new() { Name = "Наушники AirSound", Description = "Беспроводные наушники с шумоподавлением", Price = 8999.99m, StockQuantity = 30, ProductCode = "ELC-90127", ReleaseDate = new DateTime(2025, 1, 15), CategoryId = categories[0].Id, CreatedAt = DateTime.Now },
            new() { Name = "Футболка Classic", Description = "Хлопковая футболка белого цвета", Price = 1499.99m, StockQuantity = 50, ProductCode = "CLO-34563", CategoryId = categories[1].Id, CreatedAt = DateTime.Now },
            new() { Name = "Джинсы Slim Fit", Description = "Узкие джинсы синего цвета", Price = 3999.99m, StockQuantity = 25, ProductCode = "CLO-78908", ReleaseDate = new DateTime(2025, 2, 14), CategoryId = categories[1].Id, CreatedAt = DateTime.Now },
            new() { Name = "Куртка Winter Pro", Description = "Тёплая зимняя куртка", Price = 12999.99m, StockQuantity = 10, ProductCode = "CLO-12346", ReleaseDate = new DateTime(2024, 9, 30), CategoryId = categories[1].Id, CreatedAt = DateTime.Now },
            new() { Name = "Война и мир", Description = "Роман Л.Н. Толстого", Price = 599.99m, StockQuantity = 40, ProductCode = "BOK-56780", CategoryId = categories[2].Id, CreatedAt = DateTime.Now },
            new() { Name = "Преступление и наказание", Description = "Роман Ф.М. Достоевского", Price = 449.99m, StockQuantity = 35, ProductCode = "BOK-90127", ReleaseDate = new DateTime(2023, 6, 5), CategoryId = categories[2].Id, CreatedAt = DateTime.Now },
            new() { Name = "Изучаем C#", Description = "Учебник по программированию на C#", Price = 2499.99m, StockQuantity = 20, ProductCode = "BOK-34563", ReleaseDate = new DateTime(2025, 4, 1), CategoryId = categories[2].Id, CreatedAt = DateTime.Now },
            new() { Name = "Гантели 5 кг", Description = "Пара гантелей по 5 кг", Price = 2999.99m, StockQuantity = 12, ProductCode = "SPT-78908", CategoryId = categories[3].Id, CreatedAt = DateTime.Now },
            new() { Name = "Коврик для йоги", Description = "Противоскользящий коврик", Price = 1999.99m, StockQuantity = 18, ProductCode = "SPT-12346", ReleaseDate = new DateTime(2025, 3, 25), CategoryId = categories[3].Id, CreatedAt = DateTime.Now },
            new() { Name = "Скакалка Speed", Description = "Профессиональная скакалка", Price = 799.99m, StockQuantity = 45, ProductCode = "SPT-56780", CategoryId = categories[3].Id, CreatedAt = DateTime.Now }
        };
        db.Products.AddRange(products);
        db.SaveChanges();
    }
}
