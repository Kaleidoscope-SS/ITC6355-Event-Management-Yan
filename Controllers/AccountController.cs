using System.Security.Claims;
using EventManagement.Models;
using EventManagement.Models.ViewModels;
using EventManagement.Repositories;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace EventManagement.Controllers;

/// <summary>
/// Hand-rolled cookie-based authentication: register / login / logout.
/// Public so anonymous visitors can sign in or sign up.
/// </summary>
[AllowAnonymous]
public class AccountController : Controller
{
    private readonly IUserRepository _users;
    private readonly IPasswordHasher<User> _hasher;

    public AccountController(IUserRepository users, IPasswordHasher<User> hasher)
    {
        _users = users;
        _hasher = hasher;
    }

    // GET /Account/Register
    [HttpGet]
    public IActionResult Register() => View();

    // POST /Account/Register
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel input)
    {
        if (!ModelState.IsValid) return View(input);

        if (await _users.UsernameExistsAsync(input.Username))
        {
            ModelState.AddModelError(nameof(input.Username), "This username is already taken.");
            return View(input);
        }

        var user = new User { Username = input.Username };
        user.PasswordHash = _hasher.HashPassword(user, input.Password);
        await _users.AddAsync(user);

        await SignInAsync(user, persistent: false);
        return RedirectToAction("Index", "Events");
    }

    // GET /Account/Login
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    // POST /Account/Login
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel input, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        if (!ModelState.IsValid) return View(input);

        var user = await _users.FindByUsernameAsync(input.Username);
        if (user is null)
        {
            ModelState.AddModelError(string.Empty, "Invalid username or password.");
            return View(input);
        }

        var verify = _hasher.VerifyHashedPassword(user, user.PasswordHash, input.Password);
        if (verify == PasswordVerificationResult.Failed)
        {
            ModelState.AddModelError(string.Empty, "Invalid username or password.");
            return View(input);
        }

        // Re-hash if the hasher's algorithm has been upgraded since this hash was stored.
        if (verify == PasswordVerificationResult.SuccessRehashNeeded)
        {
            user.PasswordHash = _hasher.HashPassword(user, input.Password);
            // UserRepository has no Update; call SaveChanges via repo if added later.
        }

        await SignInAsync(user, persistent: input.RememberMe);

        if (Url.IsLocalUrl(returnUrl)) return Redirect(returnUrl);
        return RedirectToAction("Index", "Events");
    }

    // POST /Account/Logout
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Login");
    }

    private async Task SignInAsync(User user, bool persistent)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.Username),
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var props = new AuthenticationProperties { IsPersistent = persistent };
        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity),
            props);
    }
}
