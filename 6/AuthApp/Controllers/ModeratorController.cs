using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthApp.Controllers;

[Authorize(Roles = "Moderator,Admin")]
public class ModeratorController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
