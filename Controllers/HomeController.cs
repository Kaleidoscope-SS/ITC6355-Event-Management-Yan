using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventManagement.Controllers;

/// <summary>
/// Public landing + error endpoints. Anonymous visitors land here before the
/// global fallback policy redirects them to the login page.
/// </summary>
[AllowAnonymous]
public class HomeController : Controller
{
    // GET /  → forwards to Events list (which itself requires login)
    public IActionResult Index() => RedirectToAction("Index", "Events");

    // GET /Home/Error
    [ResponseCache(NoStore = true, Duration = 0)]
    public IActionResult Error() => View();
}
