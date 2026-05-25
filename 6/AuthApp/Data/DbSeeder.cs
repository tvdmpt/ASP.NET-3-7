using AuthApp.Helpers;
using AuthApp.Models;

namespace AuthApp.Data;

public static class DbSeeder
{
    public static void Seed(AppDbContext db)
    {
        if (db.Users.Any()) return;

        var adminPassword = PasswordHasher.Hash("Admin123!", out var adminSalt);
        var userPassword = PasswordHasher.Hash("User123!", out var userSalt);
        var modPassword = PasswordHasher.Hash("Moder123!", out var modSalt);

        db.Users.AddRange(
            new User
            {
                Login = "admin",
                Name = "Администратор",
                PasswordHash = adminPassword,
                Salt = adminSalt,
                Role = "Admin",
                IsActive = true
            },
            new User
            {
                Login = "user",
                Name = "Обычный пользователь",
                PasswordHash = userPassword,
                Salt = userSalt,
                Role = "User",
                IsActive = true
            },
            new User
            {
                Login = "moder",
                Name = "Модератор",
                PasswordHash = modPassword,
                Salt = modSalt,
                Role = "Moderator",
                IsActive = true
            }
        );

        db.SaveChanges();
    }
}
