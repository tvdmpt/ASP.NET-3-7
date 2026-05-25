using ShopApp.Models;

namespace ShopApp.Data;

public static class DbSeeder
{
    public static void Seed(AppDbContext db)
    {
        if (db.Products.Any()) return;

        var electronics = new Category { Name = "Электроника" };
        var clothing = new Category { Name = "Одежда" };
        var books = new Category { Name = "Книги" };

        db.Categories.AddRange(electronics, clothing, books);
        db.SaveChanges();

        db.Products.AddRange(
            new Product { Name = "Ноутбук", Price = 79999, Description = "Мощный ноутбук для работы и игр", CategoryId = electronics.Id },
            new Product { Name = "Смартфон", Price = 49999, Description = "Современный смартфон с отличной камерой", CategoryId = electronics.Id },
            new Product { Name = "Наушники", Price = 4990, Description = "Беспроводные наушники с шумоподавлением", CategoryId = electronics.Id },
            new Product { Name = "Футболка", Price = 1290, Description = "Хлопковая футболка классического кроя", CategoryId = clothing.Id },
            new Product { Name = "Джинсы", Price = 3490, Description = "Удобные джинсы из качественного денима", CategoryId = clothing.Id },
            new Product { Name = "Куртка", Price = 5990, Description = "Стильная осенняя куртка", CategoryId = clothing.Id },
            new Product { Name = "C# для профессионалов", Price = 2490, Description = "Глубокое погружение в язык C#", CategoryId = books.Id },
            new Product { Name = "ASP.NET Core в действии", Price = 2990, Description = "Практическое руководство по ASP.NET Core", CategoryId = books.Id },
            new Product { Name = "Паттерны проектирования", Price = 1990, Description = "Классические паттерны с примерами на C#", CategoryId = books.Id }
        );

        db.SaveChanges();
    }
}
