using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using AuthApp.Data;
using AuthApp.Helpers;
using AuthApp.Models;

namespace AuthApp.Controllers;

public class AccountController : Controller
{
    private readonly AppDbContext _db;

    public AccountController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var exists = await _db.Users.AnyAsync(u => u.Login == model.Login);
        if (exists)
        {
            ModelState.AddModelError("Login", "Пользователь с таким логином уже существует");
            return View(model);
        }

        var hash = PasswordHasher.Hash(model.Password, out var salt);
        var user = new User
        {
            Login = model.Login,
            Name = model.Name,
            PasswordHash = hash,
            Salt = salt,
            Role = "User",
            IsActive = true
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        TempData["Success"] = "Регистрация прошла успешно. Выполните вход.";
        return RedirectToAction("Login");
    }

    [HttpGet]
    public IActionResult Login()
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Home");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var user = await _db.Users.FirstOrDefaultAsync(u => u.Login == model.Login);
        if (user == null)
        {
            ModelState.AddModelError("Login", "Неверный логин или пароль");
            return View(model);
        }

        if (!user.IsActive)
        {
            ModelState.AddModelError("", "Учётная запись заблокирована");
            return View(model);
        }

        if (!PasswordHasher.Verify(model.Password, user.PasswordHash, user.Salt))
        {
            ModelState.AddModelError("Login", "Неверный логин или пароль");
            return View(model);
        }

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Name),
            new Claim(ClaimTypes.Role, user.Role),
            new Claim("Login", user.Login)
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        var authProperties = new AuthenticationProperties
        {
            IsPersistent = model.RememberMe,
            ExpiresUtc = model.RememberMe
                ? DateTimeOffset.UtcNow.AddDays(7)
                : DateTimeOffset.UtcNow.AddHours(1)
        };

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            authProperties);

        TempData["Success"] = $"Добро пожаловать, {user.Name}!";

        return user.Role switch
        {
            "Admin" => RedirectToAction("Index", "Admin"),
            "Moderator" => RedirectToAction("Index", "Moderator"),
            _ => RedirectToAction("Index", "User")
        };
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index", "Home");
    }

    public IActionResult AccessDenied()
    {
        return View();
    }
}
