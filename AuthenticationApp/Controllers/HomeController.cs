using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using AuthenticationApp.Models;

namespace AuthenticationApp.Controllers;

public class HomeController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;

    public HomeController(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    [Authorize]
    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return RedirectToAction("Login", "Account");
        }

        var roles = string.Join(", ", await _userManager.GetRolesAsync(user));
        ViewBag.UserName = user.UserName;
        ViewBag.Email = user.Email;
        ViewBag.Role = roles;
        ViewBag.Welcome = $"Welcome {user.UserName}";

        return View();
    }
}
